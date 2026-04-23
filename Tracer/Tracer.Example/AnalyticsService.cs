using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class AnalyticsService
{
    private readonly ITracer _tracer;

    public AnalyticsService(ITracer tracer)
    {
        _tracer = tracer;
    }

    public void CalculateStatistics()
    {
        _tracer.StartTrace();

        Thread.Sleep(180);

        _tracer.StopTrace();
    }
}