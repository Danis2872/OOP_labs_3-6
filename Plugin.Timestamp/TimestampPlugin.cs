using MediaLibrary.PluginContracts;

namespace Plugin.Timestamp;

public class TimestampPlugin : IProcessingPlugin
{
    public string Name => "Timestamp";
    public string Description => "Adds save timestamp comment";

    public string ProcessBeforeSave(string content)
    {
        string stamp = $"<!-- Saved: {DateTime.Now:yyyy-MM-dd HH:mm:ss} -->\n";
        if (content.StartsWith("<?xml"))
        {
            int pos = content.IndexOf("?>") + 2;
            return content.Insert(pos, "\n" + stamp);
        }
        return stamp + content;
    }

    public string ProcessAfterLoad(string content)
    {
        return content; // No changes needed
    }
}