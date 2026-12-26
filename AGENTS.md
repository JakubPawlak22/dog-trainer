# Repository Guidelines

## Struktura projektu

DogTrainer to aplikacja Blazor Web App na .NET 10 z obsługą Interactive Server. Główny projekt to `DogTrainer.csproj`. Rejestrację usług i potok HTTP znajdziesz w `Program.cs`. Strony routowalne są w `Components/Pages/`, współdzielony układ i nawigacja w `Components/Layout/`, a statyczne zasoby w `wwwroot/`. Wymagania produktu i decyzje technologiczne są w `context/foundation/`. Przy zmianie funkcjonalności sprawdź `prd.md` oraz `tech-stack.md` w tym katalogu.

## Budowanie i uruchamianie

Uruchamiaj polecenia z katalogu głównego repozytorium.

- `dotnet restore DogTrainer.csproj` pobiera zależności projektu.
- `dotnet build DogTrainer.csproj` kompiluje aplikację.
- `dotnet run --project DogTrainer.csproj --launch-profile https` uruchamia aplikację lokalnie z profilem HTTPS z `@Properties/launchSettings.json`.
- `dotnet watch --project DogTrainer.csproj` uruchamia aplikację w trybie obserwowania zmian.

## Styl i nazewnictwo

Stosuj cztery spacje w kodzie C# i Razor. Używaj PascalCase dla typów, publicznych członków i nazw komponentów, np. `MainLayout.razor`, a camelCase dla parametrów i zmiennych lokalnych. Style ograniczone do komponentu trzymaj obok niego, np. `MainLayout.razor.css`.

## Weryfikacja zmian

Repozytorium nie ma jeszcze projektu testowego ani progu pokrycia. Po każdej zmianie kodu uruchom polecenie kompilacji z sekcji „Budowanie i uruchamianie”. Jeśli zmieniasz interfejs, otwórz zmienioną stronę, przejdź zmieniony scenariusz od początku do końca i zapisz wynik w opisie zmiany.

## Commity i przegląd zmian

Pisz tytuł commita po polsku w jednym wierszu, np. „Aktualizacja reguł ignorowania plików”. W opisie pull requesta podaj cel i sposób weryfikacji, dołącz powiązane zgłoszenie, jeśli istnieje, oraz zrzut dla widocznych zmian interfejsu. Reguły ignorowania plików lokalnych znajdziesz w `@.gitignore`. Nie commituj sekretów.

## Zasady dla agentów

Render CLI używaj wyłącznie do odczytu logów i historii wdrożeń. Agentom nie wolno przez Render CLI tworzyć, zmieniać ani usuwać zasobów, uruchamiać wdrożeń ani restartować usług.

Rozmawiaj z użytkownikiem po polsku. W ramach zadania możesz lokalnie edytować pliki i używać Node.js, npm, npx oraz poleceń Git do pracy w repozytorium (`add`, `commit`, `diff`, `log`, `status`, `branch`, `checkout`, `stash`), zgodnie z uprawnieniami sesji. Przed `git push` lub użyciem `curl`, `wget`, `Invoke-WebRequest` lub `Invoke-RestMethod` uzyskaj wyraźną zgodę. Nie używaj wymuszonego rekurencyjnego usuwania, w tym `rm -rf`, `rm -fr` oraz `Remove-Item -Recurse -Force`.
