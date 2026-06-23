using MediaLibrary.PluginContracts;

namespace Plugin.Logger;

public class LoggerPlugin : IProcessingPlugin
{
    public string Name => "Logger";
    public string Description => "Logs save/load operations to file";

    public string ProcessBeforeSave(string content)
    {
        File.AppendAllText("mediaLibrary.log", 
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SAVE ({content.Length} chars)\n");
        return content;
    }

    public string ProcessAfterLoad(string content)
    {
        File.AppendAllText("mediaLibrary.log", 
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] LOAD ({content.Length} chars)\n");
        return content;
    }
}