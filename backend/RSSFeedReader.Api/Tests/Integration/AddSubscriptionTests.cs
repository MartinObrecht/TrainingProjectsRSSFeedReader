using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.IntegrationTests;

public class AddSubscriptionTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AddSubscriptionTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostSubscription_WithNonEmptyUrl_ReturnsCreated()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/subscriptions", new
        {
            url = "https://example.com/feed"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<AddResponse>();
        Assert.NotNull(payload);
        Assert.Equal("https://example.com/feed", payload!.Subscription.Url);
    }

    private sealed record AddResponse(SubscriptionPayload Subscription);
    private sealed record SubscriptionPayload(string Url);
}
