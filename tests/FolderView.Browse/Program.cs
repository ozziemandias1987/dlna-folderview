using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.Dlna;
using Jellyfin.Plugin.Dlna.ContentDirectory;
using MediaBrowser.Common.Extensions;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Audio;
using MediaBrowser.Controller.Library;

int passed = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new InvalidOperationException(description);
    Console.WriteLine("PASS: " + description);
    passed++;
}
const string m = "/srv/fv-test/Muzyka", p = "/srv/fv-test/Zdjecia";
const string band = m + "/Test Band", album = band + "/Album 01", gallery = p + "/Album 01";
var mp3 = new Audio { Name = "Ton 1", Path = album + "/01.Test.mp3" };
var flac = new Audio { Name = "Ton 2", Path = album + "/02.Test.flac" };
var record = new MusicAlbum { Path = album, Items = [flac, mp3, mp3] };
var artist = new MusicArtist { Path = band, Items = [record] };
var music = new CollectionFolder { Name = "FV-Muzyka", PhysicalLocations = [m], Items = [artist] };
var jpg = new Photo { Path = gallery + "/01.Plansza.jpg" };
var png = new Photo { Path = gallery + "/02.Pasy.png" };
var clip = new Video { Path = gallery + "/03.Ruch.mp4" };
var photos = new PhotoAlbum { Path = gallery, Items = [clip, png, jpg] };
var pictures = new CollectionFolder { Name = "FV-Zdjecia", PhysicalLocations = [p], Items = [photos] };
var root = new UserRootFolder { Items = [pictures, music] };
var library = new ILibraryManager(root, music, pictures, artist, record, mp3, flac, photos, jpg, png, clip);
var user = new User { Allowed = [music.Id, pictures.Id] };
var view = new PhysicalFolderView(library, user);
var cfg = DlnaPlugin.Instance.Configuration;
bool Denied(BaseItem item)
{
    try { view.Resolve(item.Id.ToString()); return false; }
    catch (ResourceNotFoundException) { return true; }
}
Check(!cfg.ShowAudio && !cfg.ShowPhotos, "old configuration defaults to video only");
Check(new PhysicalFolderView(library, null).Children(root).Length == 0, "missing user");
Check(view.Children(root).SequenceEqual([music, pictures]), "visible library order");
cfg.HideFileExtensions = true;
foreach (bool audio in new[] { false, true })
foreach (bool photo in new[] { false, true })
{
    cfg.ShowAudio = audio;
    cfg.ShowPhotos = photo;
    string mode = $"audio={audio}, photos={photo}";
    Check(view.Children(music).SequenceEqual(audio ? [artist] : Array.Empty<BaseItem>()), mode + " artist");
    Check(view.Children(record).SequenceEqual(audio ? [mp3, flac] : Array.Empty<BaseItem>()), mode + " tracks");
    Check(view.Children(photos).SequenceEqual(photo ? new BaseItem[] { jpg, png, clip } : [clip]), mode + " mixed album");
    Check(Denied(mp3) == !audio && Denied(jpg) == !photo, mode + " direct IDs");
    Check(view.Resolve(clip.Id.ToString()).Parent == photos, mode + " video stays visible");
}
Check(view.Resolve(flac.Id.ToString()).Parent == record, "track parent");
Check(view.Resolve(png.Id.ToString()).Parent == photos, "photo parent");
Check(PhysicalFolderView.DisplayName(mp3) == "01.Test.mp3" && PhysicalFolderView.DisplayName(flac) == "02.Test.flac", "filenames override track tags");
Check(PhysicalFolderView.DisplayName(jpg) == "01.Plansza.jpg" && PhysicalFolderView.DisplayName(clip) == "03.Ruch", "video-only extension switch");
artist.IsAccessedByName = true;
Check(Denied(mp3), "name-only artist rejected");
artist.IsAccessedByName = false;
jpg.IsVirtualItem = true;
png.IsFileProtocol = false;
Check(Denied(jpg) && Denied(png), "virtual and non-file items rejected");
user.All = true;
user.Blocked = [pictures.Id];
Check(Denied(clip) && Denied(photos) && Denied(pictures), "blocked library including embedded video");
user.All = false;
user.Blocked = [];
user.Allowed = [pictures.Id];
Check(Denied(music) && Denied(mp3) && !Denied(clip), "restricted library selection");
Console.WriteLine($"{passed} browse checks passed");
