namespace Tracer.Core.Models;

public class ThreadTraceResult
{
    public int ThreadId { get; }
    public long ExecutionTimeMs { get; }
    public IReadOnlyList<MethodTraceResult> Methods { get; }

    public ThreadTraceResult(
        int threadId,
        long executionTimeMs,
        IReadOnlyList<MethodTraceResult> methods)
    {
        ThreadId = threadId;
        ExecutionTimeMs = executionTimeMs;
        Methods = methods;
    }
}