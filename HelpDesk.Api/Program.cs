using System.Text.Json.Serialization;
using HelpDesk.Api.Auth;
using HelpDesk.Api.Data;
using HelpDesk.Api.Logging;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Notifications;
using HelpDesk.Core.Tickets;
using HelpDesk.Core.Users;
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

// IHD-72: user accounts; passwords are stored as salted hashes (NFR-03).
builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
builder.Services.AddScoped<AccountService>();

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
            SeedData.Seed(db, scope.ServiceProvider.GetRequiredService<TimeProvider>());
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "The ticket database could not be created or opened; /health will report it as unreachable.");
    }
}

app.UseSwagger();
app.UseSwaggerUI();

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

app.MapPost("/tickets", (CreateTicketRequest request, TimeProvider clock, TicketStore store) =>
{
    try
    {
        var ticket = new Ticket(
            clock,
            request.WhatHappened ?? string.Empty,
            request.Where ?? string.Empty,
            request.Requester);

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

app.MapGet("/tickets/{id:int}", (int id, TicketStore store) =>
{
    var ticket = store.Find(id);

    return ticket is null
        ? Results.NotFound(new { error = $"Ticket {id} was not found." })
        : Results.Ok(TicketResponse.From(id, ticket));
})
.WithName("GetTicket")
.WithOpenApi();

// IHD-91 / IHD-92: enforces SR-18/SR-19 transitions, SR-21 holder/manager permissions, and SR-31 history.
app.MapPatch("/tickets/{id:int}/status", (int id, ChangeTicketStatusRequest request, TicketStore store, ISmsService sms, ILogger<Program> logger) =>
{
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
                if (request.Role is { } inProgressRole)
                {
                    if (ticket.Status == TicketStatus.New && ticket.AssignedTechnician is null)
                    {
                        ticket.Take(request.Technician ?? string.Empty, inProgressRole);
                    }
                    else
                    {
                        ticket.ChangeStatus(TicketStatus.InProgress, request.Technician, inProgressRole);
                    }
                }
                else if (ticket.Status == TicketStatus.New)
                {
                    // Temporary Sprint 1 fallback for New -> InProgress until login exists (Sprint 3, IHD-72).
                    if (ticket.AssignedTechnician is null && !string.IsNullOrWhiteSpace(request.Technician))
                    {
                        ticket.Assign(request.Technician);
                    }

                    ticket.StartWork(request.Technician);
                }
                else if (ticket.Status == TicketStatus.OnHold)
                {
                    throw new InvalidOperationException(
                        "Current status: On Hold. Role is required to move a ticket to In Progress.");
                }
                else
                {
                    ticket.StartWork(request.Technician);
                }
                break;

            case TicketStatus.OnHold:
            case TicketStatus.Resolved:
                if (!ticket.CanChangeStatusTo(request.Status))
                {
                    ticket.ChangeStatus(request.Status);
                }

                if (request.Role is null)
                {
                    throw new InvalidOperationException(
                        $"Current status: {Ticket.FormatStatus(ticket.Status)}. Role is required to move a ticket to {Ticket.FormatStatus(request.Status)}.");
                }

                ticket.ChangeStatus(request.Status, request.Technician, request.Role.Value, sms);
                break;

            case TicketStatus.Closed:
                ticket.Close();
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

// IHD-52 / SR-13, SR-14: an IT staff member takes a ticket.
app.MapPost("/tickets/{id:int}/take", (int id, TakeTicketRequest request, TicketStore store, ILogger<Program> logger) =>
{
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
        ticket.Take(request.StaffMember ?? string.Empty, request.Role);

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

// IHD-58 / SR-23, SR-24, SR-28: the requester answers a Resolved ticket.
app.MapPost("/tickets/{id:int}/answer", (int id, AnswerTicketRequest request, TicketStore store, ILogger<Program> logger) =>
{
    var ticket = store.Find(id);
    if (ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    try
    {
        ticket.Answer(request.Answer, request.User, request.Role);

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

// IHD-58 / SR-09, SR-10: a requester sees only their own tickets.
app.MapGet("/tickets/mine", (string? user, TicketStore store) =>
{
    if (string.IsNullOrWhiteSpace(user))
    {
        return Results.BadRequest(new { error = "A user is required." });
    }

    var tickets = store.ListByRequester(user).Select(t => TicketResponse.From(t.Id, t.Ticket));
    return Results.Ok(tickets);
})
.WithName("ListMyTickets")
.WithOpenApi();

// IHD-58 / SR-15: an IT staff member sees the tickets they hold.
app.MapGet("/tickets/held", (string? user, UserRole? role, TicketStore store) =>
{
    if (role != UserRole.Technician || string.IsNullOrWhiteSpace(user))
    {
        return Results.BadRequest(new { error = "Only IT staff can list the tickets they hold (user and role=Technician are required)." });
    }

    var tickets = store.ListByHolder(user).Select(t => TicketResponse.From(t.Id, t.Ticket));
    return Results.Ok(tickets);
})
.WithName("ListHeldTickets")
.WithOpenApi();

// IHD-58 / SR-16: the IT Manager assigns or reassigns a ticket to an IT staff member.
app.MapPost("/tickets/{id:int}/reassign", (int id, ReassignTicketRequest request, TicketStore store, ILogger<Program> logger) =>
{
    var ticket = store.Find(id);
    if (ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    try
    {
        ticket.Reassign(request.NewHolder, request.Role);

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

// IHD-71 / SR-22: shows the messages stored by the simulated SMS service, optionally for one recipient.
app.MapGet("/notifications/sms", (string? recipient, SimulatedSmsService sms) =>
{
    var messages = string.IsNullOrWhiteSpace(recipient)
        ? sms.Messages
        : sms.Messages.Where(m => m.Recipient == recipient).ToList();

    return Results.Ok(messages);
})
.WithName("ListSimulatedSms")
.WithOpenApi();

app.Run();

public partial class Program { }
