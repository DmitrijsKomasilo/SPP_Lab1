using System.Diagnostics;

namespace Tracer.Core.Internal;

internal class MethodTraceInfo
{
    public string MethodName { get; }
    public string ClassName { get; }
    public Stopwatch Stopwatch { get; }
    public List<MethodTraceInfo> InnerMethods { get; }

    public MethodTraceInfo(string methodName, string className)
    {
        MethodName = methodName;
        ClassName = className;
        Stopwatch = new Stopwatch();
        InnerMethods = new List<MethodTraceInfo>();
    }
}