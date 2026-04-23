using System.Reflection;
using Tracer.Serialization.Abstractions;

namespace Tracer.Serialization;

public class PluginLoader
{
    public IReadOnlyList<ITraceResultSerializer> LoadSerializers(string pluginsDirectoryPath)
    {
        if (!Directory.Exists(pluginsDirectoryPath))
        {
            return Array.Empty<ITraceResultSerializer>();
        }

        var serializers = new List<ITraceResultSerializer>();

        string[] dllFiles = Directory.GetFiles(pluginsDirectoryPath, "*.dll", SearchOption.TopDirectoryOnly);

        foreach (string dllFile in dllFiles)
        {
            try
            {
                Assembly assembly = Assembly.LoadFrom(dllFile);

                IEnumerable<Type> serializerTypes = assembly.GetTypes()
                    .Where(type =>
                        typeof(ITraceResultSerializer).IsAssignableFrom(type) &&
                        !type.IsInterface &&
                        !type.IsAbstract);

                foreach (Type serializerType in serializerTypes)
                {
                    if (Activator.CreateInstance(serializerType) is ITraceResultSerializer serializer)
                    {
                        serializers.Add(serializer);
                    }
                }
            }
            catch
            {
            }
        }

        return serializers;
    }
}