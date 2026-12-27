# Dodać pierwsze ćwiczenie — skrót planu

> [Pełny plan](plan.md)

## What & Why

S-01 daje właścicielowi prywatną bibliotekę ćwiczeń. Może dodać nazwę i opis z notatek, a później wrócić do zapisanej listy. Działająca biblioteka umożliwi ułożenie pierwszego planu w S-02.

## Starting Point

DogTrainer ma konto właściciela, logowanie i wylogowanie oraz połączenie z PostgreSQL. Obecna migracja obsługuje konto, a biblioteka ćwiczeń potrzebuje własnej tabeli i widoku.

## Desired End State

Po zalogowaniu właściciel wybiera **Ćwiczenia** z menu i zapisuje nazwę oraz opis. Odświeżenie strony pokazuje ten sam wpis, a wylogowanie zamyka dostęp do biblioteki. Zapis „Siad” powoduje odrzucenie kolejnej próby dodania nazwy „siad”.

## Key Decisions Made

| Decyzja | Wybór | Uzasadnienie |
| --- | --- | --- |
| Rozpoznawanie duplikatów | Wielkość liter i białe znaki na brzegach nazwy są pomijane. | Właściciel potwierdził, że „Siad” i „siad” to jedna nazwa. |
| Trwały zapis | Tabela ćwiczeń w obecnej bazie, osobny klucz porównania z unikalnym indeksem. | Baza zachowuje unikalność również przy dwóch równoczesnych zapisach. |
| Interfejs | Jedna polskojęzyczna strona `/exercises` z formularzem i listą. | Obsługa jednego formularza korzysta z obecnego układu i sesji właściciela. |
| Walidacja | Oba pola są wymagane. Po przycięciu nazwa ma do 120 znaków, a opis do 2000. | Formularz stosuje przewidywalne ograniczenia dla nazwy i tekstowej instrukcji. |
| Odświeżenie | Po zapisie przeglądarka przechodzi na listę. | Odświeżenie ponownie odczytuje bazę bez powtarzania zapisu. |

## Scope

**Zakres**

- Utworzenie ćwiczenia i odczyt prywatnej listy.
- Ochrona strony i formularza oraz komunikaty o błędach po polsku.
- Addytywna migracja i próba na PostgreSQL.

**Poza zakresem**

- Edycja i usuwanie ćwiczeń, układanie planów, trening i historia.
- Zmiany sposobu logowania i wdrażania aplikacji.

## Architecture / Approach

Strona Razor przetwarza formularz na serwerze. Żądanie odczytuje lub zapisuje dane przez obecny kontekst EF Core. Po udanym zapisie przeglądarka przechodzi do listy, która pobiera aktualne dane z bazy.

## Phases at a Glance

| Faza | Rezultat | Co sprawdzamy |
| --- | --- | --- |
| 1. Model i migracja | Trwała tabela z unikalnym indeksem. | Migracja zachowuje konto i istniejące tabele Identity. |
| 2. Prywatna biblioteka | Chroniona lista i formularz. | Zapis, odświeżenie, walidacja, równoczesny duplikat i dostęp po wylogowaniu. |

**Warunki rozpoczęcia** SDK .NET 10 i istniejący projekt. Do próby integracyjnej potrzebna jest baza testowa oraz konto właściciela.
**Orientacyjny nakład** Dwie krótkie sesje implementacyjne, po jednej na fazę, z osobną próbą w przeglądarce.

## Open Risks & Assumptions

- Plan wdrożenia wskazuje wspólną bazę Neon. Przed zastosowaniem migracji na tej bazie właściciel zatwierdza operację.
- Jedna biblioteka odpowiada jednemu kontu właściciela zgodnie z PRD.
- Użycie unikalnego indeksu jest istotne przy równoczesnym wysłaniu tego samego formularza z dwóch kart.

## Success Criteria (Summary)

- Zalogowany właściciel zapisuje nazwę i opis, a po odświeżeniu nadal widzi wpis.
- Puste lub zbyt długie dane i powtórzenie nazwy dają komunikat po polsku.
- Przed zalogowaniem oraz po wylogowaniu wejście do biblioteki prowadzi do logowania.

## References

- [S-01 w roadmapie](../../foundation/roadmap.md#s-01-dodać-pierwsze-ćwiczenie)
- [PRD](../../foundation/prd.md)
- [Plan wdrożenia](../deployment/deployment-plan.md)
