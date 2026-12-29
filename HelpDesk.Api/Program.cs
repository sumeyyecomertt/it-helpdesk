using System.Security.Claims;
using System.Text.Json.Serialization;
using HelpDesk.Api.Auth;
using HelpDesk.Api.Data;
using HelpDesk.Api.Logging;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Dashboard;
using HelpDesk.Core.Notifications;
using HelpDesk.Core.Reports;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(TimeProvider.System);

// IHD-71 / SR-22: simulated SMS service; it stores the messages and sends nothing (see README).
builder.Services.AddSingleton<SimulatedSmsService>();
builder.Services.AddSingleton<ISmsService>(services => services.GetRequiredService<SimulatedSmsService>());

// IHD-50: tickets are stored in SQLite (see README, "Database").
// A relative file name is placed in the project folder (content root),
// so the file is in the same place however the API is started.
var sqlite = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("HelpDesk") ?? "Data Source=helpdesk.db");
if (!Path.IsPathRooted(sqlite.DataSource))
{
    sqlite.DataSource = Path.Combine(builder.Environment.ContentRootPath, sqlite.DataSource);
}
builder.Services.AddDbContext<HelpDeskDbContext>(options => options.UseSqlite(sqlite.ToString()));
builder.Services.AddScoped<TicketStore>();


// IHD-70 fix / SR-27: closes Resolved tickets automatically on a regular schedule.
builder.Services.AddScoped<AutoCloseJob>();
builder.Services.AddHostedService<AutoCloseService>();

// IHD-72: user accounts; passwords are stored as salted hashes (NFR-03).
builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
builder.Services.AddScoped<AccountService>();

// IHD-72 / SR-01: login with an HTTP-only cookie. The API answers 401 / 403 instead of redirecting.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "helpdesk.auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// IHD-50: create the database on start and add synthetic tickets when it is empty.
// IHD-59: if the database cannot be opened, the API still starts and /health reports the problem.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
    try
    {
        db.Database.EnsureCreated();
        app.Logger.LogInformation("Ticket database: {DataSource}", db.Database.GetDbConnection().DataSource);

        if (app.Configuration.GetValue("Database:Seed", true))
        {
            SeedData.Seed(
                db,
                scope.ServiceProvider.GetRequiredService<TimeProvider>(),
                scope.ServiceProvider.GetRequiredService<AccountService>(),
                app.Configuration["Seed:DemoPassword"]);
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "The ticket database could not be created or opened; /health will report it as unreachable.");
    }
}

app.UseSwagger();
app.UseSwaggerUI();

// IHD-74: the web pages in wwwroot; index.html is the start page.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();

// IHD-59: OK only when the API and the database are reachable.
app.MapGet("/health", async (HelpDeskDbContext db, ILogger<Program> logger) =>
{
    try
    {
        if (await db.Database.CanConnectAsync())
        {
            return Results.Ok(new { status = "ok", database = "ok" });
        }

        logger.LogError("Health check failed: the ticket database is not reachable.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Health check failed: the ticket database is not reachable.");
    }

    return Results.Json(
        new { status = "unhealthy", database = "unreachable" },
        statusCode: StatusCodes.Status503ServiceUnavailable);
})
.WithName("Health")
.WithOpenApi();

// IHD-72: every ticket endpoint needs a logged-in user; the requester, holder and role come from the login.
var tickets = app.MapGroup("/tickets").RequireAuthorization();

// SR-05: the logged-in user is the requester of the new ticket.
tickets.MapPost("", (CreateTicketRequest request, ClaimsPrincipal principal, TimeProvider clock, TicketStore store) =>
{
    var user = CurrentUser.From(principal);
    try
    {
        var ticket = new Ticket(
            clock,
            request.WhatHappened ?? string.Empty,
            request.Where ?? string.Empty,
            user.Email);

        var id = store.Add(ticket);
        return Results.Created($"/tickets/{id}", TicketResponse.From(id, ticket));
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
})
.WithName("CreateTicket")
.WithOpenApi();

// SR-10: a requester sees only their own tickets; IT staff and the IT Manager see every ticket.
tickets.MapGet("/{id:int}", (int id, ClaimsPrincipal principal, TicketStore store) =>
{
    var user = CurrentUser.From(principal);
    var ticket = store.Find(id);

    return ticket is null || (user.Role == UserRole.Requester && ticket.Requester != user.Email)
        ? Results.NotFound(new { error = $"Ticket {id} was not found." })
        : Results.Ok(TicketResponse.From(id, ticket));
})
.WithName("GetTicket")
.WithOpenApi();

// IHD-91 / IHD-92: enforces SR-18/SR-19 transitions, SR-21 holder/manager permissions, and SR-31 history.
tickets.MapPatch("/{id:int}/status", (int id, ChangeTicketStatusRequest request, ClaimsPrincipal principal, TicketStore store, ISmsService sms, ILogger<Program> logger) =>
{
    var user = CurrentUser.From(principal);
    var ticket = store.Find(id);
    if (ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    try
    {
        switch (request.Status)
        {
            case TicketStatus.InProgress:
                if (ticket.Status == TicketStatus.New && ticket.AssignedTechnician is null)
                {
                    ticket.Take(user.Email, user.Role);
                }
                else
                {
                    ticket.ChangeStatus(TicketStatus.InProgress, user.Email, user.Role);
                }
                break;

            case TicketStatus.OnHold:
            case TicketStatus.Resolved:
                if (!ticket.CanChangeStatusTo(request.Status))
                {
                    ticket.ChangeStatus(request.Status);
                }

                // SR-36: On Hold needs a reason; without one ChangeStatus rejects the change.
                if (request.Status == TicketStatus.OnHold && request.Reason is { } reason)
                {
                    ticket.PutOnHold(reason, user.Email, user.Role);
                }
                else
                {
                    ticket.ChangeStatus(request.Status, user.Email, user.Role, sms);
                }
                break;

            // IHD-94 / SR-24: only the requester of the ticket can close it.
            case TicketStatus.Closed:
                ticket.Close(user.Email, user.Role);
                break;

            default:
                ticket.ChangeStatus(request.Status);
                break;
        }

        // Saved only when the rule succeeded; a rejected change never reaches the database.
        store.Save();
        return Results.Ok(TicketResponse.From(id, ticket));
    }
    catch (InvalidOperationException ex)
    {
        logger.LogRejectedChange($"status change to {request.Status}", id, ticket.Status);
        return Results.BadRequest(new { error = ex.Message });
    }
})
.WithName("ChangeTicketStatus")
.WithOpenApi();

// IHD-52 / SR-13, SR-14: the logged-in IT staff member takes a ticket.
tickets.MapPost("/{id:int}/take", (int id, ClaimsPrincipal principal, TicketStore store, ILogger<Program> logger) =>
{
    var user = CurrentUser.From(principal);
    var ticket = store.Find(id);
    if (ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    if (ticket.AssignedTechnician is not null)
    {
        logger.LogRejectedChange("take (already held)", id, ticket.Status);
        return Results.Conflict(new { error = $"Ticket {id} is already held by {ticket.AssignedTechnician}." });
    }

    try
    {
        ticket.Take(user.Email, user.Role);

        store.Save();
        return Results.Ok(TicketResponse.From(id, ticket));
    }
    catch (InvalidOperationException ex)
    {
        logger.LogRejectedChange("take", id, ticket.Status);
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (DbUpdateConcurrencyException)
    {
        logger.LogRejectedChange("take (taken at the same time)", id, ticket.Status);
        return Results.Conflict(new { error = $"Ticket {id} was taken by someone else at the same time." });
    }
})
.WithName("TakeTicket")
.WithOpenApi();

// IHD-58 / SR-23, SR-24, SR-28: the logged-in requester answers a Resolved ticket.
tickets.MapPost("/{id:int}/answer", (int id, AnswerTicketRequest request, ClaimsPrincipal principal, TicketStore store, ILogger<Program> logger) =>
{
    var user = CurrentUser.From(principal);
    var ticket = store.Find(id);
    if (ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    try
    {
        ticket.Answer(request.Answer, user.Email, user.Role);

        store.Save();
        return Results.Ok(TicketResponse.From(id, ticket));
    }
    catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
    {
        logger.LogRejectedChange("answer", id, ticket.Status);
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (DbUpdateConcurrencyException)
    {
        return Results.Conflict(new { error = $"Ticket {id} was changed by someone else at the same time." });
    }
})
.WithName("AnswerTicket")
.WithOpenApi();

// IHD-58 / SR-09, SR-10: the logged-in user sees the tickets they reported.
tickets.MapGet("/mine", (ClaimsPrincipal principal, TicketStore store) =>
{
    var user = CurrentUser.From(principal);
    var mine = store.ListByRequester(user.Email).Select(t => TicketResponse.From(t.Id, t.Ticket));
    return Results.Ok(mine);
})
.WithName("ListMyTickets")
.WithOpenApi();

// IHD-58 / SR-15: the logged-in IT staff member sees the tickets they hold.
tickets.MapGet("/held", (ClaimsPrincipal principal, TicketStore store) =>
{
    var user = CurrentUser.From(principal);
    if (user.Role != UserRole.Technician)
    {
        return Results.Json(
            new { error = "Only IT staff can list the tickets they hold." },
            statusCode: StatusCodes.Status403Forbidden);
    }

    var held = store.ListByHolder(user.Email).Select(t => TicketResponse.From(t.Id, t.Ticket));
    return Results.Ok(held);
})
.WithName("ListHeldTickets")
.WithOpenApi();

// IHD-74 / SR-13: IT staff and the IT Manager see every ticket that is not Closed, so they can take and work on them.
tickets.MapGet("/open", (ClaimsPrincipal principal, TicketStore store) =>
{
    var user = CurrentUser.From(principal);
    if (user.Role == UserRole.Requester)
    {
        return Results.Json(
            new { error = "Only IT staff and the IT Manager can see all open tickets." },
            statusCode: StatusCodes.Status403Forbidden);
    }

    var open = store.ListAll()
        .Where(t => t.Ticket.Status != TicketStatus.Closed)
        .Select(t => TicketResponse.From(t.Id, t.Ticket));
    return Results.Ok(open);
})
.WithName("ListOpenTickets")
.WithOpenApi();

// IHD-58 / SR-16: the logged-in IT Manager assigns or reassigns a ticket to an IT staff member.
tickets.MapPost("/{id:int}/reassign", (int id, ReassignTicketRequest request, ClaimsPrincipal principal, TicketStore store, ILogger<Program> logger) =>
{
    var user = CurrentUser.From(principal);
    var ticket = store.Find(id);
    if (ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    try
    {
        ticket.Reassign(request.NewHolder, user.Role);

        store.Save();
        return Results.Ok(TicketResponse.From(id, ticket));
    }
    catch (InvalidOperationException ex)
    {
        logger.LogRejectedChange("reassign", id, ticket.Status);
        return Results.BadRequest(new { error = ex.Message });
    }
    catch (DbUpdateConcurrencyException)
    {
        return Results.Conflict(new { error = $"Ticket {id} was changed by someone else at the same time." });
    }
})
.WithName("ReassignTicket")
.WithOpenApi();

// IHD-73 / SR-33, SR-34, SR-35: the service dashboard, for IT staff and the IT Manager only.
app.MapGet("/dashboard", (ClaimsPrincipal principal, TicketStore store, TimeProvider clock) =>
{
    var user = CurrentUser.From(principal);
    if (user.Role == UserRole.Requester)
    {
        return Results.Json(
            new { error = "Only IT staff and the IT Manager can see the dashboard." },
            statusCode: StatusCodes.Status403Forbidden);
    }

    var all = store.ListAll();
    var now = clock.GetUtcNow();
    var summary = DashboardSummary.From(all.Select(t => t.Ticket), now);

    var overdue = all
        .Where(t => t.Ticket.IsOverdue(now))
        .Select(t => TicketResponse.From(t.Id, t.Ticket))
        .ToList();
    var flagged = all
        .Where(t => t.Ticket.Status != TicketStatus.Closed && t.Ticket.FlaggedForItManager)
        .Select(t => TicketResponse.From(t.Id, t.Ticket))
        .ToList();

    return Results.Ok(DashboardResponse.From(summary, overdue, flagged));
})
.RequireAuthorization()
.WithName("GetDashboard")
.WithOpenApi();

// SR-42: the overdue notifications of the logged-in user, shown on screen (the notification
// channel is not decided yet). Urgent overdue tickets go to the IT Manager and all IT staff,
// Normal ones only to the IT Manager; requesters get none. Uses the application clock (SR-32).
app.MapGet("/notifications/overdue", (ClaimsPrincipal principal, TicketStore store, TimeProvider clock) =>
{
    var user = CurrentUser.From(principal);
    if (user.Role == UserRole.Requester)
    {
        return Results.Json(
            new { error = "Overdue notifications are only for IT staff and the IT Manager." },
            statusCode: StatusCodes.Status403Forbidden);
    }

    var now = clock.GetUtcNow();
    var notifications = store.ListAll()
        .Where(t => t.Ticket.IsOverdueNotificationFor(user.Role, now))
        .Select(t => TicketResponse.From(t.Id, t.Ticket))
        .ToList();

    return Results.Ok(notifications);
})
.RequireAuthorization()
.WithName("ListOverdueNotifications")
.WithOpenApi();

// SR-47: the management report for the IT Manager, for the days from..to (both included, Türkiye time).
app.MapGet("/reports/management", (DateOnly? from, DateOnly? to, ClaimsPrincipal principal, TicketStore store, TimeProvider clock) =>
{
    var user = CurrentUser.From(principal);
    if (user.Role != UserRole.ITManager)
    {
        return Results.Json(
            new { error = "Only the IT Manager can see the management report." },
            statusCode: StatusCodes.Status403Forbidden);
    }

    if (from is null || to is null || to < from)
    {
        return Results.BadRequest(new { error = "Give the period as from=YYYY-MM-DD and to=YYYY-MM-DD, with to on or after from." });
    }

    var turkey = TimeSpan.FromHours(3);
    var periodStart = new DateTimeOffset(from.Value.ToDateTime(TimeOnly.MinValue), turkey);
    var periodEnd = new DateTimeOffset(to.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), turkey);

    var report = ManagementReport.From(store.ListAll().Select(t => t.Ticket), periodStart, periodEnd, clock.GetUtcNow());
    return Results.Ok(ManagementReportResponse.Create(from.Value, to.Value, report));
})
.RequireAuthorization()
.WithName("GetManagementReport")
.WithOpenApi();

// IHD-71 / SR-22: shows the messages stored by the simulated SMS service.
// A requester sees only their own messages; IT staff and the IT Manager can filter by recipient.
app.MapGet("/notifications/sms", (string? recipient, ClaimsPrincipal principal, SimulatedSmsService sms) =>
{
    var user = CurrentUser.From(principal);
    var filter = user.Role == UserRole.Requester ? user.Email : recipient;

    var messages = string.IsNullOrWhiteSpace(filter)
        ? sms.Messages
        : sms.Messages.Where(m => m.Recipient == filter).ToList();

    return Results.Ok(messages);
})
.RequireAuthorization()
.WithName("ListSimulatedSms")
.WithOpenApi();

app.Run();

public partial class Program { }
