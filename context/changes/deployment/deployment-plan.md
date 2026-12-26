# Integracja i wdrożenie DogTrainer

Jak najszybciej opublikować pierwszą wersję DogTrainer na Render Free we Frankfurcie, a następnie publikować kolejne wersje aż do odbioru MVP dla jednego właściciela. Docelowo aplikacja zapisuje historię w Neon Free i pokazuje następną serię w mniej niż sekundę w aktywnej sesji, przy budżecie 0 zł miesięcznie.

Podstawą planu jest [decyzja infrastrukturalna](../../foundation/infrastructure.md).

Zakres tego planu obejmuje konfigurację środowiska, publikację i odbiór wdrożonej aplikacji. Zakres funkcji MVP opisuje [PRD](../../foundation/prd.md).

**Właściciel** obsługuje konta, wpisuje sekrety i zatwierdza publikację. **Agent** przygotowuje zmiany i wykonuje weryfikację techniczną w granicach udzielonego dostępu. Przy pozycji **Właściciel i agent** obie strony mają udział w wykonaniu lub odbiorze.

Polecenia uruchamiaj w PowerShellu z katalogu głównego repozytorium. Do prób używaj danych syntetycznych.

Lokalny development, próby migracji i wdrożenie MVP korzystają z jednej istniejącej bazy `dogtrainer` w Neon. Gdy aplikacja zacznie zapisywać prawdziwe dane, próby na tej bazie wykonuj na rekordach testowych z zachowaniem historii użytkownika.

## Wymagania wstępne i lokalny kontener

- [x] **Właściciel** zapewnia Git i SDK .NET 10 w PowerShellu. W razie potrzeby instaluje je przez `winget install --id Git.Git -e` i `winget install --id Microsoft.DotNet.SDK.10 -e` albo używa instalatorów producentów. Jeśli `dotnet` nie jest dostępny, dodaje `C:\Program Files\dotnet` do PATH użytkownika i otwiera nowy terminal. [Git dla Windows](https://git-scm.com/install/win) · [.NET na Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows)
- [x] **Właściciel** uruchamia Docker Desktop w trybie kontenerów Linux. W razie braku WSL 2 uruchamia `wsl --install --no-distribution` jako administrator i restartuje Windows. [Docker Desktop na Windows](https://docs.docker.com/desktop/setup/install/windows-install/) · [Polecenia WSL](https://learn.microsoft.com/en-us/windows/wsl/basic-commands)
- [x] **Właściciel** potwierdza dostęp do repozytorium DogTrainer na GitHub. Do obsługi PR przez terminal instaluje GitHub CLI, uruchamia `gh auth login --hostname github.com --git-protocol https` i loguje się w przeglądarce.
- [x] **Agent** sprawdza `gh auth status`, wersję Git, SDK .NET 10 i tryb `linux` w Dockerze. Przygotowuje `Dockerfile` i `.dockerignore` dla aplikacji Blazor Interactive Server, ustawia port `10000` w obrazie, kompiluje projekt, publikuje Release i uruchamia lokalny kontener.

```powershell
git --version
dotnet --list-sdks
docker info --format '{{.OSType}}'
dotnet build DogTrainer.csproj
dotnet publish DogTrainer.csproj -c Release
docker build --tag dog-trainer:local .
docker run --rm --publish 127.0.0.1:10000:10000 dog-trainer:local
```

- [x] **Agent** otwiera w drugim terminalu lub w przeglądarce `http://localhost:10000/counter`. Odczytuje z HTML faktyczny adres skryptu Blazora i sprawdza, czy zwraca HTTP 200. Potem klika **Click me**. Licznik ma reagować bez przeładowania. Testowy kontener zatrzymasz przez Ctrl+C.

Jeśli strona zwraca 200, ale skrypt Blazora 404, sprawdź kolejność w [Dockerfile](../../../Dockerfile). Kopiuj źródła Razor przed `dotnet publish`, które przywraca zależności. Przywracanie pakietów przed skopiowaniem źródeł może pominąć zasoby Blazora. [Zgłoszenie ASP.NET Core](https://github.com/dotnet/aspnetcore/issues/69341)

## Render i próba automatycznego wdrożenia

**Render CLI (opcjonalnie).** Agent może użyć CLI do odczytu logów i diagnostyki usługi. Jeśli jest potrzebne na Windows, pobiera archiwum z oficjalnych wydań, dodaje katalog z `render.exe` do PATH i sprawdza instalację przez `render --version`. Właściciel może wykonać kroki wdrożenia w panelu Render. [Render CLI](https://render.com/docs/cli) · [Oficjalne wydania](https://github.com/render-oss/cli/releases)

- [x] **Właściciel** zakłada usługę i zatwierdza dostęp integracji GitHub do repozytorium. W Render wybiera **New → Web Service** i łączy GitHub. Ustawia **Language** na **Docker**, **Branch** na `main`, **Region** na **Frankfurt** i **Instance Type** na **Free**. Zostawia puste **Root Directory**, używa `./Dockerfile` i ustawia **Auto-Deploy → On Commit**. Dla wdrożenia samego szkieletu połączenie z Neon jest zbędne.
- [x] **Agent** potwierdza, że commit z `Dockerfile` znajduje się na zdalnym `main`.
- [x] **Właściciel** uruchamia pierwszy deploy. W **Deploys** potwierdza SHA i status **Live**.
- [x] **Agent** otwiera `https://<adres-usługi>/counter` i sprawdza odpowiedzi HTTP 200 strony i jej skryptu. W narzędziach deweloperskich w **Network → WS** sprawdza połączenie `/_blazor` (HTTP 101) i klika **Click me**.
- [x] **Agent** przygotowuje i sprawdza zmianę na nowej gałęzi opartej na aktualnym `origin/main`. Za zgodą właściciela wykonuje `git push` i otwiera PR poleceniem `gh pr create --base main --head <gałąź>`.
- [x] **Właściciel** zatwierdza i scala PR. W **Deploys** potwierdza automatyczny start, SHA po scaleniu i status **Live**.
- [x] **Agent** powtarza próbę HTTPS i WebSocket oraz zapisuje wynik w planie. Próba [PR #1](https://github.com/JakubPawlak22/dog-trainer/pull/1) potwierdziła status Live dla `4ca30ee`, HTTP 200 dla strony i skryptu Blazora, otwarcie WebSocket i działanie licznika.

## Neon i lokalny sekret

**Neon CLI (opcjonalnie).** Agent może użyć CLI do automatyzacji zarządzania projektami, gałęziami i bazami Neon. Kroki konfiguracji istniejącej bazy `dogtrainer` można wykonać w konsoli Neon, a migracje wykonuje EF Core. [Neon CLI](https://neon.com/docs/cli) · [Polecenia baz danych](https://neon.com/docs/cli/databases)

- [x] **Właściciel** w Neon wybiera organizację **Free** i tworzy projekt z usługą **Postgres database** w regionie możliwie bliskim Render. Dla Frankfurtu wybiera **AWS Europe (Frankfurt)**, jeśli jest dostępny. W **Postgres database → Databases** wskazuje bazę `dogtrainer`, której używa przez cały projekt.
- [x] **Właściciel** w **SQL Editor** wybiera `dogtrainer` i wykonuje `SELECT current_database();`. Oczekiwany wynik to `dogtrainer`. W **Connect** wybiera tę samą gałąź i bazę oraz rolę z uprawnieniami do migracji. Wyłącza **Connection pooling** dla połączenia używanego w próbach migracji.
- [x] **Właściciel** zapisuje lokalnie `ConnectionStrings:DogTrainer` w magazynie .NET User Secrets. Używa formatu Npgsql z polami `Host`, `Port`, `Database=dogtrainer`, `Username`, `Password`, `SSL Mode=VerifyFull` i `Channel Binding=Require`. `UserSecretsId` w `DogTrainer.csproj` jest identyfikatorem tego magazynu. W środowisku `Development` aplikacja odczyta wartość automatycznie.

Przykład zapisu gotowego ciągu Npgsql. Wklej go po pojawieniu się monitu. Jeśli Neon pokazuje adres `postgresql://`, przepisz jego pola do formatu Npgsql według instrukcji Neon.

```powershell
$connectionString = Read-Host 'Wklej ciąg połączenia Npgsql dla dogtrainer' -MaskInput
try {
    @{ 'ConnectionStrings:DogTrainer' = $connectionString } |
        ConvertTo-Json -Compress |
        dotnet user-secrets set --project DogTrainer.csproj
} finally {
    Remove-Variable connectionString
}
```

Hasło wpisuj tylko w lokalnym monicie lub w docelowym magazynie sekretów. [Neon i EF Core](https://neon.com/docs/guides/dotnet-entity-framework) · [Przechowywanie lokalnych sekretów .NET](https://learn.microsoft.com/aspnet/core/security/app-secrets?tabs=windows)

## Integracja bazy i pierwsza migracja EF Core

- [x] **Agent** dodaje EF Core 10, Npgsql, ASP.NET Core Identity i `DogTrainerDbContext`. Rejestruje je w `Program.cs` i przypina `dotnet-ef` 10.0.16 w manifeście narzędzi. Uruchamia `dotnet tool restore` i potwierdza wersję przez `dotnet ef --version`.

- [x] **Agent** sprawdza zgodność modelu z zapisaną migracją i generuje SQL do przeglądu poleceniami poniżej. Model Identity jest w [DogTrainerDbContext.cs](../../../Data/DogTrainerDbContext.cs). Pierwszą migrację dla nowego modelu Identity tworzy poleceniem `dotnet ef migrations add InitialIdentity --project DogTrainer.csproj --context DogTrainerDbContext --output-dir Data/Migrations`. Jeśli w repozytorium jest już migracja, używa zapisanej wersji.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:DOTNET_ENVIRONMENT = 'Development'
dotnet ef migrations has-pending-model-changes --project DogTrainer.csproj --context DogTrainerDbContext
dotnet ef migrations script 0 InitialIdentity --project DogTrainer.csproj --context DogTrainerDbContext
```

- [x] **Agent** przegląda SQL. Przed zastosowaniem sprawdza na aktywnym połączeniu używającym tego samego sekretu, że `current_database()` to `dogtrainer`, działa TLS z `VerifyFull`, a rola ma `USAGE` i `CREATE` w schemacie `public`. Sprawdza też, czy `ConnectionStrings__DogTrainer` w środowisku nie nadpisuje lokalnego sekretu. Za zgodą właściciela stosuje konkretną migrację na świeżej bazie testowej poniższym poleceniem.

```powershell
dotnet ef database update 20261226220044_InitialIdentity --project DogTrainer.csproj --context DogTrainerDbContext
```

- [x] **Agent** sprawdza po migracji w `dogtrainer` cztery tabele `AspNetUsers`, `AspNetUserClaims`, `AspNetUserLogins` i `AspNetUserTokens` oraz wpis `20261226220044_InitialIdentity` w `public."__EFMigrationsHistory"`.

## Konto testowe i próba po HTTPS

- [x] **Agent** potwierdza, że wersja przeznaczona do wdrożenia zawiera polecenie `create-test-owner`, formularz `/login`, chronioną stronę `/account` i obsługę `/logout`.

- [x] **Właściciel** na świeżej bazie z zastosowaną migracją uruchamia polecenie poniżej i wpisuje dwukrotnie hasło w maskowanym monicie. Polecenie w trybie `Development` sprawdzi aktywne połączenie z `dogtrainer` i utworzy konto `owner` przez Identity. Jeśli konto już istnieje, użyj go do próby. Komenda odmawia dodania drugiego użytkownika.

   ```powershell
   dotnet run --project DogTrainer.csproj --launch-profile https -- create-test-owner
   ```

- [x] **Agent** sprawdza zaufany certyfikat lokalny poleceniem `dotnet dev-certs https --check --trust`. Próba potwierdziła, że certyfikat był już zaufany.
  - Jeśli brakuje certyfikatu, **właściciel** uruchamia `dotnet dev-certs https --trust` i potwierdza zaufanie certyfikatu deweloperskiego.
- [x] **Agent** uruchamia aplikację lokalnie po HTTPS.

   ```powershell
   dotnet run --project DogTrainer.csproj --launch-profile https
   ```

- [x] **Właściciel** otwiera `https://localhost:7050/login`, loguje się jako `owner`, odświeża `/account`, wylogowuje się i sprawdza przekierowanie na `/login` po ponownym otwarciu `/account`. Próba lokalna z kontem `owner` potwierdziła logowanie, wylogowanie i przekierowanie.
- [x] **Agent** sprawdza, że formularz odrzuca błędne logowanie, żądanie bez tokena CSRF dostaje HTTP 400, a `/register` zwraca HTTP 404. Zapisuje wynik próby właściciela w planie.

## Kolejne wdrożenie z bazą

- [x] **Agent** weryfikuje schemat dla wersji z logowaniem. [PR #2](https://github.com/JakubPawlak22/dog-trainer/pull/2) używa migracji `20261226220044_InitialIdentity`, której zastosowanie na `dogtrainer` potwierdzono wcześniej.
- [x] **Właściciel** ustawia w **Render → Environment** sekret `ConnectionStrings__DogTrainer` wskazujący na tę samą bazę `dogtrainer` i wybiera **Save only** przed scaleniem kodu logowania.
- [x] **Właściciel** scala PR do `main` i potwierdza automatyczny deploy oraz status **Live** dla `edd5884`.
- [x] **Agent** sprawdza publiczny HTTPS. Formularz `/login` zwraca HTTP 200, anonimowe wejście na `/account` przekierowuje na `/login`, fikcyjny login jest odrzucany po sprawdzeniu w bazie, a `/register` zwraca HTTP 404.
- [x] **Właściciel** potwierdza na Render logowanie jako `owner`, wylogowanie oraz przekierowanie z `/account` na `/login` po wylogowaniu.

Przy zmianie schematu agent przegląda SQL pod kątem wpływu na dane zapisane w `dogtrainer` i stosuje migrację po zatwierdzeniu przez właściciela.

## Do sprawdzenia po zakończeniu developmentu MVP

Próby wykonaj na Render, gdy logowanie właściciela, pełny przebieg treningu i historia działają z bazą Neon. Do prób użyj danych syntetycznych.

### Weryfikacja i odbiór

- [ ] **Agent** weryfikuje zapis treningu na wdrożonej wersji. Sprawdza ponowienie tej samej serii po utracie odpowiedzi i z dwóch kart, zapis ostatniej serii oraz dostęp do historii po restarcie.
- [ ] **Właściciel i agent** — Przećwiczyć wycofanie wersji przed odbiorem MVP. Zapisać dobry SHA i wersję schematu, zmierzyć czas rollbacku do live, sprawdzić odbudowę obrazu i potwierdzić logowanie oraz dostęp do historii w tej samej bazie.
- [ ] **Właściciel i agent** — Odebrać MVP na Render po akceptacji właściciela. Przejść trening na telefonie i komputerze po HTTPS, zmierzyć czas od zatwierdzenia serii do renderu następnej i osobno zmierzyć zimny start Render oraz wpływ wybudzenia Neon. Zweryfikować limity kont i zapisać wyniki.

### Wsparcie w sytuacjach nietypowych

- [ ] **Agent** — Przygotować instrukcję dla rozłączenia podczas zapisu. Ponownie połączyć kartę, odczytać stan z bazy i ustalić wynik tej samej operacji przed kolejną zmianą treningu.
- [ ] **Agent** — Przygotować instrukcję diagnozy niedostępności. Sprawdzić uśpienie, limity, log budowy i procesu, gotowość HTTP oraz połączenie z Neon. Właściciel przekazuje oczyszczony fragment logu, jeśli brakuje dostępu tylko do odczytu.
- [ ] **Agent** — Przygotować instrukcję rollbacku i rotacji. Przed cofnięciem wstrzymać auto-deploy i ustalić zgodność schematu oraz ważność sekretów. Gdy artefakt wygasł, odbudować dobry SHA z aktualną konfiguracją. Właściciel oddzielnie zatwierdza ręczny deploy produkcyjny, rollback, rotację i destrukcyjne migracje.

## Decyzja o kopiach historii

- [x] **Właściciel** — Wyłączył kopie zapasowe z zakresu MVP. Kopie, harmonogram i próba odtworzenia wypadają z kryteriów odbioru. Przy utracie danych plan MVP nie daje gwarancji odtworzenia historii.
