# Device reports / Testy urządzeń

[English](../README.md) · [Polski](../README.pl.md) · [Report template / Formularz](../.github/ISSUE_TEMPLATE/device.md)

Each result applies to the listed configuration. A TV recognising the server only confirms discovery. Check browsing and playback separately.

Wynik dotyczy podanej konfiguracji. Wykrycie serwera przez TV to dopiero pierwszy test. Osobno sprawdzamy przeglądanie i odtwarzanie.

## Samsung UE65RU7102KXXH · Jellyfin Server 12.4.0 · Linux

The TV used its built-in DLNA browser and a custom Samsung UE65RU7102K profile. The profile is outside the distribution. Results with the default Samsung profile remain unverified.

Użyto wbudowanej przeglądarki DLNA i własnego profilu Samsung UE65RU7102K. Paczka nie zawiera tego profilu. Wyników nie potwierdzono na profilu domyślnym.

| FolderView | Observations | Obserwacje |
| --- | --- | --- |
| 0.1.0 | Folder layout, thumbnails and playback confirmed, including Thor Ragnarok with sound. | Potwierdzono układ folderów, miniatury i odtwarzanie, w tym Thor Ragnarok z dźwiękiem. |
| 0.2.0 beta | Folder navigation, movie and episode playback confirmed. The TV still displayed extensions after restart. | Działa nawigacja po folderach, filmy i odcinki. TV pokazywał rozszerzenia nawet po restarcie. |
| 0.3.0 beta.1 | TV test pending. | Test na TV przed nami. |

With extension hiding enabled on 0.2.0, a separate Browse request returned titles without extensions. The reason for the difference on the TV remains unknown. Playback mode was not recorded for these sessions.

W wersji 0.2.0 po włączeniu ukrywania rozszerzeń osobne zapytanie Browse zwróciło tytuły bez rozszerzeń. Przyczyna różnicy na TV pozostaje nieznana. Nie ustalono trybu odtwarzania podczas tych sesji.

## Repeatable check / Test porównawczy

1. Open a library containing a subfolder and a loose video. Check folders first. / Otwórz bibliotekę z podfolderem i luźnym nagraniem. Sprawdź kolejność.
2. Open the subfolder. Check numbered filenames and thumbnails. / Wejdź do folderu. Sprawdź numerację i miniatury.
3. Play a movie, an episode and a home video. Check sound and seeking. / Odtwórz film, odcinek i własne nagranie. Sprawdź dźwięk i przewijanie.
4. Toggle extension hiding and reopen the source. / Zmień ustawienie rozszerzeń i ponownie otwórz źródło.
5. Record playback mode only when confirmed by Jellyfin. / Podaj tryb odtwarzania tylko po potwierdzeniu w Jellyfin.
