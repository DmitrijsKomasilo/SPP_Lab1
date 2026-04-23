using Tracer.Core;
using Tracer.Core.Models;
using Tracer.Serialization;
using Tracer.Serialization.Abstractions;

namespace Tracer.Example;

internal class Program
{
    private static void Main(string[] args)
    {
        var tracer = new Tracer.Core.Tracer();

        var orderService = new OrderService(tracer);
        var reportService = new ReportService(tracer);
        var analyticsService = new AnalyticsService(tracer);

        Thread secondThread = new Thread(() =>
        {
            orderService.ProcessOrder();
            analyticsService.CalculateStatistics();
        });

        secondThread.Start();

        orderService.ProcessOrder();
        reportService.BuildReport();

        secondThread.Join();

        TraceResult result = tracer.GetTraceResult();

        PrintTraceResult(result);
        SaveTraceResult(result);

        Console.ReadKey();
    }

    private static void SaveTraceResult(TraceResult result)
    {
        string pluginsPath = Path.Combine(AppContext.BaseDirectory, "Plugins");
        string outputPath = Path.Combine(AppContext.BaseDirectory, "Results");

        Directory.CreateDirectory(pluginsPath);
        Directory.CreateDirectory(outputPath);

        var pluginLoader = new PluginLoader();
        IReadOnlyList<ITraceResultSerializer> serializers = pluginLoader.LoadSerializers(pluginsPath);

        if (serializers.Count == 0)
        {
            Console.WriteLine("No serializer plugins were found in the Plugins folder.");
            return;
        }

        foreach (var serializer in serializers)
        {
            string filePath = Path.Combine(outputPath, $"result.{serializer.Format}");

            using FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            serializer.Serialize(result, fileStream);

            Console.WriteLine($"Saved: {filePath}");
        }
    }

    private static void PrintTraceResult(TraceResult traceResult)
    {
        foreach (var thread in traceResult.Threads)
        {
            Console.WriteLine($"Thread ID: {thread.ThreadId}, Total time: {thread.ExecutionTimeMs} ms");

            foreach (var method in thread.Methods)
            {
                PrintMethod(method, 1);
            }

            Console.WriteLine();
        }
    }

    private static void PrintMethod(MethodTraceResult method, int indentLevel)
    {
        string indent = new string(' ', indentLevel * 4);

        Console.WriteLine(
            $"{indent}Method: {method.MethodName}, Class: {method.ClassName}, Time: {method.ExecutionTimeMs} ms");

        foreach (var innerMethod in method.InnerMethods)
        {
            PrintMethod(innerMethod, indentLevel + 1);
        }
    }
}