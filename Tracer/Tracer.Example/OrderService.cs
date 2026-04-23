using Tracer.Core.Interfaces;

namespace Tracer.Example;

public class OrderService
{
    private readonly ITracer _tracer;
    private readonly PaymentService _paymentService;

    public OrderService(ITracer tracer)
    {
        _tracer = tracer;
        _paymentService = new PaymentService(tracer);
    }

    public void ProcessOrder()
    {
        _tracer.StartTrace();

        Thread.Sleep(80);
        _paymentService.TakePayment();
        Thread.Sleep(40);

        _tracer.StopTrace();
    }
}