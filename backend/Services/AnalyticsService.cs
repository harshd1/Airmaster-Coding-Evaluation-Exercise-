namespace Airmaster.OrderManagement.Api.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly List<object> _events = new();

    public void TrackEvent(string eventName, IDictionary<string, string> properties)
    {
        _events.Add(new { EventName = eventName, Properties = properties, Timestamp = DateTime.UtcNow });
    }

    public IEnumerable<object> GetEvents() => _events;
}
