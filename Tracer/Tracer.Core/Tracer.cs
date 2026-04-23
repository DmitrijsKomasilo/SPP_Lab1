using System.Diagnostics;
using System.Threading;
using Tracer.Core.Internal;
using Tracer.Core.Interfaces;
using Tracer.Core.Models;

namespace Tracer.Core;

public class Tracer : ITracer
{
    private readonly Dictionary<int, ThreadTraceInfo> _threads = new();
    private readonly object _lock = new();

    public void StartTrace()
    {
        int threadId = Thread.CurrentThread.ManagedThreadId;

        var methodData = GetCallingMethodData();
        var methodInfo = new MethodTraceInfo(methodData.MethodName, methodData.ClassName);

        lock (_lock)
        {
            if (!_threads.ContainsKey(threadId))
            {
                _threads[threadId] = new ThreadTraceInfo(threadId);
            }

            _threads[threadId].MethodStack.Push(methodInfo);
        }

        methodInfo.Stopwatch.Start();
    }

    public void StopTrace()
    {
        int threadId = Thread.CurrentThread.ManagedThreadId;

        lock (_lock)
        {
            if (!_threads.ContainsKey(threadId))
            {
                throw new InvalidOperationException("StopTrace was called before StartTrace in the current thread.");
            }

            ThreadTraceInfo threadTrace = _threads[threadId];

            if (threadTrace.MethodStack.Count == 0)
            {
                throw new InvalidOperationException("Method stack is empty. StopTrace was called too many times.");
            }

            MethodTraceInfo finishedMethod = threadTrace.MethodStack.Pop();
            finishedMethod.Stopwatch.Stop();

            if (threadTrace.MethodStack.Count > 0)
            {
                MethodTraceInfo parentMethod = threadTrace.MethodStack.Peek();
                parentMethod.InnerMethods.Add(finishedMethod);
            }
            else
            {
                threadTrace.RootMethods.Add(finishedMethod);
            }
        }
    }

    public TraceResult GetTraceResult()
    {
        lock (_lock)
        {
            var threadResults = _threads.Values
                .Select(ConvertThreadTraceInfoToResult)
                .OrderBy(t => t.ThreadId)
                .ToList();

            return new TraceResult(threadResults);
        }
    }

    private static ThreadTraceResult ConvertThreadTraceInfoToResult(ThreadTraceInfo threadInfo)
    {
        List<MethodTraceResult> methods = threadInfo.RootMethods
            .Select(ConvertMethodTraceInfoToResult)
            .ToList();

        long totalTime = methods.Sum(m => m.ExecutionTimeMs);

        return new ThreadTraceResult(threadInfo.ThreadId, totalTime, methods);
    }

    private static MethodTraceResult ConvertMethodTraceInfoToResult(MethodTraceInfo methodInfo)
    {
        List<MethodTraceResult> innerMethods = methodInfo.InnerMethods
            .Select(ConvertMethodTraceInfoToResult)
            .ToList();

        return new MethodTraceResult(
            methodInfo.MethodName,
            methodInfo.ClassName,
            methodInfo.Stopwatch.ElapsedMilliseconds,
            innerMethods);
    }

    private static (string MethodName, string ClassName) GetCallingMethodData()
    {
        var stackTrace = new StackTrace();

        var frame = stackTrace.GetFrame(2);
        var method = frame?.GetMethod();

        string methodName = method?.Name ?? "UnknownMethod";
        string className = method?.DeclaringType?.Name ?? "UnknownClass";

        return (methodName, className);
    }
} 