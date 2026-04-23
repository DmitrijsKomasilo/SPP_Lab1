using System.Threading;
using Tracer.Core;
using Xunit;

namespace Tracer.Core.Tests;

public class TracerTests
{
    [Fact]
    public void SingleMethod_ShouldBeTraced()
    {
        var tracer = new Tracer();

        tracer.StartTrace();
        Thread.Sleep(100);
        tracer.StopTrace();

        var result = tracer.GetTraceResult();

        Assert.Single(result.Threads);

        var thread = result.Threads[0];
        Assert.Single(thread.Methods);

        var method = thread.Methods[0];

        Assert.True(method.ExecutionTimeMs > 0);
    }

    [Fact]
    public void NestedMethods_ShouldBeNestedCorrectly()
    {
        var tracer = new Tracer();

        void Inner()
        {
            tracer.StartTrace();
            Thread.Sleep(50);
            tracer.StopTrace();
        }

        void Outer()
        {
            tracer.StartTrace();
            Inner();
            tracer.StopTrace();
        }

        Outer();

        var result = tracer.GetTraceResult();

        var thread = result.Threads[0];
        var outerMethod = thread.Methods[0];

        Assert.Single(outerMethod.InnerMethods);
    }

    [Fact]
    public void MultipleThreads_ShouldBeTrackedSeparately()
    {
        var tracer = new Tracer();

        Thread thread = new Thread(() =>
        {
            tracer.StartTrace();
            Thread.Sleep(100);
            tracer.StopTrace();
        });

        thread.Start();

        tracer.StartTrace();
        Thread.Sleep(100);
        tracer.StopTrace();

        thread.Join();

        var result = tracer.GetTraceResult();

        Assert.True(result.Threads.Count >= 2);
    }

    [Fact]
    public void ThreadTime_ShouldBeSumOfRootMethods()
    {
        var tracer = new Tracer();

        tracer.StartTrace();
        Thread.Sleep(100);
        tracer.StopTrace();

        tracer.StartTrace();
        Thread.Sleep(200);
        tracer.StopTrace();

        var result = tracer.GetTraceResult();

        var thread = result.Threads[0];

        Assert.True(thread.ExecutionTimeMs >= 300);
    }
}
        