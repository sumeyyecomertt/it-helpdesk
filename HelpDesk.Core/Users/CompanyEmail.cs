namespace HelpDesk.Core.Users;

// IHD-72 / SR-02: only email addresses of the company domain may register.
public static class CompanyEmail
{
    public static bool BelongsToCompany(string? email, string companyDomain)
    {
        // IHD-72 Red: not implemented yet.
        return false;
    }

    public static string Normalize(string email) => email;
}
