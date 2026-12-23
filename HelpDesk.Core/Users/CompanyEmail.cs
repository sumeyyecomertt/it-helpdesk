namespace HelpDesk.Core.Users;

// IHD-72 / SR-02: only email addresses of the company domain may register.
public static class CompanyEmail
{
    public static bool BelongsToCompany(string? email, string companyDomain)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(companyDomain))
        {
            return false;
        }

        var address = Normalize(email);
        var at = address.IndexOf('@');
        if (at <= 0 || at != address.LastIndexOf('@') || address.Any(char.IsWhiteSpace))
        {
            return false;
        }

        var domain = address[(at + 1)..];
        return domain == Normalize(companyDomain).TrimStart('@');
    }

    public static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
