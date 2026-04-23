namespace Tracer.Core.Models;

public class TraceResult
{
    public IReadOnlyList<ThreadTraceResult> Threads { get; }

    public TraceResult(IReadOnlyList<ThreadTraceResult> threads)
    {
        Threads = threads;
    }
}