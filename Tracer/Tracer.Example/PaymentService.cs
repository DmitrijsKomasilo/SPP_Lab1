using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class PaymentService
{
    private readonly ITracer _tracer;
    private readonly NotificationService _notificationService;

    public PaymentService(ITracer tracer)
    {
        _tracer = tracer;
        _notificationService = new NotificationService(tracer);
    }

    public void TakePayment()
    {
        _tracer.StartTrace();

        Thread.Sleep(120);
        _notificationService.SendReceipt();
        Thread.Sleep(30);

        _tracer.StopTrace();
    }
}