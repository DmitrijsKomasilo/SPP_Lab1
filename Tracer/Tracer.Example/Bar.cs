using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class Bar
{
    private readonly ITracer _tracer;

    public Bar(ITracer tracer)
    {
        _tracer = tracer;
    }

    public void InnerMethod()
    {
        _tracer.StartTrace();

        Thread.Sleep(200);

        _tracer.StopTrace();
    }
}