using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.ComponentTests;

public class SubscriptionsAddTests : TestContext
{
    [Fact]
    public void AddAction_WithNonEmptyUrl_RendersAddedEntry()
    {
        Services.AddScoped(_ => new HttpClient(new FakeHandler())
        {
            BaseAddress = new Uri("http://localhost:5163/api/")
        });
        Services.AddScoped<SubscriptionsApiClient>();

        var cut = RenderComponent<Subscriptions>();

        cut.Find("#subscription-url").Input("https://example.com/feed");
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Contains("https://example.com/feed", cut.Markup));
    }

    private sealed class FakeHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Get)
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"subscriptions\":[]}", Encoding.UTF8, "application/json")
                });
            }

            var payload = new
            {
                subscription = new
                {
                    id = "1",
                    url = "https://example.com/feed",
                    addedAtUtc = DateTimeOffset.UtcNow,
                    displayOrder = 0
                }
            };

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Created)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            });
        }
    }
}
