---
change_id: first-exercise
title: Dodać pierwsze ćwiczenie
status: archived
created: 2026-12-27
updated: 2026-12-27
archived_at: 2026-12-27T21:51:06Z
---

## Notes

S-01 z planu [roadmap.md](../../foundation/roadmap.md#s-01-dodać-pierwsze-ćwiczenie)

## Weryfikacja fazy 1

Właściciel potwierdził, że po zastosowaniu migracji
AddExercises pomyślnie zalogował się na to samo konto,
które istniało przed migracją. Kryterium 1.4 spełnione.

## Weryfikacja fazy 2

27.12.2026 — Kompilacja bez błędów i ostrzeżeń. Lokalnie po HTTPS anonimowe GET i POST na `/exercises` zwróciły HTTP 302 do `/login?ReturnUrl=%2Fexercises`. Próby bez logowania nie utworzyły rekordów testowych.

Właściciel potwierdził pomyślne przejście prób 2.2–2.8 w Operze GX. Sprawdził zapis i odświeżanie listy, walidację, równoczesne zgłoszenia, ochronę dostępu i CSRF, układ strony oraz porównywanie nazw.

Próby wykonano bez prefiksu. W tabeli `Exercises` nazwy z planu mają ID 1 (`Siad`), 3 (`Łapa`), 5 (`Lapa`), 6 (`Wróć`), 8 (`Daj łapę`) i 9 (`Daj  łapę`). Dopasowanie po nazwie nie przesądza o pochodzeniu wpisów. Rekordy pozostawiono w bazie. Usunięcie wymaga potwierdzenia ID, nazw i terminu przez właściciela.
