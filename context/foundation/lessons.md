# Lessons Learned

> Append-only register of recurring rules and patterns. Re-read at start by /10x-frame, /10x-research, /10x-plan, /10x-plan-review, /10x-implement, /10x-impl-review.

## Oznaczaj dane testowe na współdzielonej bazie

- **Context**: Testy integracyjne i ręczne na współdzielonej
  bazie Neon.
- **Problem**: Brak jednoznacznego oznaczenia danych testowych
  stwarza ryzyko usunięcia właściwych danych właściciela.
- **Rule**: Stosuj prefiks `[TEST-SXX-YYYYMMDD-NN] `, gdzie
  SXX oznacza scenariusz z roadmapy, YYYYMMDD datę próby,
  a NN kolejny dwucyfrowy numer próby. Przed rozpoczęciem
  sprawdź unikalność prefiksu. Używaj tego samego prefiksu
  w ramach jednej próby i uwzględniaj go w limitach długości
  pól. Zapisuj prefiks oraz identyfikatory utworzonych rekordów
  w change.md. Usuwaj rekordy wyłącznie po potwierdzeniu ich
  pochodzenia i uzyskaniu zgody właściciela.
- **Applies to**: plan, plan-review, implement, impl-review
