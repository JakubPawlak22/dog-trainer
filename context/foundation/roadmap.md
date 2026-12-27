---
project: "Strona internetowa do treningu psa"
version: 1
status: draft
created: 2026-12-27
updated: 2026-12-27
prd_version: 1
main_goal: speed
top_blocker: time
milestone_id: usable-dog-training
milestone_seq: 1
milestone_status: open
---

# Roadmap: DogTrainer

## Milestone

**M-1 — Prywatny trening psa od planu do historii** · Status: open

- **Intent:** Właściciel układa własny plan, prowadzi trening na telefonie lub komputerze, a po zakończeniu odczytuje wykonane serie i powtórzenia. Kolejność minimalizuje drogę do wydania przy pracy po godzinach.
- **Source materials:** [PRD v1](prd.md), [stos technologiczny](tech-stack.md), [infrastruktura](infrastructure.md), [plan wdrożenia](../changes/deployment/deployment-plan.md) i stan repozytorium.
- **Done when:** Każdy wycinek ma status `done`, a właściciel przechodzi pełny trening na wdrożonej aplikacji.
- **Scope anchors:** FR-001–FR-024, US-01–US-07, NFR-01–NFR-08.

## Vision recap

Właściciel psa zapisuje ćwiczenia w notatkach elektronicznych. Prywatna strona internetowa połączy bibliotekę nazw i opisów ćwiczeń z planami wielokrotnego użytku, prowadzeniem przez kolejne serie i ćwiczenia oraz historią wykonanych treningów.

## North star

Pierwszy scenariusz do sprawdzenia od początku do końca to **S-02 — zapisać plan z własnych ćwiczeń**. Właściciel może od razu sprawdzić, czy da się przełożyć jego notatki na powtarzalny plan z kolejnością, seriami i powtórzeniami.

## At a glance

| ID | Change ID | Outcome (user can …) | Prerequisites | PRD refs | Status |
| --- | --- | --- | --- | --- | --- |
| S-01 | first-exercise | Właściciel może dodać ćwiczenie z nazwą i opisem oraz zobaczyć je w prywatnej bibliotece. | — | FR-001, FR-002, FR-003, FR-004, FR-005, US-02, NFR-07 | done |
| S-02 | first-training-plan | Właściciel może zapisać nazwany plan z własnych ćwiczeń w ustalonej kolejności, z liczbą serii i powtórzeń, i otworzyć go z listy planów. | S-01 | FR-008, FR-009, FR-010, FR-011, FR-012, US-03 | proposed |
| S-03 | complete-guided-workout | Właściciel może wielokrotnie uruchomić trening z planu, zobaczyć opis ćwiczenia, numer serii i liczbę powtórzeń oraz zatwierdzać całe serie aż do automatycznego zakończenia i zapisu wyniku. | S-02 | FR-015, FR-016, FR-017, FR-018, FR-021, US-01, NFR-01, NFR-02, NFR-03, NFR-05, NFR-06 | proposed |
| S-04 | read-workout-history | Właściciel może odczytać z historii ukończonego treningu datę, nazwę planu, ćwiczenia, serie i powtórzenia. | S-03 | FR-022, FR-023, FR-024, US-06, NFR-04 | proposed |
| S-05 | resume-workout | Właściciel może odświeżyć stronę i kontynuować od bieżącego ćwiczenia i serii. | S-03 | FR-020, US-05, NFR-08 | proposed |
| S-06 | cancel-workout | Właściciel może potwierdzić przerwanie treningu i zakończyć go bez wpisu w historii. | S-04 | FR-019, US-04 | proposed |
| S-07 | edit-training-plan | Właściciel może zmienić zapisany plan, zachowując dane wcześniejszych treningów. Podczas aktywnego treningu jego plan jest zablokowany do edycji. | S-04 | FR-013, FR-024, US-03, US-06 | proposed |
| S-08 | delete-training-plan | Właściciel może usunąć plan i nadal odczytać wcześniejsze treningi z tego planu w historii. | S-04 | FR-014, FR-024, US-06 | proposed |
| S-09 | edit-library-exercise | Właściciel może zmienić nazwę i opis zapisanego ćwiczenia. | S-01 | FR-006, US-02 | proposed |
| S-10 | delete-library-exercise | Właściciel może usunąć nieużywane ćwiczenie, a przy blokadzie zobaczyć plany, które go używają. | S-02 | FR-007, US-02, US-07 | proposed |

## Baseline

Stan repozytorium potwierdzony przez właściciela.

- **Frontend:** present — interaktywny szkielet aplikacji i strony konta.
- **Backend / API:** present — potok HTTP i operacje logowania i wylogowania.
- **Data:** partial — połączenie z bazą i migracja konta są sprawdzone. Dane ćwiczeń, planów i treningów powstaną w korzystających z nich wycinkach.
- **Auth:** present — konto właściciela, sesja oraz ochrona strony konta sprawdzone lokalnie i na wdrożeniu.
- **Deploy / infra:** partial — automatyczne wdrożenie po zmianach w `main` jest sprawdzone. Repozytorium nie zawiera jeszcze workflow testów.
- **Observability:** partial — dostępne są logi aplikacji, a pomiar przejścia między seriami należy do odbioru S-03.

## Foundations

Istniejąca baza, sesja właściciela i ścieżka wdrożenia wystarczają do rozpoczęcia S-01. Model danych i weryfikacja rosną wraz z używającymi ich funkcjami. Priorytetem jest poprawny zapis stanu treningu i trwałe dane historyczne.

## Slices

### S-01: Dodać pierwsze ćwiczenie

- **Outcome:** Właściciel może dodać ćwiczenie z nazwą i opisem oraz zobaczyć je w prywatnej bibliotece.
- **Change ID:** first-exercise
- **PRD refs:** FR-001, FR-002, FR-003, FR-004, FR-005, US-02, NFR-07
- **Prerequisites:** —
- **Parallel with:** —
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Sprawdzić istniejącą sesję oraz ochronę nowej funkcji. Unikalność nazw według BR-05.
- **Status:** done

### S-02: Zapisać pierwszy plan

- **Outcome:** Właściciel może zapisać nazwany plan z własnych ćwiczeń w ustalonej kolejności, z liczbą serii i powtórzeń, i otworzyć go z listy planów.
- **Change ID:** first-training-plan
- **PRD refs:** FR-008, FR-009, FR-010, FR-011, FR-012, US-03
- **Prerequisites:** S-01
- **Parallel with:** S-09
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Uwzględnić powtórne wystąpienia ćwiczenia, unikalną nazwę i dodatnie wartości zgodnie z BR-03–BR-07.
- **Status:** proposed

### S-03: Ukończyć prowadzony trening

- **Outcome:** Właściciel może wielokrotnie uruchomić trening z planu, zobaczyć opis ćwiczenia, numer serii i liczbę powtórzeń oraz zatwierdzać całe serie aż do automatycznego zakończenia i zapisu wyniku.
- **Change ID:** complete-guided-workout
- **PRD refs:** FR-015, FR-016, FR-017, FR-018, FR-021, US-01, NFR-01, NFR-02, NFR-03, NFR-05, NFR-06
- **Prerequisites:** S-02
- **Parallel with:** S-10
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Sprawdzić BR-01, BR-09–BR-11 i BR-14 oraz odporność zapisu na ponowienie zatwierdzenia. Na wdrożeniu zmierzyć przejście między seriami poniżej sekundy. Sprawdzić polski interfejs na telefonie i komputerze w Chrome, Edge, Firefox i Safari.
- **Status:** proposed

### S-04: Odczytać historię treningów

- **Outcome:** Właściciel może odczytać z historii ukończonego treningu datę, nazwę planu, ćwiczenia, serie i powtórzenia.
- **Change ID:** read-workout-history
- **PRD refs:** FR-022, FR-023, FR-024, US-06, NFR-04
- **Prerequisites:** S-03
- **Parallel with:** S-05
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Odczytywać dane z chwili treningu i sprawdzić dostęp do historii po restarcie wdrożonej aplikacji.
- **Status:** proposed

### S-05: Wrócić do treningu po odświeżeniu

- **Outcome:** Właściciel może odświeżyć stronę i kontynuować od bieżącego ćwiczenia i serii.
- **Change ID:** resume-workout
- **PRD refs:** FR-020, US-05, NFR-08
- **Prerequisites:** S-03
- **Parallel with:** S-04
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Odtwarzać stan po ostatnim skutecznym zatwierdzeniu, także gdy po zapisie zniknęło połączenie.
- **Status:** proposed

### S-06: Przerwać trwający trening

- **Outcome:** Właściciel może potwierdzić przerwanie treningu i zakończyć go bez wpisu w historii.
- **Change ID:** cancel-workout
- **PRD refs:** FR-019, US-04
- **Prerequisites:** S-04
- **Parallel with:** S-07, S-08
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Sprawdzić, że anulowanie potwierdzenia pozwala trenować dalej, a potwierdzenie przerwania nie zapisuje wyniku.
- **Status:** proposed

### S-07: Edytować zapisany plan

- **Outcome:** Właściciel może zmienić zapisany plan, zachowując dane wcześniejszych treningów. Podczas aktywnego treningu jego plan jest zablokowany do edycji.
- **Change ID:** edit-training-plan
- **PRD refs:** FR-013, FR-024, US-03, US-06
- **Prerequisites:** S-04
- **Parallel with:** S-06, S-08
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Sprawdzić BR-02 i BR-15, porównując zapis treningu przed edycją i po niej.
- **Status:** proposed

### S-08: Usunąć zapisany plan

- **Outcome:** Właściciel może usunąć plan i nadal odczytać wcześniejsze treningi z tego planu w historii.
- **Change ID:** delete-training-plan
- **PRD refs:** FR-014, FR-024, US-06
- **Prerequisites:** S-04
- **Parallel with:** S-06, S-07
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Sprawdzić BR-15 po usunięciu planu użytego w ukończonym treningu.
- **Status:** proposed

### S-09: Edytować ćwiczenie w bibliotece

- **Outcome:** Właściciel może zmienić nazwę i opis zapisanego ćwiczenia.
- **Change ID:** edit-library-exercise
- **PRD refs:** FR-006, US-02
- **Prerequisites:** S-01
- **Parallel with:** S-02
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Zachować unikalność nazw i sprawdzić, że ćwiczenie nadal jest dostępne w bibliotece.
- **Status:** proposed

### S-10: Usunąć nieużywane ćwiczenie

- **Outcome:** Właściciel może usunąć nieużywane ćwiczenie, a przy blokadzie zobaczyć plany, które go używają.
- **Change ID:** delete-library-exercise
- **PRD refs:** FR-007, US-02, US-07
- **Prerequisites:** S-02
- **Parallel with:** S-03
- **Blockers:** —
- **Unknowns:** —
- **Risk:** Sprawdzić blokadę według BR-08 także wtedy, gdy ćwiczenie występuje w jednym planie wielokrotnie.
- **Status:** proposed

## Backlog Handoff

| Roadmap ID | Change ID | Suggested issue title | Ready for `/10x-plan` | Notes |
| --- | --- | --- | --- | --- |
| S-01 | first-exercise | Dodać pierwsze ćwiczenie | yes | `/10x-plan first-exercise` |
| S-02 | first-training-plan | Zapisać pierwszy plan | no | Po S-01 |
| S-03 | complete-guided-workout | Ukończyć prowadzony trening | no | Po S-02 |
| S-04 | read-workout-history | Odczytać historię treningów | no | Po S-03 |
| S-05 | resume-workout | Wrócić do treningu po odświeżeniu | no | Po S-03 |
| S-06 | cancel-workout | Przerwać trwający trening | no | Po S-04 |
| S-07 | edit-training-plan | Edytować zapisany plan | no | Po S-04 |
| S-08 | delete-training-plan | Usunąć zapisany plan | no | Po S-04 |
| S-09 | edit-library-exercise | Edytować ćwiczenie w bibliotece | no | Po S-01 |
| S-10 | delete-library-exercise | Usunąć nieużywane ćwiczenie | no | Po S-02 |

## Open Roadmap Questions

Brak otwartych kwestii po sesji planistycznej.

## Parked

- **Publiczna rejestracja i wiele kont** — MVP obsługuje jednego właściciela.
- **Profile wielu psów** — MVP obsługuje trening jednego psa.
- **Stoper, czasomierz i odliczanie przerw** — przebieg wyznacza zatwierdzanie serii.
- **Statystyki, wykresy i analiza postępów** — do odczytu wykonanych treningów wystarcza historia.
- **Generowanie planów przez AI** — właściciel sam układa plan.
- **Tryb offline** — korzystanie ze strony wymaga internetu.
- **Natywna aplikacja mobilna** — właściciel korzysta z przeglądarki telefonu.
- **Powiadomienia i przypomnienia** — właściciel sam uruchamia trening.
- **Udostępnianie planów** — plany są prywatne.
- **Zdjęcia i filmy instruktażowe** — wystarczają opisy tekstowe.
- **Eksport i import danych** — właściciel zarządza danymi na stronie.
- **Wielojęzyczność** — interfejs jest po polsku.

## Milestone History

## Done

- **S-01: Właściciel może dodać ćwiczenie z nazwą i opisem oraz zobaczyć je w prywatnej bibliotece.** — Archived 2026-12-27 → `context/archive/2026-12-27-first-exercise/`. Lesson: —.
