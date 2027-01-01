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
| 0.3.0 beta.1 | Upgrade baseline. No separate playback report. | Wersja wyjściowa aktualizacji. Brak osobnego raportu odtwarzania. |
| 0.4.0 beta.1 | The tester confirmed video playback, MP3 and FLAC playback, JPEG and PNG display, and browsing a mixed album. | Tester potwierdził odtwarzanie filmów, MP3 i FLAC, wyświetlanie JPEG i PNG oraz przeglądanie albumu ze zdjęciami i filmem. |

With extension hiding enabled on 0.2.0, a separate Browse request returned titles without extensions. The reason for the difference on the TV remains unknown. Playback mode was not recorded for these sessions.

W wersji 0.2.0 po włączeniu ukrywania rozszerzeń osobne zapytanie Browse zwróciło tytuły bez rozszerzeń. Przyczyna różnicy na TV pozostaje nieznana. Nie ustalono trybu odtwarzania podczas tych sesji.

## 0.4.0 beta.1 · 2026-12-31 · [PR #1](https://github.com/ozziemandias1987/dlna-folderview/pull/1)

The TV test used the custom profile above. Jellyfin logged one successful Intel QSV video transcode with AC3 audio. The playback mode of the individual music tracks on the TV was not recorded.

Test na telewizorze przeprowadzono z własnym profilem opisanym powyżej. Jellyfin zarejestrował jedno poprawne transkodowanie wideo przez Intel QSV z dźwiękiem AC3. Nie ustalono trybu odtwarzania poszczególnych utworów na TV.

### Server checks / Testy serwera

Separate SOAP and HTTP requests used five synthetic files. The following counts describe the contents of the two test libraries, excluding folders.

W osobnych testach SOAP i HTTP użyto pięciu plików syntetycznych. Poniższe liczby dotyczą plików w dwóch bibliotekach testowych, bez folderów.

| Audio | Photos / Zdjęcia | Tracks / Utwory | Images / Obrazy | Video / Wideo |
| --- | --- | ---: | ---: | ---: |
| Off | Off | 0 | 0 | 1 |
| On | Off | 2 | 0 | 1 |
| Off | On | 0 | 2 | 1 |
| On | On | 2 | 2 | 1 |

- **SOAP** — BrowseDirectChildren and BrowseMetadata passed in all four modes. The settings survived a Jellyfin restart. Removing and restoring photo library access changed the root listing from six libraries to five and back to six.
- **HTTP** — All 16 resources were retrieved. MP3, FLAC and MP4 matched the source files byte for byte. All 12 photo variants matched the advertised formats and dimensions. Their bytes differed from the originals despite `CI=0`. FLAC was advertised as `audio/x-flac` and served as `audio/flac`.
- **Limits** — After revocation, all seven SOAP requests using previously visible IDs were denied (metadata for the library, album and three items, plus both container listings). Music remained accessible. Restoring access restored the same IDs. Previously issued HTTP URLs were not tested. Disabling photos leaves videos in the same album visible. Use account permissions to restrict the entire library.

- **SOAP** — BrowseDirectChildren i BrowseMetadata przeszły we wszystkich czterech wariantach. Ustawienia przetrwały restart Jellyfina. Po odebraniu dostępu do biblioteki zdjęć liczba widocznych bibliotek spadła z sześciu do pięciu. Po przywróceniu dostępu znów było ich sześć.
- **HTTP** — Pobrano wszystkie 16 zasobów. Pliki MP3, FLAC i MP4 były identyczne ze źródłowymi. Wszystkie 12 wariantów zdjęć miało deklarowane formaty i wymiary. Dane binarne różniły się od oryginałów mimo `CI=0`. Dla FLAC serwer zadeklarował `audio/x-flac`, a zwrócił `audio/flac`.
- **Ograniczenia** — Po odebraniu dostępu serwer odrzucił wszystkie siedem zapytań SOAP z wcześniej znanymi identyfikatorami. Sprawdzono metadane biblioteki, albumu i trzech plików oraz obie listy zawartości. Muzyka pozostała dostępna. Po przywróceniu dostępu identyfikatory się nie zmieniły. Nie badano wcześniej wydanych adresów HTTP. Po wyłączeniu zdjęć filmy w tym samym albumie pozostają widoczne. Dostęp do całej biblioteki ogranicz w ustawieniach konta.

## Repeatable check / Test porównawczy

1. Open a library containing a subfolder and a loose video. Check folders first. / Otwórz bibliotekę z podfolderem i luźnym nagraniem. Sprawdź kolejność.
2. Open the subfolder. Check numbered filenames and thumbnails. / Wejdź do folderu. Sprawdź numerację i miniatury.
3. Play a movie, an episode and a home video. Check sound and seeking. / Odtwórz film, odcinek i własne nagranie. Sprawdź dźwięk i przewijanie.
4. Toggle extension hiding and reopen the source. / Zmień ustawienie rozszerzeń i ponownie otwórz źródło.
5. Record playback mode only when confirmed by Jellyfin. / Podaj tryb odtwarzania tylko po potwierdzeniu w Jellyfin.

## Public catalog installation / Instalacja z publicznego katalogu (2027-01-01)

### FolderView 0.4.0 beta.1 - Jellyfin 12.4.0

Tested on a fresh Ubuntu 24.04 LTS unprivileged LXC installation,
without GPU passthrough, NAS access or a custom DLNA device profile.

- Public catalog discovery, artwork, metadata and installation: PASS.
- All four installed DLL checksums: PASS.
- No configured DLNA user: empty library listing, as intended.
- SOAP Browse and BrowseMetadata in modes A and D: PASS.
- Samsung UE65RU7102KXXH, default Samsung Smart TV profile:
  MP3, FLAC, JPEG, PNG and MP4 playback/display confirmed.
- Mixed photo/video album browsing: PASS.
- Plugin uninstall and server restart: PASS.
- Playback mode was not recorded.

Test wykonano na czystej instalacji Ubuntu 24.04 LTS w kontenerze
nieuprzywilejowanym, bez GPU, dostepu do NAS i wlasnego profilu DLNA.

- Wykrycie katalogu, grafika, metadane i instalacja: PASS.
- Sumy kontrolne wszystkich czterech DLL: PASS.
- Brak przypisanego konta DLNA: pusta lista bibliotek.
- SOAP Browse i BrowseMetadata w trybach A i D: PASS.
- Samsung UE65RU7102KXXH, domyslny profil Samsung Smart TV:
  potwierdzono odtwarzanie MP3, FLAC, MP4 i wyswietlanie JPEG oraz PNG.
- Przegladanie albumu mieszanego: PASS.
- Odinstalowanie i restart serwera: PASS.
- Tryb odtwarzania nie zostal ustalony.
