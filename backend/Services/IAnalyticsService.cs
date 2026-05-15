namespace Airmaster.OrderManagement.Api.Services;

public interface IAnalyticsService
{
    void TrackEvent(string eventName, IDictionary<string, string> properties);
    IEnumerable<object> GetEvents();
}
