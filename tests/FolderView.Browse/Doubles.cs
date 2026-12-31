// Narrow test doubles for the linked production sources. No Jellyfin server or network.
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Database.Implementations.Enums;
using MediaBrowser.Controller.Entities;

namespace Jellyfin.Data { }
namespace Jellyfin.Data.Enums { }
namespace Jellyfin.Database.Implementations.Enums
{
    enum PreferenceKind { BlockedMediaFolders, EnabledFolders }
    enum PermissionKind { EnableAllFolders }
}
namespace Jellyfin.Database.Implementations.Entities
{
    class User
    {
        public Guid[] Allowed = [], Blocked = [];
        public bool All;
        public T[] GetPreferenceValues<T>(PreferenceKind kind) =>
            (kind == PreferenceKind.EnabledFolders ? Allowed : Blocked).Cast<T>().ToArray();
        public bool HasPermission(PermissionKind kind) => All;
    }
}
namespace MediaBrowser.Model.Plugins { public class BasePluginConfiguration { } }
namespace Jellyfin.Plugin.Dlna
{
    class DlnaPlugin
    {
        public static DlnaPlugin Instance { get; } = new();
        public Configuration.DlnaPluginConfiguration Configuration { get; } = new();
    }
}
namespace Jellyfin.Plugin.Dlna.Didl
{
    static class DidlBuilder { public static bool IsIdRoot(string id) => id == "0"; }
}
namespace MediaBrowser.Common.Extensions
{
    class ResourceNotFoundException(string message) : Exception(message) { }
}
namespace MediaBrowser.Controller.Entities
{
    interface IItemByName { }
    interface IHasDualAccess { bool IsAccessedByName { get; } }
    interface ISupportsPlaceHolders { bool IsPlaceHolder { get; } }
    class BaseItem
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name = "", Path = "";
        public bool IsDisplayedAsFolder => this is Folder;
        public bool IsFileProtocol = true, IsVirtualItem;
    }
    class Folder : BaseItem
    {
        public BaseItem[] Items = [];
        public BaseItem[] GetChildren(User user, bool recursive) =>
            recursive ? throw new NotSupportedException() : Items;
    }
    class CollectionFolder : Folder { public string[] PhysicalLocations = []; }
    class UserRootFolder : Folder { }
    class UserView : Folder { }
    class PhotoAlbum : Folder { }
    class Photo : BaseItem { }
    class Video : BaseItem { }
}
namespace MediaBrowser.Controller.Entities.Audio
{
    class MusicArtist : Folder, IItemByName, IHasDualAccess { public bool IsAccessedByName { get; set; } }
    class MusicAlbum : Folder { }
    class Audio : BaseItem { }
}
namespace MediaBrowser.Controller.Entities.Movies { class BoxSet : Folder { } }
namespace MediaBrowser.Controller.Playlists { class Playlist : Folder { } }
namespace MediaBrowser.Controller.Library
{
    class ILibraryManager(UserRootFolder root, params BaseItem[] items)
    {
        public UserRootFolder GetUserRootFolder() => root;
        public BaseItem? GetItemById(Guid id) => items.FirstOrDefault(i => i.Id == id);
    }
}
