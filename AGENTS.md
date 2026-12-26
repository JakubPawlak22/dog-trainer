# Repository Guidelines

## Struktura projektu

DogTrainer to aplikacja Blazor Web App na .NET 10 z obsługą Interactive Server. Główny projekt to `DogTrainer.csproj`. Rejestrację usług i potok HTTP znajdziesz w `Program.cs`. Strony routowalne są w `Components/Pages/`, współdzielony układ i nawigacja w `Components/Layout/`, a statyczne zasoby w `wwwroot/`. Wymagania produktu i decyzje technologiczne są w `context/foundation/`. Przy zmianie funkcjonalności sprawdź `prd.md` oraz `tech-stack.md` w tym katalogu.

## Budowanie i uruchamianie

Uruchamiaj polecenia z katalogu głównego repozytorium.

- `dotnet restore DogTrainer.csproj` pobiera zależności projektu.
- `dotnet build DogTrainer.csproj` kompiluje aplikację.
- `dotnet run --project DogTrainer.csproj --launch-profile https` uruchamia aplikację lokalnie pod adresem `https://localhost:7050`.
- `dotnet watch --project DogTrainer.csproj` uruchamia aplikację w trybie obserwowania zmian.

## Styl i nazewnictwo

Stosuj cztery spacje w kodzie C# i Razor. Używaj PascalCase dla typów, publicznych członków i nazw komponentów, np. `MainLayout.razor`, a camelCase dla parametrów i zmiennych lokalnych. Zachowuj włączoną analizę typów nullable. Style ograniczone do komponentu trzymaj obok niego, np. `MainLayout.razor.css`.

## Weryfikacja zmian

Repozytorium nie ma jeszcze projektu testowego ani progu pokrycia. Przed zgłoszeniem zmiany uruchom build i ręcznie sprawdź zmieniony scenariusz w przeglądarce. Plan projektu przewiduje xUnit i Playwright.

## Commity i przegląd zmian

Historia zawiera krótkie opisy zmian, głównie po polsku, np. „Inicjalizacja projektu Blazor”. W opisie pull requesta podaj cel i sposób weryfikacji, dołącz powiązane zgłoszenie, jeśli istnieje, oraz zrzut dla widocznych zmian interfejsu. Trzymaj poza commitami lokalne pliki IDE, artefakty `bin/` i `obj/` oraz sekrety.

## Zasady dla agentów

Rozmawiaj z użytkownikiem po polsku. W ramach zadania możesz lokalnie edytować pliki i używać Node.js, npm, npx oraz poleceń Git do pracy w repozytorium (`add`, `commit`, `diff`, `log`, `status`, `branch`, `checkout`, `stash`), zgodnie z uprawnieniami sesji. Przed `git push` lub użyciem `curl`, `wget`, `Invoke-WebRequest` lub `Invoke-RestMethod` uzyskaj wyraźną zgodę. Nie używaj wymuszonego rekurencyjnego usuwania, w tym `rm -rf`, `rm -fr` oraz `Remove-Item -Recurse -Force`.
