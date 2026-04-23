namespace Tracer.Core.Internal;

internal class ThreadTraceInfo
{
    public int ThreadId { get; }
    public Stack<MethodTraceInfo> MethodStack { get; }
    public List<MethodTraceInfo> RootMethods { get; }

    public ThreadTraceInfo(int threadId)
    {
        ThreadId = threadId;
        MethodStack = new Stack<MethodTraceInfo>();
        RootMethods = new List<MethodTraceInfo>();
    }
}