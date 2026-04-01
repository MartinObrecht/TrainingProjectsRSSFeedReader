using Microsoft.AspNetCore.Components;
using RSSFeedReader.UI.Models;
using RSSFeedReader.UI.Services;

namespace RSSFeedReader.UI.Pages;

public partial class SubscriptionsPage : ComponentBase
{
    [Inject] public required SubscriptionsApiClient ApiClient { get; set; }

    protected string UrlInput { get; set; } = string.Empty;
    protected string? ValidationMessage { get; set; }
    protected List<SubscriptionEntry> Subscriptions { get; } = [];

    protected override async Task OnInitializedAsync()
    {
        var current = await ApiClient.ListAsync();
        Subscriptions.Clear();
        Subscriptions.AddRange(current.OrderBy(x => x.DisplayOrder));
    }

    protected async Task HandleAddAsync()
    {
        ValidationMessage = null;

        if (string.IsNullOrWhiteSpace(UrlInput))
        {
            ValidationMessage = "Please provide a non-empty URL.";
            return;
        }

        var created = await ApiClient.AddAsync(UrlInput);
        if (created is null)
        {
            ValidationMessage = "Failed to add subscription.";
            return;
        }

        UrlInput = string.Empty;
        Subscriptions.Add(created);
        Subscriptions.Sort((a, b) => a.DisplayOrder.CompareTo(b.DisplayOrder));
    }
}
