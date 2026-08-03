## 1. Solution and Service Project
- [x] 1.1 Create solution file `DotNetService.sln`
- [x] 1.2 Create `src/TemperatureService` ASP.NET Core project (.NET 8) using `WebApplication.CreateBuilder` + `builder.Host.UseWindowsService()`
- [x] 1.3 Implement `TemperatureConverter` static class with Fahrenheit<->Celsius conversion logic
- [x] 1.4 Implement `POST /api/temperature/convert` minimal API endpoint using `TemperatureConverter`, with request validation and `400` responses for invalid units
- [x] 1.5 Add Swashbuckle.AspNetCore, configure Swagger generation and Swagger UI at `/swagger`

## 2. Unit Tests
- [x] 2.1 Create `tests/TemperatureService.UnitTests` xUnit project referencing `TemperatureService`
- [x] 2.2 Write tests for Fahrenheit-to-Celsius and Celsius-to-Fahrenheit conversion, including reference values (32/212/-40)
- [x] 2.3 Write tests for same-unit passthrough and invalid-unit handling

## 3. Integration Tests
- [x] 3.1 Create `integration/bruno/` Bruno collection with requests covering both conversion directions and an invalid-unit case
- [x] 3.2 Create `tests/TemperatureService.IntegrationTests/Invoke-IntegrationTests.ps1` PowerShell script that starts the published app as a console process, waits for readiness, calls the endpoint, asserts results, and stops the process
- [x] 3.3 Verify the script exits non-zero and reports details on a deliberately broken response

## 4. CI/CD Pipeline
- [x] 4.1 Create `pipelines/azure-pipelines.yml` targeting `windows-latest`
- [x] 4.2 Add Build stage: restore + build the solution
- [x] 4.3 Add UnitTest stage: run `dotnet test` for the unit test project, publish test results
- [x] 4.4 Add IntegrationTest stage: publish the service, run the PowerShell integration test script against it
- [x] 4.5 Add Publish stage: publish build artifacts

## 5. Documentation
- [x] 5.1 Update `README.md` with build, run, test, and service install/uninstall instructions
- [x] 5.2 Document how to open and run the Bruno collection

## 6. Validation
- [x] 6.1 Run `dotnet build` and confirm the solution builds
- [x] 6.2 Run `dotnet test` and confirm all unit tests pass
- [x] 6.3 Run the PowerShell integration test script locally and confirm it passes
