using HelpDesk.Api.Data;
using HelpDesk.Core.Users;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Api.Auth;

// IHD-72: creates user accounts and checks passwords at login.
public sealed class AccountService
{
    public const int MinimumPasswordLength = 8;

    private readonly HelpDeskDbContext _db;
    private readonly IPasswordHasher<UserAccount> _hasher;

    public AccountService(HelpDeskDbContext db, IPasswordHasher<UserAccount> hasher, IConfiguration configuration)
    {
        _db = db;
        _hasher = hasher;
        CompanyDomain = configuration["Auth:CompanyDomain"] ?? "logistics.example";
    }

    public string CompanyDomain { get; }

    // SR-01, SR-02: a new employee registers as a requester.
    public UserAccount Register(string? email, string? password, string? displayName) =>
        Create(email, password, displayName, UserRole.Requester);

    // SR-03: IT staff and IT Manager accounts are created by the seed, not by registration.
    // NFR-03: only the salted hash of the password is stored.
    public UserAccount Create(string? email, string? password, string? displayName, UserRole role)
    {
        if (!CompanyEmail.BelongsToCompany(email, CompanyDomain))
        {
            throw new ArgumentException($"Only email addresses of the company domain ({CompanyDomain}) can register.");
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("A name is required.");
        }

        if (password is null || password.Length < MinimumPasswordLength)
        {
            throw new ArgumentException($"The password must have at least {MinimumPasswordLength} characters.");
        }

        var normalized = CompanyEmail.Normalize(email!);
        if (_db.Users.Any(u => u.Email == normalized))
        {
            throw new InvalidOperationException("An account with this email address already exists.");
        }

        var account = new UserAccount { Email = normalized, DisplayName = displayName.Trim(), Role = role };
        account.PasswordHash = _hasher.HashPassword(account, password);

        _db.Users.Add(account);
        _db.SaveChanges();
        return account;
    }

    // SR-01: returns the account when the email and password match, otherwise null.
    // The same answer is given for an unknown email and a wrong password.
    public UserAccount? FindByLogin(string? email, string? password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var normalized = CompanyEmail.Normalize(email);
        var account = _db.Users.SingleOrDefault(u => u.Email == normalized);
        if (account is null)
        {
            return null;
        }

        var result = _hasher.VerifyHashedPassword(account, account.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.PasswordHash = _hasher.HashPassword(account, password);
            _db.SaveChanges();
        }

        return account;
    }
}
