# DLNA FolderView · ozziemandias1987

Repozytorium docelowe to ozziemandias1987/jellyfin-plugin-dlna-folderview. Własny GUID jest wspólny dla obu kanałów. Użytkownik dodaje tylko jeden kanał. W tej wersji meta.json ma autoUpdate=false. Publikacja katalogu i automatyczna instalacja aktualizacji na serwerze to osobne mechanizmy.

## Przygotowanie

1. Sklonuj dołączony Git bundle zgodnie z instrukcją START-PL.md. Pakiet zawiera historię do v14 i zmiany forka. Nie wysyłaj poleceniem push --mirror ani push --tags.
2. Przed pierwszą publikacją sprawdź licencję, treść, nazwę właściciela, wymagania Jellyfina i profil odbiornika. Na początek użyj prywatnego repozytorium bez plików startowych. Zwykłe repo zachowuje historię Git. Aby mieć powiązanie „forked from” w GitHub, potrzebny jest fork w serwisie i osobna gałąź startująca od dostarczonego main. Nie nadpisuj istniejącego main.
3. Po świadomej decyzji o wysłaniu kodu do pustego repo dodaj remote origin i wyślij tylko main. Sprawdź wynik Build and verify. Skonfiguruj ochronę tagów v* i gałęzi main. Workflow wydania wymaga uprawnień contents: write oraz możliwości tworzenia gałęzi catalog-beta i catalog-stable. Przy repo prywatnym katalog i paczki nie będą publicznie dostępne dla klientów Jellyfin.
4. Sprawdź ręcznie instalację według LAB-PL.md. Wersja beta.1 ma numer 0.3.0.1. Test obejmuje również przejście z 0.2.0.0, pojedynczy publisher, profil urządzenia, ustawienia, ograniczone konto i rollback.

## Wydanie

W release.json zmień tag, wersję i opis zmian. Uzgodnij informacje w build.yaml, opisie wtyczki, panelu i dokumentacji. Przykład beta to v0.3.0-beta.1 z wersją 0.3.0.1. Kolejna beta to .2. Dla stabilnego v0.3.0 używamy 0.3.0.65534, aby pozostać powyżej wszystkich bet w danej linii. Kolejną linię zacznij np. od v0.3.1-beta.1. Nie używaj tego samego taga ponownie.

Lokalna próba po zatwierdzeniu zmian w czystym drzewie, w Bash z .NET 10 SDK, Pythonem 3.10+, Node i Git:

```bash
bash build-folderview.sh
bash scripts/prepare.sh v0.3.0-beta.1
(cd artifacts && sha256sum -c SHA256SUMS)
```

Dopiero po dopuszczeniu wydania do publikacji wykonaj poniższe polecenia na sprawdzonym commicie main, który jest już na GitHub. Drugie polecenie uruchamia publikację.

```bash
git tag -a v0.3.0-beta.1 -m "DLNA FolderView 0.3.0 beta.1"
git push origin refs/tags/v0.3.0-beta.1
```

Workflow kompiluje, uruchamia testy reguł i walidację JS, wystawia GitHub Release wraz ze źródłami, metadanymi i sumami, następnie aktualizuje jeden manifest. Workflow nie uruchamia testu na TV. W razie błędu po utworzeniu wydania sprawdź wydanie i gałąź katalogu. Nie zastępuj binariów. Przywróć dokładnie manifest.json z istniejącego wydania po porównaniu sum i numerów albo przygotuj nowszą wersję. Sam powtórny przebieg na istniejącym wydaniu nie przejdzie.

## Planowane adresy po publikacji publicznej

- Beta — https://raw.githubusercontent.com/ozziemandias1987/jellyfin-plugin-dlna-folderview/catalog-beta/manifest.json
- Stable — https://raw.githubusercontent.com/ozziemandias1987/jellyfin-plugin-dlna-folderview/catalog-stable/manifest.json

Każdy kanał zawiera ostatnią wersję z tego kanału. Adres powstaje po pierwszym udanym wydaniu danego rodzaju. Przed udostępnieniem sprawdź anonimowe pobieranie JSON, banera i ZIP oraz instalację z katalogu na czystym serwerze. Zmiana kanału nie wykonuje downgrade. Przejście na starszą wersję wymaga ręcznego rollbacku.
