using System.Net;
using System.Net.Http;
using System.Text;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.ComponentTests;

public class SubscriptionsValidationTests : TestContext
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddAction_WithEmptyOrWhitespace_ShowsValidationAndDoesNotAdd(string value)
    {
        Services.AddScoped(_ => new HttpClient(new EmptyListHandler())
        {
            BaseAddress = new Uri("http://localhost:5163/api/")
        });
        Services.AddScoped<SubscriptionsApiClient>();

        var cut = RenderComponent<Subscriptions>();

        cut.Find("#subscription-url").Input(value);
        cut.Find("button").Click();

        cut.WaitForAssertion(() =>
        {
            Assert.Contains("Please provide a non-empty URL.", cut.Markup);
            Assert.DoesNotContain("<li>", cut.Markup);
        });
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
