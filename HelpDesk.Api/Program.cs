using System.Text.Json.Serialization;
using HelpDesk.Api.Tickets;
using HelpDesk.Core.Tickets;
using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JsonOptions>(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<InMemoryTicketStore>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/tickets", (CreateTicketRequest request, TimeProvider clock, InMemoryTicketStore store) =>
{
    try
    {
        var ticket = new Ticket(
            clock,
            request.WhatHappened ?? string.Empty,
            request.Where ?? string.Empty);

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

app.MapPatch("/tickets/{id:int}/status", (int id, ChangeTicketStatusRequest request, InMemoryTicketStore store) =>
{
    if (!store.TryGet(id, out var ticket) || ticket is null)
    {
        return Results.NotFound(new { error = $"Ticket {id} was not found." });
    }

    try
    {
        lock (ticket)
        {
            switch (request.Status)
            {
                case TicketStatus.InProgress:
                    if (ticket.Status != TicketStatus.Closed
                        && ticket.AssignedTechnician is null
                        && !string.IsNullOrWhiteSpace(request.Technician))
                    {
                        ticket.Assign(request.Technician);
                    }

                    ticket.StartWork(request.Technician);
                    break;

                case TicketStatus.Closed:
                    ticket.Close();
                    break;

                default:
                    ticket.ChangeStatus(request.Status);
                    break;
            }

            return Results.Ok(TicketResponse.From(id, ticket));
        }
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
})
.WithName("ChangeTicketStatus")
.WithOpenApi();

app.Run();

public partial class Program { }
