![DLNA FolderView](branding/banner.png)

[English](README.md) · [Instalacja i testy](LAB-PL.md) · [Budowanie](docs/development.md)
[Testy urządzeń](docs/devices.md) · [Historia zmian](CHANGELOG.md) · [Współpraca](CONTRIBUTING.md)


# DLNA FolderView

Otwórz źródło Jellyfin na telewizorze z DLNA. Filmy znajdziesz po nazwach plików i folderach, które masz już na NAS-ie lub dysku lokalnym. Nie potrzebujesz aplikacji Jellyfin na TV.

**0.4.0 beta.1** · Jellyfin Server 12.4.0 · Linux · Instalacja ręczna

## Co zobaczysz na telewizorze

Przykładowy widok po wejściu do biblioteki **Filmy** z jednym katalogiem źródłowym.

| Pozycja | Co się otworzy |
| --- | --- |
| 📁 Rodzinne | Twoje nagrania |
| 📁 Trylogia | Pliki w wybranej kolejności, np. `001.Przyjazd.mkv`, `002.Powrót.mkv` |
| 🎬 Morze.2025.mp4 | Film |
| 🎬 Nocny.Pociąg.2024.mkv | Film |

Najpierw widzisz katalogi, potem luźne pliki. W każdej grupie obowiązuje kolejność alfabetyczna. Od razu przechodzisz do swoich nagrań, bez dodatkowych kategorii „Gatunki” czy „Kolekcje”. Własną kolejność ustawisz prefiksami `001`, `002`, `010`. Ikony są przykładowe. Telewizor może też sam posortować listę.

- **Katalogi** — Na pierwszym poziomie widać dostępne biblioteki Jellyfin. Kilka lokalizacji w jednej bibliotece łączy się we wspólny widok. Wtyczka korzysta z indeksu Jellyfin. Pokaże filmy, odcinki i zwykłe nagrania wideo. Nie odtworzy folderów pominiętych przez skaner.
- **Nazwy** — Domyślnie zawierają rozszerzenia. Możesz ukryć ostatnie rozszerzenie w tytule DLNA. Niektóre telewizory nadal je wyświetlają.
- **Odtwarzanie** — Jellyfin nadal obsługuje miniatury, profile urządzeń, Direct Play i transkodowanie. Użycie Quick Sync zależy od konfiguracji serwera i żądania odtwarzacza. Widok w przeglądarce pozostaje bez zmian.

Eksperymentalna obsługa muzyki i zdjęć jest domyślnie wyłączona. Przed włączeniem każdej opcji ogranicz dostęp konta DLNA do wybranych bibliotek. Wtyczka pokazuje utwory i zdjęcia z indeksu. Okładka albumu nie jest samodzielnym zdjęciem. Ukrywanie rozszerzeń dotyczy tylko wideo. Wyszukiwanie DLNA pozostaje niedostępne.

## Instalacja ręczna

> **Używaj DLNA w zaufanej sieci lokalnej.** Urządzenia mogą przeglądać media bez logowania. Przygotuj aktywne konto bez praw administratora i udostępnij mu tylko wybrane biblioteki.

1. [Zbuduj paczkę](docs/development.md) lub pobierz artefakt **folderview-manual** z udanego przebiegu **Build and verify** dla tej wersji. W środku znajdziesz ZIP wtyczki.
2. Zatrzymaj Jellyfin. Zachowaj kopię całej poprzedniej wtyczki oraz pliku `plugins/configurations/Jellyfin.Plugin.Dlna.xml` i katalogu `plugins/configurations/dlna/`, jeśli istnieją.
3. Przenieś wszystkie stare katalogi wtyczek zawierające `Jellyfin.Plugin.Dlna.dll` **poza drzewo plugins**. Konfigurację zostaw na miejscu. FolderView i oryginalna wtyczka współdzielą nazwy bibliotek DLL i adresy usług. Uruchamiaj tylko jedną z nich.
4. Rozpakuj ZIP wtyczki do `plugins/DLNA FolderView_0.4.0.1/`. Bezpośrednio w tym katalogu powinny znaleźć się cztery pliki DLL i `meta.json`. Ustaw właściciela jak dla pozostałych wtyczek. Przed startem wykonaj tam `sha256sum -c SHA256SUMS`. Przerwij w razie błędu.
5. Uruchom Jellyfin. W ustawieniach **DLNA FolderView** wybierz domyślnego użytkownika i zapisz zmiany. Otwórz ponownie źródło na TV. Sprawdź foldery, obraz i dźwięk.

**Pusta lista?** Sprawdź skanowanie biblioteki i dostęp użytkownika. UserId w profilu urządzenia ma pierwszeństwo przed kontem domyślnym. Brak prawidłowego konta, konto wyłączone lub administracyjne oznaczają pusty widok.

**Powrót do poprzedniej wersji** — Zatrzymaj Jellyfin, przenieś FolderView poza katalog wtyczek, przywróć poprzednią wtyczkę i konfigurację z kopii. Uruchom serwer i sprawdź wersję w logu.

## Zgodność i zgłoszenia

W teście FolderView 0.4.0 beta.1 wbudowana przeglądarka DLNA Samsunga UE65RU7102KXXH odtwarzała wideo, MP3 i FLAC oraz wyświetlała JPEG i PNG. Użyliśmy własnego profilu spoza paczki. Profil domyślny pozostaje niesprawdzony. Zobacz [raport z testów](docs/devices.md).

W zgłoszeniu podaj model TV, wersje serwera i wtyczki, fikcyjny przykład katalogów oraz zaobserwowany wynik. Usuń dane osobowe i dane dostępowe.

Niezależna modyfikacja [Jellyfin DLNA v14](https://github.com/jellyfin/jellyfin-plugin-dlna/tree/v14). [GPLv3](LICENSE) · [Autorzy](NOTICE.md) · [Informacje o Rssdp](src/Rssdp/LICENSE)
