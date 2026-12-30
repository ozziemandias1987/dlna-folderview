using System;
using System.Linq;
using Jellyfin.Plugin.Dlna.ContentDirectory;

int passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("FAIL: " + name);
    Console.WriteLine("PASS: " + name);
    passed++;
}

Check(FolderViewRules.Name("/videos/Filmy/SeriesA/001.Demo.2011.mkv") == "001.Demo.2011.mkv", "literal filename + extension");
Check(FolderViewRules.Name("/videos/Seriale/Season 01/") == "Season 01", "folder basename");
Check(FolderViewRules.IsImmediateChild("/videos/Filmy", "/videos/Filmy/SeriesA"), "direct folder");
Check(FolderViewRules.IsImmediateChild("/videos/Filmy/", "/videos/Filmy/Z.mkv"), "direct file with trailing slash parent");
Check(!FolderViewRules.IsImmediateChild("/videos/Filmy", "/videos/Filmy/SeriesA/Z.mkv"), "do not flatten nested file");
Check(!FolderViewRules.IsImmediateChild("/videos/Filmy", "/videos/Filmy2/Z.mkv"), "prefix collision");
Check(!FolderViewRules.IsImmediateChild("/videos/Filmy", "/videos/Filmy/../Sekret/Z.mkv"), "traversal rejected");
Check(!FolderViewRules.IsImmediateChild("/videos/Filmy", "https://example.test/a.mkv"), "remote URL rejected");
Check(FolderViewRules.IsBelow("/videos/Filmy", "/videos/Filmy/SeriesA/1.mkv"), "descendant");
Check(!FolderViewRules.IsBelow("/videos/Filmy", "/videos/Filmy2/Z.mkv"), "descendant boundary");
Check(!FolderViewRules.IsBelow("/videos/Filmy", "/videos/Filmy"), "not its own descendant");
Check(!FolderViewRules.IsBelow("/videos/Filmy", "/videos/Filmy/../Sekret/Z.mkv"), "descendant traversal");
Check(!FolderViewRules.IsMediaName("@eaDir") && !FolderViewRules.IsMediaName("#recycle") && !FolderViewRules.IsMediaName(".hidden"), "exclude NAS/system names");
var input = new[] {
    (false, "023a.Avengers.mkv", Guid.NewGuid()),
    (true, "SeriesA", Guid.NewGuid()),
    (false, "023.Avengers.mkv", Guid.NewGuid()),
    (true, "American Pie", Guid.NewGuid()),
    (false, "a.mkv", Guid.NewGuid()),
    (false, "A.mkv", Guid.NewGuid())
};
var sorted = FolderViewRules.Sort(input, x => x.Item1, x => x.Item2, x => x.Item3).Select(x => x.Item2).ToArray();
Check(sorted.SequenceEqual(new[]{"American Pie","SeriesA","023.Avengers.mkv","023a.Avengers.mkv","A.mkv","a.mkv"}), "folders then ordinal-ignore-case filename, deterministic tie break");
Check(sorted.Skip(2).Take(2).SequenceEqual(new[]{"023.Avengers.mkv","023a.Avengers.mkv"}), "page after sort");
Check(FolderViewRules.Title("/test/001.A.B.mkv", false, true) == "001.A.B", "only last suffix hidden");
Check(FolderViewRules.Title("/test/001.A.B.mkv", false, false) == "001.A.B.mkv", "extensions on by default");
Check(FolderViewRules.Title("/test/Season.01", true, true) == "Season.01", "preserve dotted folder");
Check(FolderViewRules.Title("/test/Łódź & A.mp4", false, true) == "Łódź & A", "unicode and ampersand");
Console.WriteLine($"{passed} checks passed");
