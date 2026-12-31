using System.Net;
using Xunit;

namespace BudgetApp.IntegrationTests;

public class CategoryIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;

    public CategoryIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_CategoryIndex_ReturnsSuccess_WhenAuthenticated()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/Category/Index");

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("Budget", content);
    }

    [Fact]
    public async Task Post_CategoryCreate_ReturnsRedirectToIndex_WhenAuthenticated()
    {
        // Arrange
        using var client = await _factory.CreateFormClientAsync();
        var formData = new Dictionary<string, string> { { "Name", "IntegrationTestCategory" } };
        var content = new FormUrlEncodedContent(formData);

        // Act
        var response = await client.PostAsync("/Category/Create", content);

        // Assert
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        // ActionName Index in CategoryController will redirect to /Category or /Category/Index
        Assert.Contains("Category", response.Headers.Location.OriginalString);
    }

    [Fact]
    public async Task AjaxCreate_ShowsSuccessOnceAfterReload()
    {
        using var client = await _factory.CreateFormClientAsync();
        client.DefaultRequestHeaders.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.PostAsync("/Category/Create",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["Name"] = "Travel" }));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        const string message = "Category created successfully.";
        Assert.Contains(message, await client.GetStringAsync("/Category"));
        Assert.DoesNotContain(message, await client.GetStringAsync("/Category"));
    }

    [Fact]
    public async Task AjaxEdit_MissingCategory_ReturnsErrorToastWithoutReload()
    {
        using var client = await _factory.CreateFormClientAsync();
        client.DefaultRequestHeaders.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.PostAsync("/Category/Edit/999999",
            new FormUrlEncodedContent(new Dictionary<string, string> { ["Name"] = "Travel" }));

        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Unable to update the category", html);
        Assert.Contains("role=\"alert\"", html);
        Assert.DoesNotContain("Unable to update the category", await client.GetStringAsync("/Category"));
    }
}
