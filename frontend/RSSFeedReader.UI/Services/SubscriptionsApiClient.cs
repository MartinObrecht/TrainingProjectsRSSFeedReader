using System.Net.Http.Json;
using RSSFeedReader.UI.Models;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionsApiClient(HttpClient httpClient)
{
    public async Task<SubscriptionEntry?> AddAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("subscriptions", new AddSubscriptionRequest(url), cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var payload = await response.Content.ReadFromJsonAsync<AddSubscriptionResponse>(cancellationToken: cancellationToken);
        return payload?.Subscription;
    }

    public async Task<IReadOnlyList<SubscriptionEntry>> ListAsync(CancellationToken cancellationToken = default)
    {
        var payload = await httpClient.GetFromJsonAsync<ListSubscriptionsResponse>("subscriptions", cancellationToken);
        return payload?.Subscriptions ?? [];
    }
}
