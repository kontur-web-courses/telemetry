using System.Diagnostics.Metrics;

namespace telemetry;

public class Metrics
{
    public const string MeterName = nameof(Metrics);

    private readonly Counter<int> indexRequestsCount;
    private readonly Histogram<double> indexRequestsTime;

    public Metrics(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create(MeterName);
        indexRequestsCount = meter.CreateCounter<int>("requests.index.count", "pcs", "Количество запросов к главной странице");
        indexRequestsTime = meter.CreateHistogram<double>("requests.index.time", "ms", "Время обработки запроса к главной странице");
    }

    public void RequestToIndex(TimeSpan elapsed)
    {
        indexRequestsCount.Add(1);
        indexRequestsTime.Record(elapsed.TotalMilliseconds);
    }
}
