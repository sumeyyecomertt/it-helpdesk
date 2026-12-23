using HelpDesk.Core.Users;

namespace HelpDesk.Tests.Users;

// IHD-72 / SR-02: registration is allowed only with an email address of the company domain.
public class CompanyEmailTests
{
    private const string Domain = "logistics.example";

    [Theory]
    [InlineData("ayse.demir@logistics.example")]
    [InlineData("AYSE.DEMIR@Logistics.Example")]
    [InlineData("  ayse.demir@logistics.example  ")]
    public void EmailOfCompanyDomain_IsAccepted(string email)
    {
        Assert.True(CompanyEmail.BelongsToCompany(email, Domain));
    }

    [Theory]
    [InlineData("ayse.demir@gmail.com")]
    [InlineData("ayse.demir@logistics.example.com")]
    [InlineData("ayse.demir@mylogistics.example")]
    [InlineData("ayse.demir@sub.logistics.example")]
    [InlineData("logistics.example@gmail.com")]
    public void EmailOutsideCompanyDomain_IsRejected(string email)
    {
        Assert.False(CompanyEmail.BelongsToCompany(email, Domain));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ayse.demir")]
    [InlineData("@logistics.example")]
    [InlineData("ayse@demir@logistics.example")]
    [InlineData("ayse demir@logistics.example")]
    public void InvalidEmail_IsRejected(string? email)
    {
        Assert.False(CompanyEmail.BelongsToCompany(email, Domain));
    }

    [Fact]
    public void Normalize_TrimsAndLowersTheEmail()
    {
        Assert.Equal("ayse.demir@logistics.example", CompanyEmail.Normalize("  Ayse.Demir@Logistics.Example "));
    }
}
