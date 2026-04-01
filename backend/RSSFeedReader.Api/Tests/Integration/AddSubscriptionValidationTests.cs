using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.IntegrationTests;

public class AddSubscriptionValidationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AddSubscriptionValidationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task PostSubscription_WithEmptyOrWhitespaceUrl_ReturnsBadRequest(string value)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/subscriptions", new { url = value });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ProblemPayload>();
        Assert.NotNull(payload);
        Assert.Equal(400, payload!.Status);
    }

    private sealed record ProblemPayload(string? Title, int? Status, string? Detail);
}
