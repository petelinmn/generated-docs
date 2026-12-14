// Example: a singleton that hands new samples to whoever subscribed.
// Module: blazor/recipes/realtime-dashboard (basics)
namespace Examples;

public sealed record Sample(long Tick, double Value);

public sealed class Ex01_MetricsFeed(ILogger<Ex01_MetricsFeed> logger)
{
    public event Action<Sample>? Published;

    public Sample? Latest { get; private set; }

    public int Subscribers => Published?.GetInvocationList().Length ?? 0;

    public void Publish(Sample sample)
    {
        Latest = sample;

        // One failing subscriber must not stop the others, nor the producer.
        foreach (var handler in Delegate.EnumerateInvocationList(Published))
        {
            try
            {
                handler(sample);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "A subscriber failed");
            }
        }
    }
}
