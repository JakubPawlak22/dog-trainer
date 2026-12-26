---
project: "Strona internetowa do treningu psa"
context_type: greenfield
created: 2026-12-21
updated: 2026-12-21
product_type: web-app
target_scale:
  users: small
timeline_budget:
  mvp_weeks: 3
  hard_deadline: 2027-01-10
  after_hours_only: true
checkpoint:
  current_phase: 8
  phases_completed: [1, 2, 3, 4, 5, 6, 7]
  gray_areas_resolved:
    - topic: Obecny sposób zapisu
      decision: Notatki elektroniczne.
    - topic: Historia treningów
      decision: Data, nazwa planu, wykonane ćwiczenia oraz liczba serii i powtórzeń każdego ćwiczenia.
    - topic: Plany treningowe
      decision: Plany można edytować i uruchamiać wielokrotnie. Dla każdego ćwiczenia ustala się liczbę serii i powtórzeń w serii.
    - topic: Stoper
      decision: Opcjonalne rozszerzenie.
    - topic: Dostęp do strony
      decision: Jedno konto z pełnym dostępem, login i hasło bez wymaganego e-maila, zapamiętanie aktywnej sesji.
    - topic: Zakres pierwszej wersji
      decision: Stoper pozostaje poza MVP.
    - topic: Budżet czasu
      decision: 24 godziny na cały etap obejmujący naukę i przygotowanie pierwszej wersji. Harmonogram elastyczny, maksymalnie 3 tygodnie na MVP, do 10 stycznia 2027 r. włącznie.
  frs_drafted: 24
  quality_check_status: accepted
---

## Seed idea

przejdźmy do planowania strony internetowej do treningu psa zgodnie z ustalonymi założeniami

Chcę utworzyć aplikację do prowadzenia treningu dla psa. Pozwala na utworzenie ćwiczenia razem z opisem. Następnie z ćwiczeń można zbudować plan ćwiczenia, czyli kilka ćwiczeń, a dla każdego ćwiczenia liczba serii i liczba powtórzeń w serii.
Następnie dany plan można uruchomić. Uruchomiony plan pokazuje aktualne ćwiczenie razem z opisem oraz możliwość przejść do kolejnej serii lub kolejnego ćwiczenia. Zakończony trening zapisuje się w historii. Zastanawiam się jeszcze nad stoperem wyświetlającym się w trakcie ćwiczeń,

## Vision & Problem Statement

Właściciel psa zapisuje ćwiczenia w notatkach elektronicznych. Przy planowaniu treningu nie pamięta, jakie ćwiczenia ma do wyboru, jak je wykonywać ani ile serii i powtórzeń wykonał wcześniej.

Prywatna strona internetowa połączy bibliotekę nazw i opisów ćwiczeń z planami wielokrotnego użytku, prowadzeniem przez kolejne serie i ćwiczenia oraz historią wykonanych treningów.

Przy większej skali każdy właściciel miałby własne ćwiczenia, plany i historię. Zasady treningu pozostałyby takie same.

## User & Persona

Jedynym użytkownikiem jest właściciel psa. Korzysta ze strony, gdy układa plan, prowadzi trening ze swoim psem lub sprawdza, ile serii i powtórzeń wykonał poprzednio.

## Success Criteria

### Primary

Właściciel tworzy ćwiczenia i układa z nich plan. Uruchamia trening, widzi opis aktualnego ćwiczenia i zatwierdza całe serie. Po ostatniej serii ostatniego ćwiczenia trening automatycznie się kończy. W historii właściciel widzi datę, nazwę planu, wykonane ćwiczenia oraz liczby serii i powtórzeń.

### Secondary

- Po zatwierdzeniu serii strona automatycznie przechodzi do następnej serii lub następnego ćwiczenia.
- Po odświeżeniu strony właściciel wraca do bieżącego ćwiczenia i serii.
- Przerwanie treningu wymaga potwierdzenia.

### Guardrails

- Nie można pomijać ćwiczeń ani zmieniać liczby serii i powtórzeń podczas treningu.
- W historii pojawiają się wyłącznie ukończone treningi. Edycja lub usunięcie planu nie zmienia wcześniejszych wpisów.

## User Stories

### US-01: Przeprowadzenie kompletnego treningu psa

- **Given** jestem zalogowany i mam plan z co najmniej jednym ćwiczeniem oraz ustalonymi seriami i powtórzeniami
- **When** uruchamiam plan i zatwierdzam serie
- **Then** widzę opis ćwiczenia, numer serii i liczbę powtórzeń

#### Acceptance Criteria
- Po każdej serii automatycznie przechodzę do następnej lub kolejnego ćwiczenia. Ostatnia seria kończy trening i zapisuje datę, nazwę planu, ćwiczenia, serie i powtórzenia.

### US-02: Zarządzanie biblioteką ćwiczeń

- **Given** jestem zalogowany
- **When** dodaję ćwiczenie z nazwą i opisem
- **Then** widzę je w bibliotece

#### Acceptance Criteria
- Mogę edytować ćwiczenie i usunąć je, jeśli żaden plan go nie używa.

### US-03: Tworzenie i edycja planu

- **Given** mam ćwiczenia
- **When** tworzę nazwany plan
- **Then** mogę ustalić kolejność, serie i powtórzenia

#### Acceptance Criteria
- Mogę edytować plan i dodać to samo ćwiczenie kilka razy.

### US-04: Przerwanie treningu

- **Given** trening trwa
- **When** potwierdzam przerwanie
- **Then** trening się kończy

#### Acceptance Criteria
- Historia pozostaje bez nowego wpisu.

### US-05: Odświeżenie strony

- **Given** trening trwa
- **When** odświeżam stronę
- **Then** wracam do treningu

#### Acceptance Criteria
- Ćwiczenie i numer serii pozostają bez zmian.

### US-06: Historia po zmianie planu

- **Given** mam ukończony trening
- **When** edytuję lub usuwam plan
- **Then** nadal widzę trening w historii

#### Acceptance Criteria
- Dane z chwili treningu pozostają niezmienione.

### US-07: Usuwanie używanego ćwiczenia

- **Given** plan zawiera ćwiczenie
- **When** próbuję usunąć je z biblioteki
- **Then** strona blokuje usunięcie

#### Acceptance Criteria
- Widzę plany używające ćwiczenia.

## Functional Requirements

### Dostęp

- FR-001: Właściciel może zalogować się loginem i hasłem. Priority: must-have
  > Socrates: Rozważono lokalny dostęp bez logowania. Decyzja: wymaganie pozostaje bez zmian.
- FR-002: Właściciel może wylogować się. Priority: must-have
  > Socrates: Rozważono brak ręcznego wylogowania. Decyzja: wymaganie pozostaje bez zmian.
- FR-003: Właściciel może wrócić bez logowania w trakcie aktywnej sesji. Priority: must-have
  > Socrates: Rozważono ponowne logowanie po zamknięciu przeglądarki. Decyzja: wymaganie pozostaje bez zmian.

### Ćwiczenia

- FR-004: Właściciel może utworzyć ćwiczenie z nazwą i opisem. Priority: must-have
  > Socrates: Rozważono opcjonalny opis. Decyzja: wymaganie pozostaje bez zmian.
- FR-005: Właściciel może przeglądać listę ćwiczeń. Priority: must-have
  > Socrates: Rozważono lista ćwiczeń tylko podczas tworzenia planu. Decyzja: wymaganie pozostaje bez zmian.
- FR-006: Właściciel może edytować ćwiczenie. Priority: must-have
  > Socrates: Rozważono tworzenie od nowa zamiast edycji. Decyzja: wymaganie pozostaje bez zmian.
- FR-007: Właściciel może usunąć nieużywane ćwiczenie, a przy blokadzie zobaczyć powiązane plany. Priority: must-have
  > Socrates: Rozważono brak usuwania ćwiczeń. Decyzja: wymaganie pozostaje bez zmian.

### Plany

- FR-008: Właściciel może utworzyć nazwany plan. Priority: must-have
  > Socrates: Rozważono jeden stały plan. Decyzja: wymaganie pozostaje bez zmian.
- FR-009: Właściciel może przeglądać plany. Priority: must-have
  > Socrates: Rozważono wybór bez osobnej listy. Decyzja: wymaganie pozostaje bez zmian.
- FR-010: Właściciel może dodawać ćwiczenia do planu, także wielokrotnie to samo. Priority: must-have
  > Socrates: Rozważono jedno wystąpienie ćwiczenia w planie. Decyzja: wymaganie pozostaje bez zmian.
- FR-011: Właściciel może ustalać kolejność ćwiczeń. Priority: must-have
  > Socrates: Rozważono kolejność wyłącznie według dodawania. Decyzja: wymaganie pozostaje bez zmian.
- FR-012: Właściciel może określić liczbę serii i powtórzeń w serii dla każdego ćwiczenia. Priority: must-have
  > Socrates: Rozważono wspólne parametry dla całego planu. Decyzja: wymaganie pozostaje bez zmian.
- FR-013: Właściciel może edytować plan. Priority: must-have
  > Socrates: Rozważono nowy plan zamiast edycji. Decyzja: wymaganie pozostaje bez zmian.
- FR-014: Właściciel może usunąć plan. Priority: must-have
  > Socrates: Rozważono brak usuwania planów. Decyzja: wymaganie pozostaje bez zmian.

### Trening

- FR-015: Właściciel może wielokrotnie uruchamiać trening z planu. Priority: must-have
  > Socrates: Rozważono lista kontrolna zamiast trybu treningowego. Decyzja: wymaganie pozostaje bez zmian.
- FR-016: Właściciel może odczytać nazwę i opis ćwiczenia, numer serii i liczbę powtórzeń. Priority: must-have
  > Socrates: Rozważono sama nazwa bez opisu. Decyzja: wymaganie pozostaje bez zmian.
- FR-017: Właściciel może zatwierdzić całą serię. Priority: must-have
  > Socrates: Rozważono zatwierdzanie całego ćwiczenia. Decyzja: wymaganie pozostaje bez zmian.
- FR-018: Właściciel może po zatwierdzeniu automatycznie przejść do kolejnej serii lub ćwiczenia. Priority: must-have
  > Socrates: Rozważono ręczne przejście między ćwiczeniami. Decyzja: wymaganie pozostaje bez zmian.
- FR-019: Właściciel może przerwać trening po potwierdzeniu bez wpisu w historii. Priority: must-have
  > Socrates: Rozważono przerwanie bez potwierdzenia. Decyzja: wymaganie pozostaje bez zmian.
- FR-020: Właściciel może po odświeżeniu wrócić do bieżącego ćwiczenia i serii. Priority: must-have
  > Socrates: Rozważono utrata postępu po odświeżeniu. Decyzja: wymaganie pozostaje bez zmian.
- FR-021: Właściciel może zatwierdzeniem ostatniej serii zakończyć trening z automatycznym zapisem. Priority: must-have
  > Socrates: Rozważono ręczne zakończenie przed zapisem. Decyzja: wymaganie pozostaje bez zmian.

### Historia

- FR-022: Właściciel może przeglądać historię ukończonych treningów tylko do odczytu. Priority: must-have
  > Socrates: Rozważono tylko ostatni trening. Decyzja: wymaganie pozostaje bez zmian.
- FR-023: Właściciel może sprawdzić datę, nazwę planu, ćwiczenia, serie i powtórzenia treningu. Priority: must-have
  > Socrates: Rozważono tylko data i nazwa planu. Decyzja: wymaganie pozostaje bez zmian.
- FR-024: Właściciel może odczytać niezmienione dane treningu po edycji lub usunięciu planu. Priority: must-have
  > Socrates: Rozważono odwołanie do aktualnego planu zamiast zachowania danych historycznych. Decyzja: wymaganie pozostaje bez zmian.

## Non-Functional Requirements

- NFR-01: Strona dostosowuje się do ekranów komputerów i telefonów.
- NFR-02: Strona działa w aktualnych wersjach czterech głównych przeglądarek internetowych.
- NFR-03: Korzystanie ze strony wymaga połączenia z internetem.
- NFR-04: Historia treningów jest przechowywana bezterminowo.
- NFR-05: Interfejs jest dostępny wyłącznie po polsku.
- NFR-06: Od zatwierdzenia serii do wyświetlenia kolejnej serii lub ćwiczenia upływa mniej niż 1 sekunda.
- NFR-07: Dane są dostępne wyłącznie po uwierzytelnieniu.
- NFR-08: Odświeżenie strony zachowuje bieżące ćwiczenie i serię.

## Business Logic

Strona prowadzi właściciela przez kolejne serie i ćwiczenia zgodnie z planem i automatycznie zapisuje trening w historii wyłącznie po zatwierdzeniu wszystkich serii.

- BR-01: Jednocześnie może trwać tylko jeden trening.
- BR-02: Podczas treningu nie można edytować aktywnego planu.
- BR-03: Plan musi zawierać co najmniej jedno ćwiczenie.
- BR-04: Liczby serii i powtórzeń muszą być dodatnimi liczbami całkowitymi.
- BR-05: Nazwy ćwiczeń są unikalne w bibliotece ćwiczeń.
- BR-06: Nazwy planów są unikalne wśród planów.
- BR-07: To samo ćwiczenie może występować w planie wielokrotnie.
- BR-08: Nie można usunąć ćwiczenia używanego w planie.
- BR-09: Ćwiczenia odbywają się w kolejności ustalonej w planie.
- BR-10: Zatwierdzenie serii automatycznie prowadzi do następnej serii lub ćwiczenia, jeśli pozostały do wykonania.
- BR-11: Podczas treningu nie można pomijać ćwiczeń ani zmieniać liczby serii i powtórzeń.
- BR-12: Przerwanie treningu wymaga potwierdzenia.
- BR-13: Przerwany trening nie trafia do historii.
- BR-14: Zatwierdzenie ostatniej serii ostatniego ćwiczenia automatycznie kończy trening i zapisuje go w historii.
- BR-15: Edycja lub usunięcie planu nie zmienia historii treningów.
- BR-16: Historia treningów jest dostępna tylko do odczytu.

## Access Control

Właściciel psa korzysta z jednego konta utworzonego administracyjnie. Strona nie udostępnia publicznej rejestracji. Logowanie wymaga loginu i hasła. Adres e-mail nie jest wymagany.

Tylko zalogowany właściciel ma dostęp do danych i wszystkich funkcji treningowych. Nie ma dodatkowych ról. Strona pamięta zalogowanie przez czas aktywności sesji. Właściciel może się wylogować.

## Non-Goals

- Publiczna rejestracja i wiele kont — strona służy jednemu właścicielowi.
- Profile wielu psów — właściciel trenuje jednego psa.
- Stoper, czasomierz i odliczanie przerw — przebieg wyznaczają zatwierdzone serie.
- Statystyki, wykresy i analiza postępów — do sprawdzenia poprzednich treningów wystarczy historia.
- Generowanie planów przez AI — właściciel sam układa plan.
- Tryb offline — strona wymaga internetu.
- Natywna aplikacja mobilna — telefon obsługuje stronę w przeglądarce.
- Powiadomienia i przypomnienia — właściciel sam rozpoczyna trening.
- Udostępnianie planów — plany są prywatne.
- Zdjęcia i filmy instruktażowe — ćwiczenia mają opisy tekstowe.
- Eksport i import danych — właściciel zarządza danymi na stronie.
- Wielojęzyczność — interfejs jest wyłącznie po polsku.

## Open Questions

Brak otwartych kwestii po sesji planistycznej.

## Quality cross-check

Kontrola zakończona bez luk. Potwierdzono zasady dostępu, regułę prowadzenia treningu, kompletność notatek, limit trzech tygodni i zakres wykluczeń. Projekt powstaje od podstaw.

## Forward: technical-roadmap

NFR-02 — Strona działa w aktualnych wersjach Chrome, Edge, Firefox i Safari.
