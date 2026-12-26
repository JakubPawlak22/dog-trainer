---
bootstrapped_at: 2026-12-26T18:11:21.668Z
starter_id: custom
starter_name: Blazor Web App
project_name: dog-trainer
language_family: dotnet
package_manager: dotnet
cwd_strategy: subdir-then-move
bootstrapper_confidence: best-effort
phase_3_status: ok
audit_command: dotnet list package --vulnerable
---

## Hand-off


```yaml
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
````n

## Pre-scaffold verification

| Signal | Value | Severity | Notes |
| --- | --- | --- | --- |
| npm package | not run | N/A | Custom .NET starter |
| GitHub repo | not run | N/A | Starter docs are on Microsoft Learn |

The Microsoft Learn tooling guide and local SDK 10.0.405 confirmed the template and flags.

## Scaffold log

- Resolved invocation: `& 'C:/Program Files/dotnet/dotnet.exe' new blazor --name DogTrainer --output .bootstrap-scaffold --framework net10.0 --interactivity Server`
- Strategy: subdir-then-move
- Exit code: 0
- Files moved: 66
- Conflicts (.scaffold siblings): none
- .gitignore handling: absent in scaffold
- .bootstrap-scaffold cleanup: deleted, including generated restore artifacts

```text
The template "Blazor Web App" was created successfully.
This template contains technologies from parties other than Microsoft, see https://aka.ms/aspnetcore/10.0-third-party-notices for details.

Processing post-creation actions...
Restoring C:\Users\pawla\source\dog-trainer\.bootstrap-scaffold\DogTrainer.csproj:
  Determining projects to restore...
C:\Users\pawla\source\dog-trainer\.bootstrap-scaffold\DogTrainer.csproj : error NU1301: Unable to load the service index for source https://api.nuget.org/v3/index.json.
C:\Users\pawla\source\dog-trainer\.bootstrap-scaffold\DogTrainer.csproj : error NU1301:   Nieznany host. (api.nuget.org:443)
C:\Users\pawla\source\dog-trainer\.bootstrap-scaffold\DogTrainer.csproj : error NU1301:   Nieznany host.
  Failed to restore C:\Users\pawla\source\dog-trainer\.bootstrap-scaffold\DogTrainer.csproj (in 5,84 sec).
Restore failed.

Post action failed.
Manual instructions: Run 'dotnet restore'
```

<details>
<summary>Files moved</summary>

- `appsettings.Development.json`
- `appsettings.json`
- `DogTrainer.csproj`
- `Program.cs`
- `Components/_Imports.razor`
- `Components/App.razor`
- `Components/Routes.razor`
- `Components/Layout/MainLayout.razor`
- `Components/Layout/MainLayout.razor.css`
- `Components/Layout/NavMenu.razor`
- `Components/Layout/NavMenu.razor.css`
- `Components/Layout/ReconnectModal.razor`
- `Components/Layout/ReconnectModal.razor.css`
- `Components/Layout/ReconnectModal.razor.js`
- `Components/Pages/Counter.razor`
- `Components/Pages/Error.razor`
- `Components/Pages/Home.razor`
- `Components/Pages/NotFound.razor`
- `Components/Pages/Weather.razor`
- `Properties/launchSettings.json`
- `wwwroot/app.css`
- `wwwroot/favicon.png`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.rtl.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.rtl.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.rtl.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-grid.rtl.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.rtl.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.rtl.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.rtl.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-reboot.rtl.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.rtl.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.rtl.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.rtl.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap-utilities.rtl.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.min.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.rtl.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.rtl.css.map`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.rtl.min.css`
- `wwwroot/lib/bootstrap/dist/css/bootstrap.rtl.min.css.map`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.js`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.js.map`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js.map`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.esm.js`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.esm.js.map`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.esm.min.js`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.esm.min.js.map`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.js`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.js.map`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.min.js`
- `wwwroot/lib/bootstrap/dist/js/bootstrap.min.js.map`

</details>

## Post-scaffold audit

- Tool: `dotnet list package --vulnerable`
- Exit code: 0
- Summary: 0 critical, 0 high, 0 moderate, 0 low
- Direct vs transitive: no findings in the configured audit
- Restore: succeeded on retry with approved NuGet access

```text
  Determining projects to restore...
  Restored C:\Users\pawla\source\dog-trainer\DogTrainer.csproj (in 388 ms).
  Determining projects to restore...
  All projects are up-to-date for restore.

The following sources were used:
   https://api.nuget.org/v3/index.json

The given project `DogTrainer` has no vulnerable packages given the current sources.
```

## Hints recorded but not acted on

All hint values appear verbatim in the hand-off above, including the self-check answers, team size, deployment and CI settings, and feature flags.

## Build verification

The .NET 10 build succeeded with zero warnings and zero errors. Generated build and restore files were cleaned up after verification.

## Next steps

Set up repository agent guidance separately. Implement the single-account Identity flow, PostgreSQL persistence, and the deployment configuration in subsequent work.

