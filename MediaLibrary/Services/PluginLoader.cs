using System.Reflection;
using MediaLibrary.Models;

namespace MediaLibrary.Services;

public class PluginLoader
{
    public List<dynamic> MediaPlugins { get; } = new();
    public List<dynamic> ProcessingPlugins { get; } = new();

    public int LoadFromFolder(string folderPath)
    {
        string fullPath = Path.GetFullPath(folderPath);

        if (!Directory.Exists(fullPath))
        {
            Directory.CreateDirectory(fullPath);
            return 0;
        }

        int totalCount = 0;

        foreach (string dllFile in Directory.GetFiles(fullPath, "*.dll"))
        {
            try
            {
                Assembly assembly = Assembly.LoadFrom(dllFile);

                foreach (Type type in assembly.GetTypes())
                {
                    // Media type plugins (IMediaPlugin)
                    if (type.GetInterfaces().Any(i => i.Name == "IMediaPlugin")
                        && type.IsClass && !type.IsAbstract)
                    {
                        dynamic? plugin = CreateInstance(type);
                        if (plugin != null)
                        {
                            MediaPlugins.Add(plugin);
                            totalCount++;

                            Type? itemType = assembly.GetTypes()
                                .FirstOrDefault(t => t.IsClass && !t.IsAbstract
                                    && t.BaseType?.Name == "MediaItem");
                            if (itemType != null)
                                MediaItem.RegisterType(plugin.TypeName, itemType);
                        }
                    }

                    // Processing plugins (IProcessingPlugin)
                    if (type.GetInterfaces().Any(i => i.Name == "IProcessingPlugin")
                        && type.IsClass && !type.IsAbstract)
                    {
                        dynamic? plugin = CreateInstance(type);
                        if (plugin != null)
                        {
                            ProcessingPlugins.Add(plugin);
                            totalCount++;
                        }
                    }
                }
            }
            catch { }
        }

        return totalCount;
    }

    private dynamic? CreateInstance(Type type)
    {
        try { return Activator.CreateInstance(type); }
        catch { return null; }
    }
}