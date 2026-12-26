using BudgetApp.Data;
using BudgetApp.Entities;
using BudgetApp.ServiceContracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BudgetApp.IntegrationTests;

public class HomePageTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public HomePageTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Home/Index")]
    public async Task GuestsSeeWelcomeAndAccountLinks(string url)
    {
        using var app = CreateApp(IdentityConstants.ApplicationScheme);
        using var client = app.CreateClient();
        using var response = await client.GetAsync(url);

        response.EnsureSuccessStatusCode();
        Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Welcome to", html);
        Assert.Contains("href=\"/Account/Register\">Get Started</a>", html);
        Assert.Contains("href=\"/Account/Login\">Log In</a>", html);
        Assert.DoesNotContain("Net cash flow", html);
    }

    [Fact]
    public async Task SignedInUsersSeeCurrentTotalsAndBudgetLinks()
    {
        using var app = CreateApp(TestAuthHandler.AuthenticationScheme);
        using var client = app.CreateClient();
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BudgetDbContext>();
        var today = DateTime.Today;
        var service = scope.ServiceProvider.GetRequiredService<ITransactionService>();
        var before = await service.GetMonthlySummaryAsync(today);
        using var response = await client.GetAsync("/");
        response.EnsureSuccessStatusCode();

        var html = await response.Content.ReadAsStringAsync();
        Assert.True(response.Headers.CacheControl?.NoStore);
        Assert.Contains(today.ToString("MMMM yyyy"), html);
        Assert.Contains(before.Income.ToString("C2"), html);
        Assert.Contains(before.Expenses.ToString("C2"), html);
        Assert.Contains(before.Net.ToString("C2"), html);
        Assert.Contains("Shared budget summary", html);
        Assert.Contains("Net cash flow", html);
        Assert.Contains("href=\"/Transaction\">View Transactions</a>", html);
        Assert.Contains("href=\"/Category\">Manage Categories</a>", html);
        Assert.DoesNotContain("Get Started", html);

        db.Transactions.Add(new Transaction { Date = today, Amount = -12.34m, CategoryId = 2 });
        await db.SaveChangesAsync();
        var refreshed = await client.GetStringAsync("/");
        Assert.Contains((before.Expenses + 12.34m).ToString("C2"), refreshed);
        Assert.Contains((before.Net - 12.34m).ToString("C2"), refreshed);
    }

    [Fact]
    public async Task SummaryUsesOnlyTransactionsInTheRequestedMonth()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<BudgetDbContext>();
        var service = scope.ServiceProvider.GetRequiredService<ITransactionService>();
        var start = new DateTime(2000, 12, 1);
        var end = start.AddMonths(1);

        var empty = await service.GetMonthlySummaryAsync(start);
        Assert.Equal(0m, empty.Income);
        Assert.Equal(0m, empty.Expenses);

        db.Transactions.AddRange(
            new Transaction { Date = start.AddDays(-1), Amount = 999m, CategoryId = 1 },
            new Transaction { Date = start, Amount = 40.50m, CategoryId = 1 },
            new Transaction { Date = start.AddDays(1), Amount = 15m, CategoryId = 1 },
            new Transaction { Date = start.AddDays(2), Amount = null, CategoryId = 1 },
            new Transaction { Date = end.AddSeconds(-1), Amount = -60m, CategoryId = 2 },
            new Transaction { Date = end, Amount = -999m, CategoryId = 2 }
        );
        await db.SaveChangesAsync();

        var summary = await service.GetMonthlySummaryAsync(start.AddDays(10));
        Assert.Equal(start, summary.Month);
        Assert.Equal(55.50m, summary.Income);
        Assert.Equal(60m, summary.Expenses);
        Assert.Equal(-4.50m, summary.Net);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LoanCalculatorIsPublic(bool signedIn)
    {
        using var app = CreateApp(signedIn ? TestAuthHandler.AuthenticationScheme : IdentityConstants.ApplicationScheme);
        using var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var html = await client.GetStringAsync("/loan-calculator");
        Assert.Contains("Loan amount", html);
        Assert.Contains("Monthly payment", html);
        Assert.DoesNotContain("validation-summary-errors", html);
    }

    [Fact]
    public async Task MissingRateDoesNotProduceAZeroInterestPayment()
    {
        using var client = _factory.CreateClient();
        var html = await client.GetStringAsync("/loan-calculator?Amount=12000&Term=1");
        Assert.Contains("validation-summary-errors", html);
        Assert.DoesNotContain("$1,000.00", html);
    }

    [Theory]
    [InlineData("25,000", "6.5", "5", "$489.15")]
    [InlineData("12000", "0", "1", "$1,000.00")]
    [InlineData("100", "-1", "5", "Enter a non-negative annual interest rate.")]
    [InlineData("100", "5", "0", "Enter a positive number of years.")]
    public async Task LoanCalculatorRendersResultForGuests(string amount, string rate, string term, string expected)
    {
        using var app = CreateApp(IdentityConstants.ApplicationScheme);
        using var client = app.CreateClient();
        var html = await client.GetStringAsync($"/loan-calculator?Amount={amount}&Rate={rate}&Term={term}");
        Assert.Contains(expected, html);
    }

    private WebApplicationFactory<Program> CreateApp(string scheme) =>
        _factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
                services.PostConfigure<AuthenticationOptions>(options =>
                    options.DefaultAuthenticateScheme = scheme
                )
            )
        );
}
