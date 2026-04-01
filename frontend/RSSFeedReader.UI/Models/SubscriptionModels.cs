namespace RSSFeedReader.UI.Models;

public sealed record AddSubscriptionRequest(string Url);

public sealed record SubscriptionEntry(string Id, string Url, DateTimeOffset AddedAtUtc, int DisplayOrder);

public sealed record AddSubscriptionResponse(SubscriptionEntry Subscription);

public sealed record ListSubscriptionsResponse(List<SubscriptionEntry> Subscriptions);
