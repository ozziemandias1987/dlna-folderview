# DLNA FolderView 0.4.0 beta.1 — test na osobnej instancji

## Przed instalacją

1. Sprawdź wersję serwera w Kokpicie. Cel to Jellyfin Server 12.4.0 na Linuksie. Przy innej wersji najpierw sprawdź zgodność API i zbuduj osobną wersję. Testuj w odizolowanej sieci lub na zaufanym LAN, z własną nazwą i identyfikatorem serwera.
2. Przygotuj aktywne konto bez uprawnień administratora, z dostępem tylko do bibliotek testowych. Urządzenia DLNA mogą przeglądać udostępnione zasoby bez logowania. Nie wystawiaj serwera DLNA do Internetu.
3. Po zatrzymaniu usługi zrób snapshot lub kopię danych i konfiguracji LAB. W pakiecie Ubuntu katalog wtyczek to zwykle /var/lib/jellyfin/plugins. W Dockerze sprawdź ścieżkę w logach i trwałość wolumenu. Zachowaj plugins/configurations/Jellyfin.Plugin.Dlna.xml i plugins/configurations/dlna/ z profilami. Odnotuj brak plików, jeśli to świeża instalacja.

## Instalacja ręczna

1. Przy zatrzymanej usłudze przenieś wszystkie katalogi zawierające Jellyfin.Plugin.Dlna.dll poza drzewo plugins. Dotyczy też prywatnej wersji 0.1.0. Pozostaw configurations na miejscu. Samo przemianowanie starego katalogu w plugins nie wystarczy.
2. Rozpakuj paczkę wtyczki `DLNA-FolderView-0.4.0-beta.1.zip` do nowego podkatalogu plugins/DLNA FolderView_0.4.0.1/. Cztery DLL i meta.json muszą leżeć bezpośrednio w nim. Ustaw właściciela tak jak dla pozostałych wtyczek. W tym katalogu wykonaj `sha256sum -c SHA256SUMS`. Przerwij w razie błędu.
3. Uruchom serwer. Sprawdź /health, log ładowania DLNA FolderView, pojedynczy publisher i profil urządzenia. Odśwież panel bez pamięci podręcznej. W ustawieniach DLNA wybierz Default User, zapisz i ponownie otwórz ustawienia. W razie potrzeby zrestartuj usługę i odśwież źródła TV.
4. UserId w profilu urządzenia ma pierwszeństwo. Bez prawidłowego efektywnego konta lub przy koncie wyłączonym albo administracyjnym oczekujemy pustego widoku. Stary identyfikator z innego serwera może przesłonić wybór. Nie kopiuj cudzej bazy ani profilu z cudzym ID.

## Muzyka i zdjęcia

- Przygotuj osobne biblioteki typu „Muzyka” i „Filmy i zdjęcia”. Użyj testowych plików MP3, FLAC, JPEG, PNG oraz MP4 w tym samym albumie co zdjęcia.
- Sprawdź wszystkie cztery kombinacje przełączników muzyki i zdjęć. W każdym wariancie film w dostępnym albumie powinien być widoczny. Po restarcie sprawdź zapis ustawień.
- Poniższy automatyczny test wideo zakłada osobną konfigurację czterech bibliotek.

## Odbiór

- W istniejącym LAB sprawdź cztery biblioteki, katalogi przed filmami, numerację, zwykłe Video, sezony, miniatury i odtwarzanie z dźwiękiem. Włącz ukrywanie rozszerzeń, sprawdź nazwy z wieloma kropkami, następnie przywróć ustawienie. Przy plikach o wspólnej nazwie lepiej zachować rozszerzenia.
- Cofnij dostęp konta do jednej biblioteki i sprawdź także wcześniej zapamiętany ObjectID. Sprawdź brak konta, konto wyłączone i administratora przy pustym UserId profilu. Po każdej zmianie otwórz źródło ponownie. W razie ujawnienia niedozwolonych pozycji zatrzymaj test i wycofaj wtyczkę.
- Dla automatycznego testu na czystej instancji dodaj cztery osobne biblioteki o nazwach identycznych z folderami fixture/. Movies jako filmy, Series jako seriale, Concerts i Other jako „Filmy i zdjęcia”. Zaczekaj na skan 12 plików. Konto powinno widzieć tylko te biblioteki. Pozostaw rozszerzenia widoczne. Z katalogu source uruchom poniższe polecenie po ustawieniu DESCRIPTION_URL na pełny adres HTTP description.xml z logu publishera LAB. Wymagany Python 3 bez opcji -O.

```bash
python3 tests/integration/soap_probe.py "$DESCRIPTION_URL" --confirm-isolated --expected tests/integration/expected-fixture.json
```

- Skrypt sprawdza odpowiedzi Browse i metadane. Klipy są nieme. Dźwięk i przewijanie sprawdź na własnym materiale. W Kokpicie ustal Direct Play, remuks lub transkodowanie. Przy wymuszonym transkodowaniu na zgodnym sprzęcie sprawdź aktualny log FFmpeg pod kątem h264_qsv lub hevc_qsv. Sam dźwięk w TV nie potwierdza QSV.
- Do zgłoszenia dołącz wersję serwera, system, typ biblioteki, model TV, oczekiwane i faktyczne drzewo oraz tryb odtwarzania. Usuń tokeny, prywatne nazwy i adresy.

## Wycofanie

Zatrzymaj usługę, przenieś katalog bety poza plugins, odtwórz poprzednie katalogi DLNA, XML i profile z kopii wraz z uprawnieniami. Jeżeli przed testem nie było konfiguracji DLNA, odłóż nowo utworzone pliki DLNA poza plugins. Zachowaj konfiguracje innych wtyczek. Uruchom usługę, sprawdź /health, wersję, wykrycie TV i odtwarzanie. Alternatywą jest snapshot LAB, który cofnie również inne zmiany od czasu jego wykonania.
