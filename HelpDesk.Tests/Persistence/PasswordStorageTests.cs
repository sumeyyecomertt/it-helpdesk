using HelpDesk.Api.Auth;
using HelpDesk.Api.Data;
using HelpDesk.Core.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests.Persistence;

// IHD-72 / NFR-03: 100% of stored user passwords are salted hashes,
// checked over all user records in a real SQLite test database.
public class PasswordStorageTests : IClassFixture<HelpDeskApiFactory>
{
    private const string SamePassword = "Same-Test-Pass-2026";

    private readonly HelpDeskApiFactory _factory;

    public PasswordStorageTests(HelpDeskApiFactory factory) => _factory = factory;

    [Fact]
    public void AllStoredPasswords_AreSaltedHashes_NeverPlainText()
    {
        // Two users with the same password: a salted hash must differ between them.
        var passwords = new Dictionary<string, string>
        {
            ["Hash Requester One"] = SamePassword,
            ["Hash Requester Two"] = SamePassword,
            ["Hash IT Staff"] = "Other-Test-Pass-2026",
            ["Hash IT Manager"] = "Third-Test-Pass-2026"
        };
        var roles = new[] { UserRole.Requester, UserRole.Requester, UserRole.Technician, UserRole.ITManager };

        using (var scope = _factory.Services.CreateScope())
        {
            var accounts = scope.ServiceProvider.GetRequiredService<AccountService>();
            var i = 0;
            foreach (var (name, password) in passwords)
            {
                var email = $"hash.user{i}@{accounts.CompanyDomain}";
                accounts.Create(email, password, name, roles[i]);
                i++;
            }
        }

        using var readScope = _factory.Services.CreateScope();
        var db = readScope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        var hasher = readScope.ServiceProvider.GetRequiredService<IPasswordHasher<UserAccount>>();
        var stored = db.Users.AsNoTracking().ToList();

        Assert.NotEmpty(stored);
        foreach (var user in stored)
        {
            var password = passwords[user.DisplayName];
            Assert.False(string.IsNullOrWhiteSpace(user.PasswordHash));
            Assert.NotEqual(password, user.PasswordHash);
            Assert.DoesNotContain(password, user.PasswordHash);
            Assert.NotEqual(
                PasswordVerificationResult.Failed,
                hasher.VerifyHashedPassword(user, user.PasswordHash, password));
        }

        var sameHashes = stored.Where(u => passwords[u.DisplayName] == SamePassword).Select(u => u.PasswordHash).ToList();
        Assert.Equal(2, sameHashes.Count);
        Assert.NotEqual(sameHashes[0], sameHashes[1]);
    }

    [Fact]
    public void UserTable_HasNoColumnForThePlainPassword()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        var passwordColumns = db.Model.FindEntityType(typeof(UserAccount))!
            .GetProperties()
            .Select(p => p.Name)
            .Where(name => name.Contains("Password", StringComparison.OrdinalIgnoreCase));

        Assert.Equal(new[] { nameof(UserAccount.PasswordHash) }, passwordColumns);
    }

    [Fact]
    public void RegisterWithEmailOutsideCompanyDomain_IsRejectedAndNothingIsStored()
    {
        using var scope = _factory.Services.CreateScope();
        var accounts = scope.ServiceProvider.GetRequiredService<AccountService>();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();

        var error = Record.Exception(() => accounts.Register("outsider@gmail.com", "Outside-Pass-2026", "Outsider"));

        Assert.IsType<ArgumentException>(error);
        Assert.False(db.Users.Any(u => u.Email == "outsider@gmail.com"));
    }
}
