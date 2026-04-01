using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public interface ISubscriptionService
{
    SubscriptionEntry Add(string url);
    IReadOnlyList<SubscriptionEntry> List();
}

public sealed class SubscriptionService : ISubscriptionService
{
    private readonly List<SubscriptionEntry> _items = new();
    private readonly object _lock = new();

    public SubscriptionEntry Add(string url)
    {
        var trimmed = (url ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Url must be non-empty.", nameof(url));
        }

        lock (_lock)
        {
            var item = new SubscriptionEntry(
                Guid.NewGuid().ToString("N"),
                trimmed,
                DateTimeOffset.UtcNow,
                _items.Count);

            _items.Add(item);
            return item;
        }
    }

    public IReadOnlyList<SubscriptionEntry> List()
    {
        lock (_lock)
        {
            return _items.ToArray();
        }
    }
}
