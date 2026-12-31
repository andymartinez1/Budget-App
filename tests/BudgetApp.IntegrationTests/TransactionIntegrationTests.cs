using System.Net;
using Xunit;

namespace BudgetApp.IntegrationTests;

public class TransactionIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public TransactionIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_TransactionIndex_ReturnsSuccess_WhenAuthenticated()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/Transaction/Index");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Budget", content);
    }

    [Fact]
    public async Task Post_TransactionCreate_ShowsSuccess_WhenAuthenticated()
    {
        // Arrange
        using var client = await _factory.CreateFormClientAsync();

        // We need a category first for the foreign key
        var categoryData = new Dictionary<string, string> { { "Name", "TxCategory" } };
        var catResponse = await client.PostAsync(
            "/Category/Create",
            new FormUrlEncodedContent(categoryData)
        );
        Assert.Equal(HttpStatusCode.Redirect, catResponse.StatusCode);

        var formData = new Dictionary<string, string>
        {
            { "Name", "IntegrationTestTx" },
            { "Amount", "-100.00" },
            { "Date", DateTime.Now.ToString("yyyy-MM-dd") },
            { "CategoryId", "1" }, // In memory DB usually starts IDs from 1
        };
        var content = new FormUrlEncodedContent(formData);

        // Act
        var response = await client.PostAsync("/Transaction/Create", content);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("Transaction created successfully.", await client.GetStringAsync("/Transaction"));
    }

    [Fact]
    public async Task DeleteMissingTransaction_ShowsErrorAfterRedirect()
    {
        using var client = await _factory.CreateFormClientAsync();
        var response = await client.PostAsync("/Transaction/Delete/999999", null);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var html = await client.GetStringAsync(response.Headers.Location);
        Assert.Contains("Transaction not found.", html);
        Assert.DoesNotContain("Transaction deleted successfully.", html);
    }
}
