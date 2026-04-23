using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class ReportService
{
    private readonly ITracer _tracer;

    public ReportService(ITracer tracer)
    {
        _tracer = tracer;
    }

    public void BuildReport()
    {
        _tracer.StartTrace();

        Thread.Sleep(150);

        _tracer.StopTrace();
    }
}