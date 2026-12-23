using HelpDesk.Api.Data;
using HelpDesk.Core.Users;
using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Api.Auth;

// IHD-72: creates user accounts and checks passwords at login.
public sealed class AccountService
{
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
    public UserAccount Create(string? email, string? password, string? displayName, UserRole role)
    {
        // IHD-72 Red: not implemented yet.
        throw new NotImplementedException();
    }
}
