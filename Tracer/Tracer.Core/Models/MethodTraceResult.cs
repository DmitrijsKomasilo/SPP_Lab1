namespace Tracer.Core.Models;

public class MethodTraceResult
{
    public string MethodName { get; }
    public string ClassName { get; }
    public long ExecutionTimeMs { get; }
    public IReadOnlyList<MethodTraceResult> InnerMethods { get; }

    public MethodTraceResult(
        string methodName,
        string className,
        long executionTimeMs,
        IReadOnlyList<MethodTraceResult> innerMethods)
    {
        MethodName = methodName;
        ClassName = className;
        ExecutionTimeMs = executionTimeMs;
        InnerMethods = innerMethods;
    }
}