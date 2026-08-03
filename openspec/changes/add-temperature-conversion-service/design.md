## Context
This is an example/teaching repository whose purpose is to demonstrate CI/CD (Azure DevOps YAML), xUnit unit testing, and Bruno/PowerShell integration testing for a .NET Windows Service. There are no production constraints (auth, scale, persistence); the priority is clarity and a faithful demonstration of each practice.

## Goals / Non-Goals
- Goals:
  - Demonstrate a self-hosted ASP.NET Core Windows Service pattern that also runs as a plain console app for local dev/test.
  - Demonstrate xUnit unit testing of business logic decoupled from the HTTP host.
  - Demonstrate integration testing with both Bruno (manual/exploratory + living documentation) and PowerShell (scriptable, CI-friendly).
  - Demonstrate an Azure DevOps YAML pipeline covering build, unit test, integration test, and artifact publish stages.
  - Provide Swagger/OpenAPI UI for endpoint discovery.
- Non-Goals:
  - Production hardening: authentication/authorization, rate limiting, persistence, telemetry.
  - A full CD/release pipeline to a real environment (example stops at build + artifact publish).
  - Cross-platform hosting; Windows Service hosting is inherently Windows-only.

## Decisions
- **Hosting**: Use `WebApplication.CreateBuilder` + `builder.Host.UseWindowsService()` (`Microsoft.Extensions.Hosting.WindowsServices`) instead of the classic `ServiceBase` approach. This is the modern .NET 8 idiom: the same executable runs as a normal console app (`dotnet run`, or the published `.exe` run directly) when not launched by the Windows Service Control Manager, and as an installable Windows Service when it is. This lets integration tests and local development run the app without installing a service.
  - Alternatives considered: separate plain `BackgroundService` Windows Service + separate Web API project. Rejected as unnecessary complexity for an example repo — the user's decision was to keep the API inside the service.
- **API surface**: Single `POST /api/temperature/convert` endpoint accepting `{ value: number, fromUnit: "Fahrenheit"|"Celsius", toUnit: "Fahrenheit"|"Celsius" }` rather than two separate GET endpoints. Unit/direction validated against an enum; unsupported/mismatched units return `400 Bad Request` with a descriptive message.
- **Conversion logic isolation**: Conversion math lives in a plain static/testable class (e.g. `TemperatureConverter`), not inline in the Minimal API delegate, so xUnit tests exercise it directly without booting the host.
- **Unit testing**: xUnit project referencing the service project, covering the conversion formulas and boundary values (e.g. 32°F = 0°C, 212°F = 100°C, -40°F = -40°C) and invalid-unit input.
- **Integration testing**: Both included, serving different purposes:
  - Bruno collection (checked into `integration/bruno/`) for manual/exploratory testing and as living API documentation.
  - PowerShell script (`Invoke-RestMethod`-based) that starts the built app in console mode, waits for it to become ready, exercises the endpoint, asserts responses, and exits non-zero on any failure — this is what the pipeline runs.
  - The PowerShell test runs the app as a plain console process (not as an installed Windows Service) to avoid the complexity/time cost of `sc.exe create/start/delete` in CI, while still testing the exact same code path (`UseWindowsService()` is a no-op when not launched by the SCM).
- **CI/CD**: `azure-pipelines.yml` targets the `windows-latest` hosted pool (required since this is a Windows Service). Stages: Build → UnitTest (publish test results) → IntegrationTest (run PowerShell script against the built app) → Publish (artifact).
- **Swagger**: Swashbuckle.AspNetCore, exposed unconditionally at `/swagger` (not gated to `Development`) so the endpoint is easy to discover in this example without environment fuss.

## Risks / Trade-offs
- Windows Service hosting requires a Windows build agent → pin pipeline to `windows-latest`.
- Running the real Windows Service lifecycle (install/start/stop/uninstall) in CI is slow and stateful → integration tests instead run the published app directly as a console process, which exercises the same request-handling code without SCM overhead.

## Migration Plan
N/A — greenfield addition to an empty repository.

## Open Questions
None outstanding; hosting model, API shape, .NET version, and integration test tooling were confirmed with the user before scaffolding this proposal.
