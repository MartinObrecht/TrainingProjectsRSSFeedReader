using System.Net;
using System.Net.Http;
using System.Text;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.ComponentTests;

public class SubscriptionsListTests : TestContext
{
    [Fact]
    public void InitialLoad_WithItems_RendersListInDisplayOrder()
    {
        Services.AddScoped(_ => new HttpClient(new ListHandler())
        {
            BaseAddress = new Uri("http://localhost:5163/api/")
        });
        Services.AddScoped<SubscriptionsApiClient>();

        var cut = RenderComponent<Subscriptions>();

        cut.WaitForAssertion(() =>
        {
            var items = cut.FindAll("li");
            Assert.Equal(2, items.Count);
            Assert.Equal("https://one.example/feed", items[0].TextContent.Trim());
            Assert.Equal("https://two.example/feed", items[1].TextContent.Trim());
        });
    }

    [Fact]
    public void InitialLoad_WithNoItems_ShowsEmptyState()
    {
        Services.AddScoped(_ => new HttpClient(new EmptyListHandler())
        {
            BaseAddress = new Uri("http://localhost:5163/api/")
        });
        Services.AddScoped<SubscriptionsApiClient>();

        var cut = RenderComponent<Subscriptions>();

        cut.WaitForAssertion(() => Assert.Contains("No subscriptions yet.", cut.Markup));
    }

    private sealed class ListHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var json = "{\"subscriptions\":[{\"id\":\"1\",\"url\":\"https://one.example/feed\",\"addedAtUtc\":\"2026-03-31T00:00:00Z\",\"displayOrder\":0},{\"id\":\"2\",\"url\":\"https://two.example/feed\",\"addedAtUtc\":\"2026-03-31T00:00:01Z\",\"displayOrder\":1}]}";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class EmptyListHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"subscriptions\":[]}", Encoding.UTF8, "application/json")
            });
        }
    }
}
