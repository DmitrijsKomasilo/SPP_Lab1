using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class NotificationService
{
    private readonly ITracer _tracer;

    public NotificationService(ITracer tracer)
    {
        _tracer = tracer;
    }

    public void SendReceipt()
    {
        _tracer.StartTrace();

        Thread.Sleep(70);

        _tracer.StopTrace();
    }
}