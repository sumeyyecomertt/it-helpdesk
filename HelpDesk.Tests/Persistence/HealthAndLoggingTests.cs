using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using HelpDesk.Api.Data;
using HelpDesk.Core.Users;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HelpDesk.Tests.Persistence;

// IHD-59: /health checks the database, and rejected changes are logged without personal data.
public class HealthAndLoggingTests : IClassFixture<HelpDeskApiFactory>
{
    private readonly HelpDeskApiFactory _factory;

    public HealthAndLoggingTests(HelpDeskApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Health_WithReachableDatabase_ReturnsOk()
    {
        var response = await _factory.CreateClient().GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"database\":\"ok\"", body);
    }

    [Fact]
    public async Task Health_WithUnreachableDatabase_ReturnsServiceUnavailableAndLogsError()
    {
        var logs = new ListLoggerProvider();
        using var factory = new UnreachableDatabaseFactory(logs);

        var response = await factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Contains(logs.Messages, m => m.StartsWith("Error") && m.Contains("Health check failed"));
    }

    [Fact]
    public async Task RejectedStatusChange_IsLoggedWithoutPersonalData()
    {
        var logs = new ListLoggerProvider();
        using var factory = _factory.WithWebHostBuilder(b => b.ConfigureLogging(l => l.AddProvider(logs)));
        var client = await factory.LoginAsync("Ayse Demir", UserRole.Requester);

        var created = await client.PostAsJsonAsync("/tickets", new
        {
            whatHappened = "Printer not working",
            where = "Head office, room 101"
        });
        var id = (await created.Content.ReadFromJsonAsync<CreatedTicket>())!.Id;

        // A New ticket cannot be closed directly, so this change is rejected.
        var response = await client.PatchAsJsonAsync($"/tickets/{id}/status", new { status = "Closed" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var warning = Assert.Single(logs.Messages, m => m.StartsWith("Warning") && m.Contains($"ticket {id};"));
        Assert.Contains("Rejected status change to Closed", warning);
        Assert.DoesNotContain("Ayse Demir", string.Join("\n", logs.Messages));
        Assert.DoesNotContain(TestUsers.EmailOf("Ayse Demir"), string.Join("\n", logs.Messages));
        Assert.DoesNotContain(TestUsers.Password, string.Join("\n", logs.Messages));
        Assert.DoesNotContain("Printer not working", string.Join("\n", logs.Messages));
    }

    private sealed record CreatedTicket(int Id);
}

// Starts the API with a database file in a folder that does not exist, so SQLite cannot open it.
public sealed class UnreachableDatabaseFactory : WebApplicationFactory<Program>
{
    private readonly ILoggerProvider _logs;

    public UnreachableDatabaseFactory(ILoggerProvider logs) => _logs = logs;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var missingFolder = Path.Combine(Path.GetTempPath(), $"helpdesk-missing-{Guid.NewGuid():N}");

        builder.UseSetting("Database:Seed", "false");
        builder.ConfigureLogging(l => l.AddProvider(_logs));
        builder.ConfigureTestServices(services =>
        {
            var options = services.Single(d => d.ServiceType == typeof(DbContextOptions<HelpDeskDbContext>));
            services.Remove(options);
            services.AddDbContext<HelpDeskDbContext>(o =>
                o.UseSqlite($"Data Source={Path.Combine(missingFolder, "helpdesk.db")}"));
        });
    }
}

// Keeps every log line in memory so a test can check what was written.
public sealed class ListLoggerProvider : ILoggerProvider
{
    private readonly ConcurrentQueue<string> _messages = new();

    public IReadOnlyCollection<string> Messages => _messages.ToArray();

    public ILogger CreateLogger(string categoryName) => new ListLogger(_messages);

    public void Dispose()
    {
    }

    private sealed class ListLogger : ILogger
    {
        private readonly ConcurrentQueue<string> _messages;

        public ListLogger(ConcurrentQueue<string> messages) => _messages = messages;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            _messages.Enqueue($"{logLevel}: {formatter(state, exception)}");
    }
}
