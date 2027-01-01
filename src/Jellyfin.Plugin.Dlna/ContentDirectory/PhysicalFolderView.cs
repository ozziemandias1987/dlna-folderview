using System;
using System.Collections.Generic;
using System.Linq;
using Jellyfin.Data;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Database.Implementations.Enums;
using MediaBrowser.Common.Extensions;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Playlists;
using ArtistFolder = MediaBrowser.Controller.Entities.Audio.MusicArtist;
using AudioTrack = MediaBrowser.Controller.Entities.Audio.Audio;

namespace Jellyfin.Plugin.Dlna.ContentDirectory;

/// <summary>
/// Lists only the user-visible, indexed physical media hierarchy. No filesystem enumeration.
/// </summary>
internal sealed class PhysicalFolderView(ILibraryManager libraryManager, User? user)
{
    internal BaseItem Root => libraryManager.GetUserRootFolder();

    internal static string DisplayName(BaseItem item)
        => item is CollectionFolder or UserRootFolder || string.IsNullOrEmpty(item.Path)
            ? item.Name
            : FolderViewRules.Title(item.Path, item is Folder, item is Video && DlnaPlugin.Instance.Configuration.HideFileExtensions);

    internal BaseItem[] Children(BaseItem parent)
    {
        if (user is null || parent is not Folder folder)
        {
            return [];
        }

        IEnumerable<BaseItem> children;
        if (parent is UserRootFolder)
        {
            var blocked = user.GetPreferenceValues<Guid>(PreferenceKind.BlockedMediaFolders);
            var allowed = user.GetPreferenceValues<Guid>(PreferenceKind.EnabledFolders);
            children = folder.GetChildren(user, false).OfType<CollectionFolder>()
                .Where(i => i.PhysicalLocations.Length > 0
                    && (blocked.Length > 0 ? !blocked.Contains(i.Id) : user.HasPermission(PermissionKind.EnableAllFolders) || allowed.Contains(i.Id)));
        }
        else
        {
            var paths = parent is CollectionFolder collection ? collection.PhysicalLocations : [parent.Path];
            children = folder.GetChildren(user, false)
                .Where(i => IsPhysical(i) && paths.Any(path => FolderViewRules.IsImmediateChild(path, i.Path)));
        }

        return FolderViewRules.Sort(children.DistinctBy(i => i.Id), i => i.IsDisplayedAsFolder, i => i is CollectionFolder ? i.Name : FolderViewRules.Name(i.Path), i => i.Id).ToArray();
    }

    internal (BaseItem Item, BaseItem? Parent) Resolve(string id)
    {
        if (Didl.DidlBuilder.IsIdRoot(id) || (Guid.TryParse(id, out var rootId) && rootId == Root.Id))
        {
            return (Root, null);
        }

        if (user is null || !Guid.TryParse(id, out var itemId) || libraryManager.GetItemById(itemId) is not BaseItem target)
        {
            throw new ResourceNotFoundException("FolderView: unknown or inaccessible object.");
        }

        // Reconstruct access through visible indexed parents, rather than trusting a client-supplied GUID.
        foreach (var library in Children(Root).OfType<CollectionFolder>())
        {
            if (library.Id == itemId)
            {
                return (library, Root);
            }

            if (!IsPhysical(target) || !library.PhysicalLocations.Any(path => FolderViewRules.IsBelow(path, target.Path)))
            {
                continue;
            }

            BaseItem current = library;
            HashSet<Guid> visited = [current.Id];
            while (true)
            {
                var children = Children(current);
                var match = children.FirstOrDefault(i => i.Id == itemId);
                if (match is not null)
                {
                    return (match, current);
                }

                var next = children.FirstOrDefault(i => i is Folder && FolderViewRules.IsBelow(i.Path, target.Path));
                if (next is null || !visited.Add(next.Id))
                {
                    break;
                }

                current = next;
            }
        }

        throw new ResourceNotFoundException("FolderView: unknown or inaccessible object.");
    }

    private static bool IsPhysical(BaseItem item)
        => item.IsFileProtocol
           && !item.IsVirtualItem
           && item is not (CollectionFolder or UserView or BoxSet or Playlist)
           && (item is not IItemByName
               || (item is ArtistFolder and IHasDualAccess { IsAccessedByName: false } && DlnaPlugin.Instance.Configuration.ShowAudio))
           && item is not ISupportsPlaceHolders { IsPlaceHolder: true }
           && (item is Folder or Video
               || (item is AudioTrack && DlnaPlugin.Instance.Configuration.ShowAudio)
               || (item is Photo && DlnaPlugin.Instance.Configuration.ShowPhotos))
           && !string.IsNullOrEmpty(item.Path)
           && FolderViewRules.IsMediaName(FolderViewRules.Name(item.Path));
}
