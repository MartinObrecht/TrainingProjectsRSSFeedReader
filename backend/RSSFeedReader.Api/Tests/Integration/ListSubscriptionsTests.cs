using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RSSFeedReader.Api.IntegrationTests;

public class ListSubscriptionsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ListSubscriptionsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetSubscriptions_AfterMultipleAdds_ReturnsInsertionOrder()
    {
        var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/api/subscriptions", new { url = "https://one.example/feed" });
        await client.PostAsJsonAsync("/api/subscriptions", new { url = "https://two.example/feed" });

        var response = await client.GetAsync("/api/subscriptions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var payload = await response.Content.ReadFromJsonAsync<ListResponse>();
        Assert.NotNull(payload);
        Assert.Equal(2, payload!.Subscriptions.Count);
        Assert.Equal("https://one.example/feed", payload.Subscriptions[0].Url);
        Assert.Equal("https://two.example/feed", payload.Subscriptions[1].Url);
        Assert.True(payload.Subscriptions[0].DisplayOrder < payload.Subscriptions[1].DisplayOrder);
    }

    private sealed record ListResponse(List<SubscriptionPayload> Subscriptions);
    private sealed record SubscriptionPayload(string Url, int DisplayOrder);
}
