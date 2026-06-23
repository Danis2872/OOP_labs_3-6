using MediaLibrary.Models;

namespace MediaLibrary.PluginContracts;

public interface IMediaPlugin
{
    string TypeName { get; }
    string DisplayName { get; }

    MediaItem CreateItem();
}