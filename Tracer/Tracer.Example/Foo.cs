using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class Foo
{
    private readonly ITracer _tracer;
    private readonly Bar _bar;

    public Foo(ITracer tracer)
    {
        _tracer = tracer;
        _bar = new Bar(tracer);
    }

    public void MyMethod()
    {
        _tracer.StartTrace();

        Thread.Sleep(100);
        _bar.InnerMethod();
        Thread.Sleep(50);

        _tracer.StopTrace();
    }
}