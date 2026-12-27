# Dodać pierwsze ćwiczenie — plan implementacji

## Overview

S-01 umożliwia zalogowanemu właścicielowi zapisanie ćwiczenia i odczytanie go w prywatnej bibliotece. To realizuje FR-004 i FR-005, pierwszą część US-02 oraz BR-05. Dostęp wykorzystuje istniejący mechanizm FR-001–FR-003 i podlega NFR-07.

## Current State Analysis

Aplikacja ma działającą obsługę konta właściciela i bazę PostgreSQL z migracją Identity. Kontekst nie ma jeszcze encji ćwiczenia, a nawigacja nie prowadzi do biblioteki. Lokalna aplikacja i wdrożenie wskazują według planu wdrożenia na wspólną bazę Neon.

## Desired End State

Właściciel otwiera **Ćwiczenia** z menu, dodaje obowiązkową nazwę i opis i widzi zapisany wpis na liście. Lista pozostaje dostępna po odświeżeniu i ponownym zalogowaniu. Nazwy porównujemy bez uwzględniania wielkości liter i białych znaków na brzegach. Oryginalna pisownia po przycięciu pozostaje widoczna.

### Key Discoveries:

- Chroniona strona konta używa `[Authorize]`, a menu korzysta z `AuthorizeView`. [Strona konta](../../../Components/Pages/OwnerAccount.razor#L1) · [Menu](../../../Components/Layout/NavMenu.razor#L12)
- Istniejący kontekst EF Core jest rejestrowany na żądanie i obsługuje Identity przez Npgsql. [Rejestracja usług](../../../Program.cs#L14) · [Model](../../../Data/DogTrainerDbContext.cs#L7)
- Repozytorium zawiera wzorzec filtrowania błędu unikalności po kodzie PostgreSQL i nazwie ograniczenia. [Tworzenie konta](../../../Commands/CreateTestOwnerCommand.cs#L42)

## What We're NOT Doing

Edycja i usuwanie ćwiczeń należą do S-09 i S-10. Plany treningowe, trening i historia są kolejnymi zmianami. Konfiguracja rejestracji, sesji, dostawcy bazy i automatycznego wdrożenia pozostaje w zakresie istniejącego szkieletu.

## Implementation Approach

Użyć jednego chronionego widoku Razor renderowanego na serwerze, z nazwanym formularzem i listą na `/exercises`. Aktualny wzorzec konta zapewnia obsługę ciasteczka i ochronę żądań. Po udanym zapisie wrócić na bibliotekę przez przekierowanie, żeby odświeżenie pobierało listę bez ponawiania formularza. Zapis i odczyt korzystają z kontekstu EF przypisanego do żądania HTTP.

## Phase 1: Model i migracja

### Overview

Rozszerzyć istniejący model PostgreSQL o trwały zapis ćwiczenia i gwarancję unikalności nazwy.

### Changes Required:

#### 1. Encja ćwiczenia i konfiguracja EF

**File** `Data/Exercise.cs` i `Data/DogTrainerDbContext.cs`.

**Intent** Przechować ćwiczenie pod stabilnym identyfikatorem, którego użyje później plan treningu.

**Contract** Tabela `Exercises` zawiera klucz `Id` typu `int`, wymagane `Name` do 120 znaków i `Description` do 2000 znaków oraz wymagane `NormalizedName`. Przyciąć brzegi nazwy i opisu. Klucz porównania nazwy wyprowadzić z przyciętej nazwy przez normalizację Unicode NFC i zmianę liter na wielkie w kulturze niezmiennej. Zachować polskie znaki i wewnętrzne spacje. Unikalny indeks `IX_Exercises_NormalizedName` egzekwuje regułę w jednej wspólnej bibliotece właściciela. Długość klucza po normalizacji nie podlega limitowi pola wyświetlanego. Konfiguracja modelu zachowuje mapowanie bazowe Identity.

#### 2. Addytywna migracja

**File** `Data/Migrations/`.

**Intent** Dodać tabelę i indeks w obecnym łańcuchu migracji.

**Contract** Wygenerować migrację `AddExercises` poleceniem `dotnet ef migrations add AddExercises --project DogTrainer.csproj --context DogTrainerDbContext --output-dir Data/Migrations`. Przejrzeć migrację i zaktualizowany snapshot. Migracja w górę dodaje wyłącznie tabelę ćwiczeń wraz z jej ograniczeniami i indeksem.

### Success Criteria:

#### Automated Verification:

- Kompilacja kończy się powodzeniem (`dotnet build DogTrainer.csproj`).
- Model odpowiada migracjom (`dotnet ef migrations has-pending-model-changes --project DogTrainer.csproj --context DogTrainerDbContext`).
- Skrypt `dotnet ef migrations script 20261226220044_InitialIdentity AddExercises --project DogTrainer.csproj --context DogTrainerDbContext` generuje SQL dodający tabelę ćwiczeń i unikalny indeks bez zmian w tabelach Identity.

#### Manual Verification:

- Na bazie testowej z zastosowaną migracją początkową migracja dodaje tabelę ćwiczeń i zachowuje istniejące konto właściciela.

---

## Phase 2: Prywatna biblioteka

### Overview

Połączyć formularz, zapis w bazie i odczyt listy w jednej chronionej stronie po polsku.

### Changes Required:

#### 1. Widok biblioteki i zapis

**File** `Components/Pages/Exercises.razor`, z lokalnym plikiem częściowym lub stylem obok komponentu, jeżeli wymaga tego czytelność.

**Intent** Udostępnić właścicielowi utworzenie ćwiczenia i ponowny odczyt listy z bazy.

**Contract** Chroniona trasa `/exercises` przyjmuje wyłącznie nazwę i opis z modelu formularza. Użyć statycznego SSR, unikalnej nazwy formularza i wbudowanej ochrony anty-CSRF. Po stronie serwera przyciąć wejście i odrzucić wartości puste, zawierające tylko białe znaki lub przekraczające 120 i 2000 znaków po przycięciu. Zachować pola po błędzie i przypisać konflikt indeksu `IX_Exercises_NormalizedName` do pola nazwy z komunikatem „Ćwiczenie o tej nazwie już istnieje”. Pozostałe błędy zapisu zgłosić ogólnym komunikatem i zapisać diagnostykę bez treści formularza ani parametrów połączenia. Odczytać listę bez śledzenia encji, uporządkowaną według klucza nazwy. Pokazać nazwę i opis jako tekst oraz komunikat „Nie masz jeszcze ćwiczeń” przy pustej liście.

#### 2. Wejście z menu właściciela

**File** `Components/Layout/NavMenu.razor`.

**Intent** Zapewnić wejście na stronę z bieżącego przepływu po zalogowaniu.

**Contract** Link **Ćwiczenia** prowadzi do `/exercises` i jest widoczny w istniejącej sekcji dla zalogowanego użytkownika. Ochrona dostępu obejmuje żądania strony i formularza niezależnie od widoczności linku.

### Success Criteria:

#### Automated Verification:

- Kompilacja kończy się powodzeniem (`dotnet build DogTrainer.csproj`).

#### Manual Verification:

- Po zalogowaniu odnośnik Ćwiczenia otwiera bibliotekę. Zapis nazwy „ Siad ” z opisem pokazuje „Siad” i opis na liście, a odświeżenie nadal pokazuje dokładnie jeden wpis.
- Próba zapisania „siad” po „Siad” pokazuje komunikat przy nazwie i nie dodaje wiersza. Dwa równoczesne zgłoszenia tej samej nowej nazwy z dwóch zalogowanych kart kończą się jednym wpisem.
- Pusta nazwa lub opis, same białe znaki oraz wartości powyżej limitów 120 i 2000 znaków dają komunikaty po polsku i nie tworzą rekordu. Poprawienie pól pozwala zapisać ćwiczenie.
- Anonimowe wejście na /exercises oraz ponowne wejście po wylogowaniu prowadzą do logowania. Po ponownym zalogowaniu biblioteka pokazuje wcześniej zapisane ćwiczenie.
- Na telefonie i komputerze można odczytać nazwę i opis oraz wypełnić formularz bez przewijania poziomego. Przy pustej bazie strona pokazuje zrozumiały stan pusty.
- Po wylogowaniu w drugiej karcie wysłanie wcześniej otwartego formularza zostaje odrzucone. W osobnej próbie zalogowany właściciel wysyła poprawne dane bez prawidłowego tokena CSRF. Serwer odrzuca oba żądania POST i żadne z nich nie tworzy ćwiczenia.
- Po zapisaniu „Łapa” serwer odrzuca „ łAPA ” jako duplikat, ale przyjmuje „Lapa”. Po zapisaniu „Wróć” odrzuca „Wróć” (o + U+0301) jako duplikat. Przyjmuje obie nazwy `Daj łapę` i `Daj  łapę` z odpowiednio jedną i dwiema spacjami wewnętrznymi.

---

## Testing Strategy

### Unit Tests:

Walidację i porównywanie nazw sprawdzić w scenariuszu formularza. Projekt testowy pozostaje poza zakresem tej zmiany.

### Integration Tests:

Próba z rzeczywistym PostgreSQL obejmuje migrację z istniejącego schematu Identity i dwa równoczesne zapisy. Weryfikacja obejmuje też odrzucenie żądania formularza bez prawidłowego tokena w lokalnym środowisku testowym.

### Manual Testing Steps:

1. Na wspólnej bazie Neon `dogtrainer` użyć konta testowego. Uruchomić `dotnet run --project DogTrainer.csproj --launch-profile https`, zalogować się przez `/login` i wejść do biblioteki z menu. Stan pusty sprawdzić przed pierwszym zapisem. Jeśli są już wpisy, zachować je i odnotować brak możliwości powtórzenia tej części próby.
2. Dla każdej próby wybrać nowy, nieużywany prefiks, np. `[S01-20261227-01] `. W przykładach z fazy 2 dodać go przed treścią nazwy, po początkowych białych znakach, np. „ [S01-20261227-01] Siad ” i „[S01-20261227-01] siad”. Zachować ten sam prefiks w porównywanych parach i obu kartach. Wliczać go do limitu długości i pozostawić puste pola oraz same białe znaki bez prefiksu.
3. Przejść kryteria fazy 2. Przy próbie równoczesnego zapisu przygotować tę samą nową nazwę w obu kartach. Do każdego odrzucanego POST z kroku 2.7 użyć innej niezajętej nazwy i poprawnego opisu. Po ponownym zalogowaniu zweryfikować brak obu wpisów.
4. W opisie zmiany zapisać wyniki, prefiks i odczytane z tabeli `Exercises` identyfikatory `Id` rekordów utworzonych w tej próbie. Uzgodnić z właścicielem termin ich usunięcia. Do czasu oddzielnej zgody na usunięcie konkretnych rekordów pozostawić je w bazie. Przed usunięciem potwierdzić zgodność ID i nazw z próbą.

## Performance Considerations

Przy bibliotece jednego właściciela wystarczy jedno zapytanie odczytujące listę przy żądaniu strony i jeden zapis po zatwierdzeniu formularza. Indeks rozstrzyga konflikt także przy równoległym zapisie.

## Migration Notes

Przywrócić lokalne narzędzie poleceniem `dotnet tool restore`. Zweryfikować SQL i zastosować migrację na bazie testowej. Jeśli próba wymaga wspólnej bazy Neon, właściciel zatwierdza zastosowanie migracji zgodnie z planem wdrożenia. Zastosować migrację przed scaleniem zmiany uruchamiającym wdrożenie na Render. Ewentualne wycofanie wersji aplikacji pozostawia dodatkową tabelę i zapisane ćwiczenia. Cofnięcie samej migracji usuwa tabelę i wymaga oddzielnej zgody.

## References

- [S-01 w roadmapie](../../foundation/roadmap.md#s-01-dodać-pierwsze-ćwiczenie)
- [PRD](../../foundation/prd.md)
- [Stos technologiczny](../../foundation/tech-stack.md)
- [Plan wdrożenia](../deployment/deployment-plan.md)

## Progress

> `- [ ]` oznacza oczekujące kryterium, `- [x]` oznacza ukończone. Po zatwierdzeniu zmiany dopisz ` — <commit sha>`. Zachowuj tytuły kroków.

### Phase 1: Model i migracja

#### Automated

- [x] 1.1 Kompilacja kończy się powodzeniem (`dotnet build DogTrainer.csproj`). — 1f3f4c7
- [x] 1.2 Model odpowiada migracjom (`dotnet ef migrations has-pending-model-changes --project DogTrainer.csproj --context DogTrainerDbContext`). — 1f3f4c7
- [x] 1.3 Skrypt `dotnet ef migrations script 20261226220044_InitialIdentity AddExercises --project DogTrainer.csproj --context DogTrainerDbContext` generuje SQL dodający tabelę ćwiczeń i unikalny indeks bez zmian w tabelach Identity. — 1f3f4c7

#### Manual

- [x] 1.4 Na bazie testowej z zastosowaną migracją początkową migracja dodaje tabelę ćwiczeń i zachowuje istniejące konto właściciela. — 1f3f4c7

### Phase 2: Prywatna biblioteka

#### Automated

- [x] 2.1 Kompilacja kończy się powodzeniem (`dotnet build DogTrainer.csproj`). — 82b1c57

#### Manual

- [x] 2.2 Po zalogowaniu odnośnik Ćwiczenia otwiera bibliotekę. Zapis nazwy „ Siad ” z opisem pokazuje „Siad” i opis na liście, a odświeżenie nadal pokazuje dokładnie jeden wpis. — 82b1c57
- [x] 2.3 Próba zapisania „siad” po „Siad” pokazuje komunikat przy nazwie i nie dodaje wiersza. Dwa równoczesne zgłoszenia tej samej nowej nazwy z dwóch zalogowanych kart kończą się jednym wpisem. — 82b1c57
- [x] 2.4 Pusta nazwa lub opis, same białe znaki oraz wartości powyżej limitów 120 i 2000 znaków dają komunikaty po polsku i nie tworzą rekordu. Poprawienie pól pozwala zapisać ćwiczenie. — 82b1c57
- [x] 2.5 Anonimowe wejście na /exercises oraz ponowne wejście po wylogowaniu prowadzą do logowania. Po ponownym zalogowaniu biblioteka pokazuje wcześniej zapisane ćwiczenie. — 82b1c57
- [x] 2.6 Na telefonie i komputerze można odczytać nazwę i opis oraz wypełnić formularz bez przewijania poziomego. Przy pustej bazie strona pokazuje zrozumiały stan pusty. — 82b1c57
- [x] 2.7 Po wylogowaniu w drugiej karcie wysłanie wcześniej otwartego formularza zostaje odrzucone. W osobnej próbie zalogowany właściciel wysyła poprawne dane bez prawidłowego tokena CSRF. Serwer odrzuca oba żądania POST i żadne z nich nie tworzy ćwiczenia. — 82b1c57
- [x] 2.8 Po zapisaniu „Łapa” serwer odrzuca „ łAPA ” jako duplikat, ale przyjmuje „Lapa”. Po zapisaniu „Wróć” odrzuca „Wróć” (o + U+0301) jako duplikat. Przyjmuje obie nazwy `Daj łapę` i `Daj  łapę` z odpowiednio jedną i dwiema spacjami wewnętrznymi. — 82b1c57
