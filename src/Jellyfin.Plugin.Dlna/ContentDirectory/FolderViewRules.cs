using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Jellyfin.Plugin.Dlna.ContentDirectory;

/// <summary>
/// Path and ordering rules for the indexed physical folder view.
/// </summary>
internal static class FolderViewRules
{
    internal static string Name(string path) => Path.GetFileName(Path.TrimEndingDirectorySeparator(path));

    internal static string Title(string path, bool isFolder, bool hideExtensions)
    {
        var name = Name(path);
        return hideExtensions && !isFolder ? Path.GetFileNameWithoutExtension(name) : name;
    }

    internal static bool IsImmediateChild(string parent, string child)
        => Path.IsPathFullyQualified(parent)
           && Path.IsPathFullyQualified(child)
           && string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(parent)), Path.GetDirectoryName(Path.GetFullPath(Path.TrimEndingDirectorySeparator(child))), StringComparison.Ordinal);

    internal static bool IsBelow(string parent, string child)
    {
        if (!Path.IsPathFullyQualified(parent) || !Path.IsPathFullyQualified(child))
        {
            return false;
        }

        var relative = Path.GetRelativePath(parent, child);
        return relative != "." && relative != ".." && !Path.IsPathRooted(relative)
            && !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
    }

    internal static bool IsMediaName(string name)
        => !string.IsNullOrEmpty(name)
           && !name.StartsWith('.')
           && !string.Equals(name, "@eaDir", StringComparison.OrdinalIgnoreCase)
           && !string.Equals(name, "#recycle", StringComparison.OrdinalIgnoreCase);

    internal static IOrderedEnumerable<T> Sort<T>(IEnumerable<T> items, Func<T, bool> isFolder, Func<T, string> name, Func<T, Guid> id)
        => items.OrderByDescending(isFolder).ThenBy(name, StringComparer.OrdinalIgnoreCase).ThenBy(name, StringComparer.Ordinal).ThenBy(id);
}
