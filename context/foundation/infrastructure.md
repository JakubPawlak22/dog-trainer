---
project: dog-trainer
researched_at: 2026-12-26
recommended_platform: Render Free
runner_up: Railway Free
context_type: mvp
tech_stack:
  language: C#
  framework: Blazor Web App / Interactive Server
  runtime: .NET 10 LTS
---

## Rekomendacja

**Wdróż DogTrainer na Render Free z PostgreSQL na Neon Free.** Render przyjmuje kontener ASP.NET Core, utrzymuje WebSocket przez czas życia instancji, pozwala wybrać Frankfurt i oferuje 750 godzin pracy bezpłatnych instancji na obszar roboczy. Przy jednym użytkowniku, jednej instancji i ruchu mieszczącym się w limitach daje to przewidywalniejszą ścieżkę do 0 zł miesięcznie niż budżet rozliczany według zasobów. Użytkownik zaakceptował tę opcję po omówieniu restartów, wybudzania i wycofywania wdrożeń. [Render Free](https://render.com/docs/free) · [WebSockety](https://render.com/docs/websocket) · [Regiony](https://render.com/docs/regions) · [Neon Free](https://neon.com/docs/introduction/plans)

Wywiad potwierdził długotrwałe połączenia, budżet 0 zł miesięcznie, brak preferencji wynikającej z doświadczenia, jeden region i akceptację zewnętrznej bazy. PRD dotyczy jednego właściciela, trwałej historii i czasu poniżej sekundy od zatwierdzenia serii do wyświetlenia kolejnej. Pomiar tej ostatniej wartości obejmuje zapis do PostgreSQL i aktualizację interfejsu. Czas pierwszego wejścia po uśpieniu mierzymy osobno.

## Porównanie platform

Pass = 2, Partial = 1, Fail = 0. Wagi kolejno 3, 3, 2, 3 i 1. Korekta dopasowania uwzględnia przewidywalność kosztu 0 zł, dostępność pojedynczego regionu blisko bazy i dojrzałość ścieżki dla tego stosu. Wynik narzędziowy nie zastępuje wymogu utrzymania procesu ASP.NET Core przyjmującego połączenia Interactive Server.

| Platforma | CLI | Zarządzana | Dokumentacja dla agentów | API wdrożeniowe | MCP / integracja | Suma | Korekta | Wynik i kwalifikacja |
|---|---|---|---|---|---|---:|---:|---|
| Render | Pass | Pass | Pass | Pass | Pass | 24 | +4 | 28, miejsce 1 |
| Railway | Pass | Pass | Pass | Pass | Pass | 24 | +2 | 26, miejsce 2 |
| Fly.io | Pass | Pass | Pass | Pass | Partial | 23 | −1 | 22, miejsce 3 |
| Cloudflare Workers + Pages | Pass | Pass | Pass | Pass | Pass | 24 | −8 | 16, tylko przez dodatkowe płatne Containers |
| Vercel | Pass | Pass | Pass | Pass | Partial | 23 | 0 | Poza listą, kontener HTTP działa jako funkcja z limitem czasu |
| Netlify | Partial | Pass | Pass | Pass | Pass | 21 | 0 | Poza listą, serwer Node.js nie uruchamia ASP.NET Core |

- **Render.** Wdrożenie przez `render deploys create`, logi przez `render logs`, rollback przez REST API v1. Dokumentacja ma wersje Markdown i oficjalny MCP z narzędziami odczytu logów. Web Service Docker obsługuje TLS i WebSocket. Dostępne są zarządzane Postgres i Key Value. Darmowy Postgres wygasa po 30 dniach, więc historia trafia na Neon. Przy 10–100 tys. żądań koszt aplikacji może wynosić 0 USD, jeśli godziny, transfer i minuty budowy mieszczą się w limitach. Ten przedział opisuje scenariusz porównawczy, a nie prognozę ruchu DogTrainer. [CLI](https://render.com/docs/cli) · [API](https://render.com/docs/api) · [MCP](https://render.com/docs/mcp-server) · [Cennik](https://render.com/pricing)
- **Railway.** Kontener Docker akceptuje długotrwałe połączenia, a Free usypia usługę po około 5–10 minutach bez ruchu wychodzącego. Darmowy limit 5 USD miesięcznie zatrzymuje usługę po wyczerpaniu. Wybór regionu wymaga Hobby od 5 USD. `railway up`, `railway logs` i publiczne GraphQL zapewniają obsługę skryptową, a poprzednie wdrożenie można przywrócić z historii deploymentów. Dokumentacja jest dostępna dla agentów, a oficjalny MCP działa przez OAuth lub CLI od 5.44.0. Dostępne są bazy z szablonów i bucket. Przy 10–100 tys. żądań koszt w Free wynosi 0 USD, lecz czas działania, RAM, CPU i transfer decydują, czy usługa przetrwa do końca cyklu. [Free](https://docs.railway.com/pricing/free-plan) · [CLI](https://docs.railway.com/cli) · [API](https://docs.railway.com/integrations/api) · [MCP](https://docs.railway.com/ai/mcp-server)
- **Fly.io.** Fly Machines uruchamiają obraz OCI i utrzymują proces HTTP z WebSocketami. `fly deploy` wdraża, `fly logs` czyta logi, a rollback polega na ponownym wdrożeniu obrazu wskazanego przez `fly releases --image` z konfiguracją odpowiedniej wersji. Dokumentacja jest dostępna w repozytorium i do odczytu przez agentów. Oficjalny szeroki MCP opisano jako beta. Frankfurt jest jednym z regionów dostępnych dla nowych aplikacji i Managed Postgres. Przy 10–100 tys. żądań koszt zależy od czasu pracy maszyny i transferu. Cennik pokazuje przykład 512 MB za około 4,39 USD miesięcznie przed opłatami dodatkowymi oraz bezpłatny limit 5 USD z wymaganiem karty i przejściem na rozliczanie po przekroczeniu. Przed zmianą platformy należy potwierdzić taryfę konkretnego regionu i konta. [Cennik](https://fly.io/pricing/) · [Regiony](https://docs.fly.io/reference/regions) · [CLI](https://fly.io/docs/flyctl/) · [MCP beta](https://fly.io/changelog/new-fly-mcp/)
- **Cloudflare Workers + Pages.** Workers i Pages nie uruchamiają serwera ASP.NET Core. Dodatkowy produkt Containers pozwala uruchomić obraz .NET pod kontrolą Workera i Durable Object. Wprowadza osobny cykl życia instancji i płatny plan od 5 USD plus zużycie. Przy 10–100 tys. żądań to co najmniej 5 USD za wariant z kontenerem, zależnie od czasu pracy, pamięci i CPU. Wrangler wdraża, odczytuje logi i cofa wersje Workerów, a cofnięcie aplikacji wymaga sprawdzenia wersji obrazu i stanu Durable Object. Platforma ma dokumentację tekstową, oficjalne MCP, R2, D1 i Queues. D1 nie zastępuje PostgreSQL. Snapshoty kontenerów są w publicznej becie. [Containers](https://developers.cloudflare.com/containers/) · [Cennik](https://developers.cloudflare.com/containers/platform/pricing/) · [Wrangler](https://developers.cloudflare.com/workers/wrangler/commands/) · [MCP](https://developers.cloudflare.com/agents/model-context-protocol/)
- **Vercel.** Fluid Compute obsługuje WebSockety, a funkcje obrazów OCI mogą uruchamiać HTTP z kontenera w becie. Nadal obowiązują limity czasu funkcji, a Daemons nie przyjmują połączeń HTTP. Hobby ma limit funkcji 300 sekund. Darmowemu Hobby nie przypisano kosztu DogTrainer przy 10–100 tys. żądań, bo nie spełnia wymagań dla sesji. `vercel --prod`, `vercel logs runtime` i `vercel rollback` dają skryptową obsługę, z ograniczeniem rollbacku do poprzedniego wdrożenia w Hobby. Dostępne są Markdown, oficjalna integracja MCP oceniona ostrożnie i Blob oraz PostgreSQL z Marketplace. [Runtime](https://vercel.com/docs/functions/runtimes) · [Docker i Daemons](https://vercel.com/kb/guide/docker-on-vercel-vs-render) · [Hobby](https://vercel.com/docs/plans/hobby) · [CLI](https://vercel.com/docs/cli) · [MCP](https://vercel.com/docs/mcp/vercel-mcp)
- **Netlify.** Netlify Server utrzymuje WebSockety w serwerze Node.js i może usypiać instancje. Nie zapewnia runtime’u ASP.NET Core. Darmowy plan zatrzymuje projekty po zużyciu kredytów. Brak użytecznej estymacji przy 10–100 tys. żądań dla DogTrainer. `netlify deploy --prod` wdraża, poprzedni deploy można ponownie opublikować w panelu lub przez API, a logi serwera są dostępne w panelu. Ocena CLI jest częściowa przez słabiej potwierdzoną obsługę pełnej diagnostyki tego runtime’u z terminala. Dokumentacja dla agentów i oficjalny MCP są dostępne. Dostępne są Netlify Database i Blobs. [Server](https://docs.netlify.com/build/server/) · [Cykl życia](https://docs.netlify.com/build/server/lifecycle/) · [CLI i MCP](https://docs.netlify.com/build/build-with-ai/agent-setup-guides/set-up-codex-for-netlify/) · [API](https://docs.netlify.com/api/get-started/)

Informacje regionalne i statusy funkcji sprawdzono 26 grudnia 2026 r. Wątki społeczności z 2025 r. wskazują różnice w nakładzie na obsługę i przewidywalności kosztów. Limity i możliwości ustalono z dokumentacji dostawców. [Porównanie społeczności](https://www.reddit.com/r/rails/comments/1l8ixz9)

### Krótka lista

1. **Render Free + Neon Free.** Jeden kontener w wybranym regionie, czytelny limit godzin i prosty deploy z Git. Wybudzanie po bezczynności należy zaakceptować w MVP i zmierzyć osobno od opóźnienia zatwierdzania serii.
2. **Railway Free + Neon Free.** Wygodna alternatywa z kontenerem, CLI i MCP. Jej przydatność zależy od regionu przydzielonego w Free i rzeczywistego zużycia miesięcznego limitu.
3. **Fly.io + Neon Free.** Większa kontrola nad cyklem życia procesu oraz wybór Frankfurtu. Przejście na płatne rozliczanie po przekroczeniu limitu osłabia dopasowanie do twardego budżetu.

## Weryfikacja rekomendacji Render Free

### Adwokat diabła

1. Otwarte połączenie bez wiadomości przychodzących nie gwarantuje aktywności instancji. Po uśpieniu przywrócenie działania Render może zająć około minuty.
2. Wdrożenie lub restart kończy połączenia przypięte do starej instancji. Przy utracie odpowiedzi po zapisie ponowiona akcja może zatwierdzić kolejną serię, jeśli żądanie nie jest powiązane z konkretną serią.
3. Klucze Data Protection zapisane lokalnie znikają z instancją. Zalogowany użytkownik może stracić możliwość odczytania swojego ciasteczka sesyjnego.
4. Podglądy konkurują o godziny i budowanie z główną instancją. Baza na Neon ma własne limity i własny cykl usypiania.

### Pre-mortem

Po sześciu miesiącach właściciel wraca do treningu na telefonie po dłuższej przerwie. Karta pokazuje poprzednią serię, chociaż połączenie SignalR zostało zerwane. Po odświeżeniu Render budzi aplikację, po czym pierwsze zapytanie czeka na Neon. Gdy aplikacja wreszcie odpowiada, ciasteczko sesyjne jest nieczytelne, ponieważ ostatni restart usunął klucze z lokalnego dysku. Właściciel loguje się ponownie i zatwierdza serię. Zapis dochodzi do bazy, lecz telefon gubi połączenie przed odebraniem wyniku. Ponowienie operacji przesuwa trening o następną serię. Przy ostatnim ćwiczeniu historia zawiera wynik, którego właściciel nie rozpoznaje.

Próba naprawy przez cofnięcie wdrożenia też się wydłuża. Artefakt poprzedniej wersji wygasł, więc trzeba zbudować znany dobry commit. Po odbudowie stara wersja nie działa z kolumnami zmienionymi przez ostatnią migrację. Środowisko testowe wcześniej wskazywało na tę samą bazę, więc trudno rozpoznać, które rekordy pochodzą z treningu, a które z testów. Właściciel traci zaufanie do historii i wraca do notatek. Tę sekwencję przerwałyby test wznowienia na telefonie po restarcie i rozłączeniu w trakcie zapisu, osobna baza testowa oraz próba odzyskania wcześniejszej wersji ze sprawdzonym schematem.

### Mniej oczywiste ryzyka

- Render oczekuje domyślnie portu 10000, a obrazy ASP.NET Core od .NET 8 domyślnie ustawiają 8080. Produkcyjny kontener musi uzgodnić port nasłuchu z Render. Konfiguracja HTTPS za proxy wymaga również sprawdzenia schematu przekazywanego przez zaufane proxy. [Render Web Services](https://render.com/docs/web-services) · [Port kontenera ASP.NET Core](https://learn.microsoft.com/dotnet/core/compatibility/containers/8.0/aspnet-port)
- Rollback może przywrócić historyczne zmienne i pliki sekretów usługi. Jeśli hasło zostało już unieważnione, powrót do działającej wersji może wymagać ponownego wdrożenia z aktualnym sekretem. [Rollback Render](https://render.com/docs/rollbacks)
- Render i Neon usypiają się niezależnie. Nawet przy działającym Render pierwsze użycie bazy po przerwie może zwiększyć opóźnienie. [Render Free](https://render.com/docs/free) · [Plany Neon](https://neon.com/docs/introduction/plans)
- PR Preview może odziedziczyć zmienne środowiskowe. Zmiana konfiguracji dopiero po uruchomieniu podglądu nie cofnie operacji, które zdążyły użyć produkcyjnej bazy. [Service Previews](https://render.com/docs/service-previews)

## Obsługa wdrożenia

- **Podglądy.** Domyślnie używaj lokalnego środowiska. Gdy potrzebny jest adres HTTPS, uruchom krótkotrwałą usługę testową z zaufanej gałęzi we własnym repozytorium, z osobną bazą, kluczami i kontem. Dla natywnych PR Preview Render udostępnia tymczasowy adres `onrender.com`. Włącz tę funkcję wyłącznie dla usługi bazowej z danymi testowymi, wymagaj logowania do aplikacji i ogranicz procedurę do zaufanych PR we własnym repozytorium. Zamknij podgląd po weryfikacji. [Service Previews](https://render.com/docs/service-previews)
- **Sekrety.** Właściciel ustawia dane połączenia w Environment na Render. Podczas rotacji tworzy nowe dane logowania w Neon, wdraża i sprawdza połączenie, a następnie unieważnia stary dostęp. Dostęp do ustawień środowiska ogranicza do właściciela. Klucze Data Protection powinny przetrwać wymianę kontenera, np. w osobnym magazynie kluczy w PostgreSQL przez dostawcę EF Core 10 z ochroną kluczy w spoczynku i osobną konfiguracją dla testów. [Sekrety Render](https://render.com/docs/configure-environment-variables) · [Data Protection w .NET 10](https://learn.microsoft.com/uk-ua/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0)
- **Rollback.** W panelu Render wybierz Deploys → poprzednie działające wdrożenie → Rollback. Wariant skryptowy to `POST /v1/services/{serviceId}/rollback` z identyfikatorem wdrożenia i oddzielnym wstrzymaniem auto-deploy. Rollback używa zachowanego artefaktu i pomija budowanie, a czas do stanu `live` trzeba zmierzyć podczas próby. Po wygaśnięciu artefaktu wdróż znany dobry commit. Przed przywróceniem sprawdź wersję schematu Neon i aktualność sekretów. [Rollback](https://render.com/docs/rollbacks) · [Endpoint](https://api-docs.render.com/reference/rollback-deploy)
- **Zatwierdzanie.** Właściciel zatwierdza PR do `main`, które uruchamia automatyczne wdrożenie po przejściu wymaganych kontroli. Osobno zatwierdza ręczny deploy produkcyjny, rollback, rotację i destrukcyjne migracje. Agent może lokalnie uruchamiać build i testy oraz diagnozować stan wdrożenia z dostępem tylko do odczytu.
- **Logi.** Logi procesu odczytuj przez `render logs --resources <service-id>` lub narzędzie odczytu logów Render MCP. Logi konkretnej budowy są w Deploys po wybraniu wdrożenia. Sprawdź rzeczywiste uprawnienia nadanego tokenu przed udostępnieniem go agentowi. W razie braku odpowiednio zawężonego dostępu właściciel przekazuje oczyszczony fragment logu. [CLI](https://render.com/docs/cli) · [Logi](https://render.com/docs/logging) · [Zakres kluczy](https://render.com/articles/what-a-read-only-render-api-key-can-still-see)

## Rejestr ryzyk

| Ryzyko | Źródło | Prawdopodobieństwo | Wpływ | Ograniczenie |
|---|---|---|---|---|
| Wybudzanie Render po bezczynności | Adwokat diabła | Wysokie | Średni | Zmierzyć pierwsze wejście po uśpieniu. Rozpoczynać trening po uzyskaniu gotowości aplikacji. |
| Utrata połączenia podczas zatwierdzenia | Pre-mortem | Średnie | Wysoki | Zapisywać każdą serię w bazie, wiązać operację z identyfikatorem treningu i serii, odtwarzać stan z bazy i sprawdzać ponowienie po utracie odpowiedzi. |
| Utrata sesji logowania po restarcie | Adwokat diabła | Wysokie | Wysoki | Trwale przechowywać klucze Data Protection i przetestować sesję po wymianie instancji. |
| Wybudzanie Neon lub opóźnienie między usługami | Mniej oczywiste ryzyka | Średnie | Wysoki | Wybrać możliwie bliskie regiony, zmierzyć odpowiedź po bezczynności bazy oraz pełną akcję na telefonie. |
| Zgodność portu i HTTPS za proxy | Mniej oczywiste ryzyka | Średnie | Wysoki | Uzgodnić port, zweryfikować gotowość HTTP, przekazany schemat HTTPS i odpowiedź 101 przy negocjacji WebSocket. |
| Podgląd używa danych produkcyjnych | Mniej oczywiste ryzyka | Średnie | Wysoki | Założyć bazę i konto testowe przed pierwszym startem jakiegokolwiek podglądu. |
| Utrata bezpłatnego limitu lub naliczenie opłat | Adwokat diabła | Średnie | Wysoki | Monitorować godziny, transfer, minuty budowy i limity Neon. Sprawdzić ustawienia wydatków dostępne na koncie przed pierwszym deployem i unikać równoległych podglądów. |
| Wygasły artefakt, stary sekret lub niezgodna migracja | Pre-mortem i mniej oczywiste ryzyka | Średnie | Wysoki | Zapisać dobry SHA, przećwiczyć rollback i odbudowę artefaktu. Utrzymać zgodność schematu z poprzednią wersją w okresie wdrożenia. |
| Utrata długoterminowej historii | Badanie | Niskie | Wysoki | Ustalić kopie poza krótkim oknem odtwarzania Neon Free i przećwiczyć odtworzenie testowej bazy. |
| Railway Free przydzieli odległy region | Badanie | Średnie | Średni | Przed migracją sprawdzić przydzielony region oraz opóźnienie do Neon i przeglądarki. |
| Fly.io przejdzie na płatne rozliczanie, a MCP pozostaje beta | Badanie, 2026-12-26 | Średnie | Wysoki | Przed użyciem potwierdzić koszty, zasady przekroczeń i region. Do obsługi awarii przygotować flyctl. |
| Vercel Container HTTP i snapshoty Cloudflare są w becie | Badanie, 2026-12-26 | Średnie | Średni | Przy ponownej ocenie potwierdzić status funkcji i sprawdzić długą sesję oraz wymianę instancji w prototypie. |

## Pierwsze kroki

1. Zbuduj lokalnie bieżący projekt poleceniem `dotnet build DogTrainer.csproj` i sprawdź publikację `dotnet publish DogTrainer.csproj -c Release` z SDK .NET 10. Projekt ma ustawiony `net10.0` i rejestruje Interactive Server. W chwili badania konfiguracja Identity, EF Core i Neon jest planem.
2. Załóż Neon Free blisko wybranego regionu Render i przygotuj oddzielną bazę testową. Przygotuj migracje EF Core/Npgsql zgodne z .NET 10, trwały stan treningu i magazyn Data Protection. Sprawdź działanie przy ponowieniu zapisu.
3. Po przygotowaniu kontenera .NET 10 utwórz Render Web Service z runtime Docker, Free compute i regionem Frankfurt. Uzgodnij port, np. ustawiając `ASPNETCORE_HTTP_PORTS=10000` przy domyślnym `PORT=10000` Render. Ustaw sekrety i sprawdź, czy wdrożenie przechodzi kontrolę gotowości. [Render Web Services](https://render.com/docs/web-services) · [Microsoft .NET Containers](https://learn.microsoft.com/en-gb/dotnet/core/containers/publish-configuration)
4. Przejdź cały trening na telefonie i komputerze po HTTPS. Sprawdź WebSocket, odświeżenie, utratę sieci po zatwierdzeniu, ponowienie, restart i historię. Zmierz pierwsze wejście po uśpieniu oraz zatwierdzenie serii w aktywnej sesji z ciepłą i uśpioną bazą względem progu 1 sekundy.
5. Przećwicz wycofanie wersji i odtworzenie testowej bazy. Sprawdź stan `live`, działanie logowania, wcześniejszą historię i bieżące zużycie bezpłatnych limitów.

## Poza zakresem

Konfiguracja Dockerfile, implementacja potoku CI/CD, uruchomienie usług oraz architektura wieloregionowa i HA pozostają poza zakresem decyzji.
