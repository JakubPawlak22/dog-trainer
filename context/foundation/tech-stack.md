---
starter_id: custom
custom_starter:
  name: Blazor Web App
  docs_url: https://learn.microsoft.com/en-us/aspnet/core/blazor/tooling?view=aspnetcore-10.0
package_manager: dotnet
project_name: dog-trainer
hints:
  language_family: dotnet
  team_size: solo
  deployment_target: render
  ci_provider: github-actions
  ci_default_flow: auto-deploy-on-merge
  bootstrapper_confidence: best-effort
  path_taken: custom
  quality_override: false
  self_check_answers:
    typed: true
    from_official_starter: true
    conventions: true
    docs_current: true
    can_judge_agent: false
  has_auth: true
  has_payments: false
  has_realtime: false
  has_ai: false
  has_background_jobs: false
---

## Why this stack

Blazor Web App na .NET 10 LTS pozwala wykorzystać doświadczenie w C# przy tworzeniu logiki i interfejsu. Oficjalny szablon Microsoftu wymaga indywidualnej weryfikacji, ponieważ Blazor nie ma dedykowanej karty startera. Modularny monolit z podziałem na funkcjonalności upraszcza samodzielną pracę. MudBlazor dostarcza komponenty interfejsu, a tryb Interactive Server obsługuje przebieg treningu online. ASP.NET Core Identity ma obsługiwać jedno konto z loginem i hasłem bez wymaganego e-maila i bez publicznej rejestracji. EF Core z Npgsql zapisze postęp po każdej serii i historię treningów w PostgreSQL na Neon Free. Testy xUnit i Playwright uruchomi GitHub Actions. Po scaleniu do main Render Free automatycznie wdroży aplikację z użyciem Dockera. Budżet wynosi 0 zł miesięcznie, więc wdrożenie musi pozostać w bezpłatnych limitach obu usług i GitHub Actions.