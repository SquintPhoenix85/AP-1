---
sessionId: session-261120-124314-1s69
---

# Requirements

### Goal
Deliver a runnable Fluent-themed WPF foundation and one end-to-end materials workflow, using MVVM and the existing application services.

### Scope and acceptance
- Show a Spanish-language shell with a materials list and a form to create a material with name, unit, yield, and unit price. Refresh the list after successful creation and preserve it across restarts.
- Validate required names (maximum 100 characters), a valid unit, positive yield, and nonnegative price; use the current culture for decimal input and show actionable errors without losing entered data.
- Let users select light, dark, or system appearance; apply changes immediately and remember the choice across launches. Default to system when settings are absent or invalid.
- Provide clear empty, loading, and persistence-error states; support keyboard navigation and readable contrast.
- Leave material editing/deletion, APU/budget screens, exports, advanced calculations, and packaging outside this first slice.

# Technical Design

### Priorities and current state
- **P0 — safe startup and lifetime:** `UI/App.xaml.cs` already registers EF Core, repositories, and services, but resolves `MainWindow` from the root provider and stores SQLite alongside the executable. `EnsureCreated()` is used; there are no migrations in `Infrastructure/Data`.
- **P1 — Fluent foundation:** `UI/UI.csproj` targets `net10.0-windows` with WPF and dependency injection; `UI/App.xaml` has no theme resources and `UI/MainWindow.xaml` is an empty grid.
- **P1 — materials workflow:** `IMaterialService.Crear` and `ObtenerTodos` already cover the slice; `MaterialRepository` saves immediately and reads untracked results. `MaterialConfig` limits names to 100 characters, but `MaterialService` and `Material` currently perform no validation.
- **P2 — repeatable validation:** `.github/workflows/dotnet-desktop.yml` installs .NET 8 and contains placeholder solution, packaging, and signing paths; it cannot reliably build and test this .NET 10 solution as written.

### Design decisions
- Use .NET 10 WPF's built-in Fluent theme rather than adding a theme library; first verify the available theme API and its behavior against the installed SDK. Bind app-owned styles to dynamic theme resources, respect system theme changes in system mode, and verify controls and accessibility in all modes.
- Extend the existing DI composition root. Keep window/view models free of scoped service dependencies: each material operation creates and disposes a scope through `IServiceScopeFactory`, resolves `IMaterialService`, and completes synchronously. Initialize the database in its own scope; show a useful error and stop startup on initialization failure.
- Store new databases and the theme setting in a per-user local application-data directory. Continue using an existing `AppContext.BaseDirectory/presupuestos.db` if it is the only existing database; if both locations contain databases, report the conflict rather than silently selecting or overwriting data. Never create an empty replacement after a database access error. Retain `EnsureCreated()` for this unchanged schema; migrations are deferred.
- Persist only the selected theme mode in a small settings file; handle missing, malformed, or unreadable settings with the system default, and report write failures without crashing.
- Keep business validation at the `MaterialService.Crear` boundary as well as in the form so other callers cannot bypass it; test both paths. Preserve existing domain and repository architecture.

### File structure
- Modify `UI/App.xaml`, `UI/App.xaml.cs`, `UI/MainWindow.xaml`, and `UI/MainWindow.xaml.cs` for theme resources, composition, startup, and the shell.
- Add `UI/ViewModels/` for the shell/materials view models and commands, `UI/Views/` for the materials view, and `UI/Services/` for scoped material operations, theme preference, and settings/path handling.
- Modify `Application/Services/MaterialService.cs` for creation validation; extend `Tests/Application/MaterialServiceTests.cs` and add a Windows-targeted `UI.Tests/` MSTest project to the solution for view-model, settings, and composition tests.
- Update `.github/workflows/dotnet-desktop.yml` and `README.md` for the supported .NET 10 build/test and initial workflow.

### Interaction
```mermaid
graph LR
  View --> ViewModel
  ViewModel --> ScopedOperation
  ScopedOperation --> MaterialService
  MaterialService --> Repository
  Repository --> SQLite
  ViewModel --> ThemeSettings
  ThemeSettings --> WPFTheme
```

### Risks
- Fluent API availability and live system-mode updates must be checked on the actual .NET 10 runtime; use only supported mechanisms and test each mode.
- Existing database location and permission failures must not cause data loss. Synchronous EF operations are acceptable for this small local slice, but potentially slow operations may need asynchronous APIs in a later iteration.

# Testing

### Automated validation
- Extend existing MSTest service tests with valid creation, blank/overlong names, invalid units, nonpositive yield, and negative price; verify invalid input never reaches the repository.
- Test materials view-model loading, empty/error states, culture-aware parsing, successful create/refresh, and preservation of form data on failure with fake services.
- Test preference persistence, corrupt/missing settings fallback, database path selection/conflict handling, and scoped-service resolution/disposal.
- Exercise create and reload with real SQLite in a temporary directory, including restart-style fresh scopes; retain existing SQLite in-memory repository tests.
- Run solution build and both existing and new tests on Windows with .NET 10. Where automated WPF interaction is available, check launch, keyboard use, theme switching and system-mode changes; otherwise record these UI checks as unverified rather than claiming success.

# Delivery Steps

### ✓ Step 1: Secure startup and persistence
The application starts with predictable dependency lifetimes and a safe database location.

- Update `UI/App.xaml.cs` to initialize SQLite in a short-lived scope and avoid resolving scoped services from the root provider.
- Add per-user path selection and explicit existing-database conflict/error handling without overwriting data.
- Add automated path, initialization, and scope-lifetime checks.

### ✓ Step 2: Build the Fluent shell and appearance settings
The WPF shell applies and remembers light, dark, or system appearance.

- Verify and integrate the .NET 10 WPF Fluent theme in `UI/App.xaml` and `UI/MainWindow.xaml`.
- Add the MVVM shell, accessible theme selector, and persistent preference service with safe fallback.
- Test preference round trips and fallback behavior; verify supported live theme changes.

### * Step 3: Implement the materials workflow
Users can list and create validated materials that persist across launches.

- Add the materials view and view model using scoped `IMaterialService` operations and existing `UnidadMedida` values.
- Enforce creation rules in `MaterialService` and present culture-aware field errors, empty/loading states, and recoverable save failures.
- Add service, view-model, and SQLite round-trip tests.

###   Step 4: Make validation repeatable
The solution builds and tests against .NET 10 on Windows without placeholder packaging steps.

- Update `.github/workflows/dotnet-desktop.yml` to restore, build, and run all solution tests for the existing configurations.
- Update `README.md` with prerequisites, launch instructions, theme preferences, database locations, and the delivered scope.
- Run the Windows build and tests and report any UI checks that could not be automated.