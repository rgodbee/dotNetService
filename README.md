# DotNetService

Example .NET 8 Windows Service exposing a temperature conversion API. This repo demonstrates:

- Hosting an ASP.NET Core Minimal API inside a Windows Service (`Microsoft.Extensions.Hosting.WindowsServices`)
- Swagger/OpenAPI documentation for the endpoint
- Unit testing with xUnit
- Integration testing with Bruno and PowerShell
- CI with an Azure DevOps YAML pipeline

## Project Layout

```
src/TemperatureService/                  ASP.NET Core Windows Service (net8.0)
tests/TemperatureService.UnitTests/      xUnit unit tests for the conversion logic
tests/TemperatureService.IntegrationTests/  PowerShell integration test script
integration/bruno/                       Bruno collection for manual/exploratory API testing
pipelines/azure-pipelines.yml            Azure DevOps CI pipeline
```

## API

`POST /api/temperature/convert`

Request body:
```json
{ "value": 212, "fromUnit": "Fahrenheit", "toUnit": "Celsius" }
```

Response:
```json
{ "value": 212, "fromUnit": "Fahrenheit", "toUnit": "Celsius", "convertedValue": 100 }
```

`fromUnit` and `toUnit` accept `"Fahrenheit"` or `"Celsius"` (case-insensitive). Any other value returns `400 Bad Request`.

## Running Locally

```powershell
dotnet run --project src/TemperatureService/TemperatureService.csproj
```

Then browse to `http://localhost:5204/swagger` for interactive API documentation (port from `src/TemperatureService/Properties/launchSettings.json`).

## Running as a Windows Service

```powershell
dotnet publish src/TemperatureService/TemperatureService.csproj -c Release -o C:\Services\TemperatureService
sc.exe create TemperatureService binPath= "C:\Services\TemperatureService\TemperatureService.exe"
sc.exe start TemperatureService
```

To remove it:
```powershell
sc.exe stop TemperatureService
sc.exe delete TemperatureService
```

## Unit Tests

```powershell
dotnet test tests/TemperatureService.UnitTests/TemperatureService.UnitTests.csproj
```

## Integration Tests

### PowerShell (automated, used in CI)

```powershell
./tests/TemperatureService.IntegrationTests/Invoke-IntegrationTests.ps1
```

This publishes the service, starts it as a console process on `http://localhost:5266`, exercises the conversion endpoint, asserts the responses, and stops the process. Exits `0` on success, non-zero on any failed assertion.

### Bruno (manual/exploratory)

1. Install [Bruno](https://www.usebruno.com/).
2. Open the collection at `integration/bruno/` and select the `Local` environment.
3. Start the service locally (`dotnet run`, see above), then run the requests in the collection.

## CI/CD

`pipelines/azure-pipelines.yml` runs on a `windows-latest` hosted agent with four stages: Build, Unit Tests, Integration Tests, and Publish Artifact. A unit test failure stops the pipeline before integration tests run.
