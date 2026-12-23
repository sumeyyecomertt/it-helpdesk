using HelpDesk.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Persistence;

// IHD-50: starts the real API with its own SQLite test database file.
// Each test class gets a new, empty database that is deleted afterwards.
public sealed class HelpDeskApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath =
        Path.Combine(Path.GetTempPath(), $"helpdesk-test-{Guid.NewGuid():N}.db");

    
    // IHD-52: lets a test hold saves so that two requests overlap (see SaveGate).
    public SaveGate SaveGate { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Database:Seed", "false");
        builder.UseSetting("Auth:CompanyDomain", TestUsers.Domain);

        builder.ConfigureTestServices(services =>
        {
            var options = services.Single(d => d.ServiceType == typeof(DbContextOptions<HelpDeskDbContext>));
            services.Remove(options);
                        services.AddDbContext<HelpDeskDbContext>(o => o
                .UseSqlite($"Data Source={_databasePath}")
                .AddInterceptors(SaveGate));
        });
    }

    // Reads the ticket with a new DbContext, so the value comes from the database file,
    // not from an object still held in memory.
    public StoredTicket? ReadStoredTicket(int id)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        return db.Tickets
            .AsNoTracking()
            .Where(t => EF.Property<int>(t, "Id") == id)
            .Select(t => new StoredTicket(t.WhatHappened, t.Where, t.Status, t.AssignedTechnician))
            .SingleOrDefault();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}

public sealed record StoredTicket(
    string WhatHappened,
    string Where,
    HelpDesk.Core.Tickets.TicketStatus Status,
    string? AssignedTechnician);
