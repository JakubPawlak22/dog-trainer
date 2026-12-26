# Integracja i wdrożenie DogTrainer

Jak najszybciej opublikować pierwszą wersję DogTrainer na Render Free we Frankfurcie, a następnie publikować kolejne wersje aż do odbioru MVP dla jednego właściciela. Docelowo aplikacja zapisuje historię w Neon Free i pokazuje następną serię w mniej niż sekundę w aktywnej sesji, przy budżecie 0 zł miesięcznie.

Podstawa planu: [decyzja infrastrukturalna](../../foundation/infrastructure.md).

## Wymagania wstępne

### Windows i narzędzia

- [x] Potwierdzić Git i .NET 10 SDK. Na tej maszynie działa Git 2.56.1, a SDK 10.0.405 jest w `C:\Program Files\dotnet`. Na nowym komputerze użyj `winget install --id Git.Git -e` i `winget install --id Microsoft.DotNet.SDK.10 -e` lub instalatorów producentów. [Git dla Windows](https://git-scm.com/install/win) · [.NET na Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [x] Zapewnić dostęp do `dotnet` w PowerShell. Polecenie `dotnet --list-sdks` w PowerShell potwierdziło dostęp do SDK 10.0.405. Jeśli polecenia nadal brakuje, dodaj katalog `C:\Program Files\dotnet` do PATH użytkownika lub użyj `& 'C:\Program Files\dotnet\dotnet.exe' --list-sdks`. WinGet nie uruchomił się w sprawdzanej sesji, więc w razie potrzeby użyj instalatora z dokumentacji. [.NET na Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [x] Uruchomić Docker Desktop do lokalnego testu kontenera Linux. Polecenie `docker info --format '{{.OSType}}'` zwróciło `linux`. Na nowym komputerze pobierz oficjalny instalator i użyj WSL 2. Jeśli WSL brakuje, uruchom `wsl --install --no-distribution` w PowerShell jako administrator i zrestartuj Windows. Sprawdź `wsl --status`. [Docker Desktop na Windows](https://docs.docker.com/desktop/setup/install/windows-install/) · [Polecenia WSL](https://learn.microsoft.com/en-us/windows/wsl/basic-commands)
- [x] Przy integracji Neon przygotować narzędzie migracji EF Core. Przypięto `dotnet-ef` w wersji 10.0.16 w manifeście repozytorium i przywrócono przez `dotnet tool restore`. Sprawdź `dotnet ef --version`. [Narzędzia EF Core](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
- [ ] Opcjonalnie przygotować Render CLI do logów i diagnostyki. Użyj `winget install render.cli` albo pobierz archiwum Windows z oficjalnych wydań, dodaj katalog z `render.exe` do PATH i sprawdź `render --version`. Pierwszy deploy można obsłużyć w panelu. [Render CLI](https://render.com/docs/cli) · [Wydania CLI](https://github.com/render-oss/cli/releases)

### Konta i dostępy

- [x] Przed pierwszym wdrożeniem sprawdzić dostęp do konta GitHub i repozytorium DogTrainer. Wykorzystaj istniejące konto lub utwórz je, jeśli go brakuje. Właściciel musi móc zatwierdzić połączenie z Render. Potwierdź, że commit przeznaczony do wdrożenia znajduje się na zdalnym `main`. Render pobrał pierwszy commit wdrożeniowy `a6e01d2` ze zdalnego `main`. [Pierwsze kroki z GitHub](https://docs.github.com/en/get-started/onboarding/getting-started-with-your-github-account)
- [x] Przed pierwszym wdrożeniem zalogować się do Render, np. kontem GitHub, i nadać integracji dostęp do repozytorium DogTrainer. W panelu wybierz Web Service, Docker, Frankfurt i Free. Render zbuduje obraz z Dockerfile w repozytorium. Konto Docker Hub jest zbędne przy tej ścieżce z publicznymi obrazami bazowymi. [Połączenie Render z GitHub](https://render.com/docs/git-provider) · [Docker na Render](https://render.com/docs/docker)
- [x] Przygotować projekt Neon do integracji bazy. Baza `dogtrainer` służy na tym etapie do testów i prób migracji. Połączenie z nią potwierdzono w konsoli Neon zapytaniem `SELECT current_database()`. Neon CLI i lokalny serwer PostgreSQL są opcjonalne. [Projekt Neon](https://neon.com/faqs/create-new-neon-project)
- [x] Przygotować dostęp agenta do bazy testowej. Agent przygotowuje migracje w repozytorium i sprawdza je przez `dotnet ef database update` z danymi połączenia przekazanymi jako sekret. Do pojedynczych operacji SQL można użyć klienta `psql` i roli o odpowiednim zakresie. Dla produkcji sprawdzić SQL z migracji przed zastosowaniem. Neon CLI przydaje się przy automatyzacji zarządzania projektami, gałęziami i bazami. [Migracje EF Core](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying?tabs=dotnet-core-cli) · [Neon CLI](https://neon.com/docs/cli/databases)

## Zakres i kolejność

- [x] Rozpoznać punkt startowy. Repozytorium zawiera szkielet .NET 10 z Interactive Server i obsługą ponownego łączenia. Identity, PostgreSQL, trwały trening, kontener i konfiguracja wdrożenia w Render wymagają przygotowania.
- [x] Przygotować pierwszą wersję do publikacji. Uruchomić build i publikację Release, zbudować kontener .NET 10 i lokalnie sprawdzić port oraz gotowość HTTP.
- [x] Opublikować pierwszą wersję na Render Free. Połączyć repozytorium przez integrację GitHub, wybrać gałąź `main`, runtime Docker i ustawić **Auto-Deploy → On Commit**. Render pobiera commit i buduje obraz z Dockerfile. Potwierdzono SHA, port 10000 w kontenerze, publiczny HTTPS, stan Live i połączenie WebSocket po wdrożeniu poprawki. Sprawdzenie schematu widzianego przez aplikację za zaufanym proxy pozostaje do wykonania przed integracją logowania. Do prób używać danych syntetycznych. [Automatyczne wdrożenia Render](https://render.com/docs/deploys#automatic-deploys)
- [x] Potwierdzić automatyczne wdrożenie po scaleniu PR do `main`. Agent wykonuje lokalny build i odpowiednie próby przed akceptacją PR przez właściciela. Po scaleniu natywna integracja GitHub z Render uruchamia build i wdrożenie. Jedynym mechanizmem automatycznej publikacji jest Render. W panelu Deploys potwierdzić typ automatyczny, zgodność SHA i stan live, a następnie zapisać wynik próby na Render. Przy niepowodzeniu sprawdzić logi budowy lub procesu i w razie potrzeby wstrzymać auto-deploy. [Automatyczne wdrożenia Render](https://render.com/docs/deploys#automatic-deploys)
  - Po scaleniu [PR #1](https://github.com/JakubPawlak22/dog-trainer/pull/1) do `main` właściciel potwierdził automatyczny start wdrożenia. SHA po scaleniu to `4ca30ee9e63b9b76d9adb7ff7ff598cf8097f522`. Publiczny `/counter` i skrypt Blazora zwróciły HTTP 200 po HTTPS, a połączenie WSS z `/_blazor` zostało otwarte. Właściciel potwierdził w panelu Deploys status Live dla `4ca30ee` oraz działanie licznika bez przeładowania strony.
- [x] Dodać pakiety EF Core 10, dostawcę Npgsql i ASP.NET Core Identity z magazynem EF Core. Zdefiniować `DbContext` dla danych logowania i zarejestrować go wraz z Identity w `Program.cs`.
- [x] Skonfigurować połączenie z Neon dla `DbContext`. Dane połączenia do testowej bazy `dogtrainer` wczytywać z lokalnego sekretu. Sprawdzić TLS i uprawnienia roli używanej do migracji.
- [x] Wygenerować i przejrzeć pierwszą migrację EF Core z modelu Identity. Migrację `20261226220044_InitialIdentity` zapisano w repozytorium i zastosowano na testowej bazie `dogtrainer` po potwierdzeniu TLS i uprawnień roli. Sprawdzono cztery tabele Identity i wpis w `__EFMigrationsHistory`.
- [x] Dodać logowanie i wylogowanie właściciela bez publicznej rejestracji. Właściciel potwierdził lokalnie po HTTPS, że konto `owner` w testowej bazie `dogtrainer` może się zalogować i wylogować, a wejście na `/account` po wylogowaniu przekierowuje na `/login`.
- [ ] Skonfigurować trwały, chroniony magazyn kluczy Data Protection. Sprawdzić, czy sesja właściciela jest nadal ważna po wymianie kontenera.
- [ ] Przed wdrożeniem wersji zapisującej prawdziwe dane utworzyć osobną bazę dla danych użytkownika. Bazę `dogtrainer` zachować do prób. Sprawdzić i zastosować migracje na nowej bazie, a jej adres połączenia ustawić jako sekret w Render.

## Do sprawdzenia po zakończeniu developmentu MVP

Próby wykonaj na Render, gdy logowanie właściciela, pełny przebieg treningu i historia działają z bazą Neon. Do prób użyj danych syntetycznych.

- [ ] Zweryfikować odporność treningu. Stan wynika z bazy, a ponowienie zapisu tej samej serii jest bezpieczne po utracie odpowiedzi i równoległym wejściu z dwóch kart. Przetestować ostatnią serię i odzyskanie historii po restarcie.
- [ ] Przećwiczyć wycofanie wersji przed odbiorem MVP. Zapisać dobry SHA i wersję schematu, zmierzyć czas rollbacku do live, sprawdzić odbudowę obrazu i potwierdzić logowanie oraz dostęp do historii w tej samej bazie.
- [ ] Odebrać MVP na Render po akceptacji właściciela. Przejść trening na telefonie i komputerze po HTTPS, zmierzyć czas od zatwierdzenia serii do renderu następnej i osobno zmierzyć zimny start Render oraz wpływ wybudzenia Neon. Zweryfikować limity kont i zapisać wyniki.

## Wsparcie w sytuacjach nietypowych

- [ ] Przygotować instrukcję dla rozłączenia podczas zapisu. Ponownie połączyć kartę, odczytać stan z bazy i ustalić wynik tej samej operacji przed kolejną zmianą treningu.
- [ ] Przygotować instrukcję diagnozy niedostępności. Sprawdzić uśpienie, limity, log budowy i procesu, gotowość HTTP oraz połączenie z Neon. Właściciel przekazuje oczyszczony fragment logu, jeśli brakuje dostępu tylko do odczytu.
- [ ] Przygotować instrukcję rollbacku i rotacji. Przed cofnięciem wstrzymać auto-deploy i ustalić zgodność schematu oraz ważność sekretów. Gdy artefakt wygasł, odbudować dobry SHA z aktualną konfiguracją. Właściciel oddzielnie zatwierdza ręczny deploy produkcyjny, rollback, rotację i destrukcyjne migracje.

## Decyzja o kopiach historii

- [x] Właściciel wyłączył kopie zapasowe z zakresu MVP. Kopie, harmonogram i próba odtworzenia wypadają z kryteriów odbioru. Przy utracie danych plan MVP nie daje gwarancji odtworzenia historii.
