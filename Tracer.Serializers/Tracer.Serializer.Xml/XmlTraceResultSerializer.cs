using System.Xml.Serialization;
using Tracer.Core.Models;
using Tracer.Serialization.Abstractions;

namespace Tracer.Serializer.Xml;

public class XmlTraceResultSerializer : ITraceResultSerializer
{
    public string Format => "xml";

    public void Serialize(TraceResult traceResult, Stream to)
    {
        var xmlTraceResult = XmlTraceResult.FromTraceResult(traceResult);

        var serializer = new XmlSerializer(typeof(XmlTraceResult));
        serializer.Serialize(to, xmlTraceResult);
    }
}

[XmlRoot("root")]
public class XmlTraceResult
{
    [XmlElement("thread")]
    public List<XmlThreadTraceResult> Threads { get; set; } = new();

    public static XmlTraceResult FromTraceResult(TraceResult traceResult)
    {
        return new XmlTraceResult
        {
            Threads = traceResult.Threads
                .Select(XmlThreadTraceResult.FromThreadTraceResult)
                .ToList()
        };
    }
}

public class XmlThreadTraceResult
{
    [XmlAttribute("id")]
    public int Id { get; set; }

    [XmlAttribute("time")]
    public string Time { get; set; } = string.Empty;

    [XmlElement("method")]
    public List<XmlMethodTraceResult> Methods { get; set; } = new();

    public static XmlThreadTraceResult FromThreadTraceResult(ThreadTraceResult threadTraceResult)
    {
        return new XmlThreadTraceResult
        {
            Id = threadTraceResult.ThreadId,
            Time = $"{threadTraceResult.ExecutionTimeMs}ms",
            Methods = threadTraceResult.Methods
                .Select(XmlMethodTraceResult.FromMethodTraceResult)
                .ToList()
        };
    }
}

public class XmlMethodTraceResult
{
    [XmlAttribute("name")]
    public string Name { get; set; } = string.Empty;

    [XmlAttribute("class")]
    public string ClassName { get; set; } = string.Empty;

    [XmlAttribute("time")]
    public string Time { get; set; } = string.Empty;

    [XmlElement("method")]
    public List<XmlMethodTraceResult> Methods { get; set; } = new();

    public static XmlMethodTraceResult FromMethodTraceResult(MethodTraceResult methodTraceResult)
    {
        return new XmlMethodTraceResult
        {
            Name = methodTraceResult.MethodName,
            ClassName = methodTraceResult.ClassName,
            Time = $"{methodTraceResult.ExecutionTimeMs}ms",
            Methods = methodTraceResult.InnerMethods
                .Select(FromMethodTraceResult)
                .ToList()
        };
    }
}