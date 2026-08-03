# Change: Add temperature conversion Windows Service with CI/CD, unit tests, and integration tests

## Why
This repo needs to demonstrate a full example CI/CD flow, unit testing, and integration testing for a .NET Windows Service. A Fahrenheit<->Celsius conversion API is a simple, easily-verifiable action that lets the example focus on the process (build, test, document, deploy) rather than complex domain logic.

## What Changes
- Add an ASP.NET Core Minimal API project hosted as a Windows Service (`Microsoft.Extensions.Hosting.WindowsServices`, .NET 8) exposing a single `POST /api/temperature/convert` endpoint that converts a value between Fahrenheit and Celsius based on request parameters.
- Add Swagger/OpenAPI documentation (Swashbuckle) so the endpoint is discoverable without reading source.
- Add an xUnit unit test project covering the conversion logic in isolation from the HTTP host.
- Add a Bruno collection and a PowerShell script for integration testing the running API.
- Add an Azure DevOps YAML pipeline (`azure-pipelines.yml`) that restores/builds the solution, runs unit tests, runs the PowerShell integration tests against the built service, and publishes build artifacts.
- Add a solution file and update `README.md` with run/build/test instructions.

## Impact
- Affected specs (new capabilities): `temperature-conversion-api`, `integration-tests`, `ci-pipeline`
- Affected code: new `src/`, `tests/`, `integration/bruno/`, `pipelines/` directories, solution file, `README.md`
