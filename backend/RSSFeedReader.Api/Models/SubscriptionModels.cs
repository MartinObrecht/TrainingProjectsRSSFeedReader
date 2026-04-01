namespace RSSFeedReader.Api.Models;

public sealed record AddSubscriptionRequest(string Url);

public sealed record SubscriptionEntry(string Id, string Url, DateTimeOffset AddedAtUtc, int DisplayOrder);

public sealed record AddSubscriptionResponse(SubscriptionEntry Subscription);

public sealed record ListSubscriptionsResponse(IReadOnlyList<SubscriptionEntry> Subscriptions);
