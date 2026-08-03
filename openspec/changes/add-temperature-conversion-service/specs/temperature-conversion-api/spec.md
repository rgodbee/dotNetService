## ADDED Requirements

### Requirement: Temperature Conversion Endpoint
The system SHALL expose a `POST /api/temperature/convert` endpoint that accepts a JSON body `{ value: number, fromUnit: "Fahrenheit"|"Celsius", toUnit: "Fahrenheit"|"Celsius" }` and returns the converted value as JSON.

#### Scenario: Convert Fahrenheit to Celsius
- **WHEN** a request is sent with `value: 212, fromUnit: "Fahrenheit", toUnit: "Celsius"`
- **THEN** the response is `200 OK` with the converted value `100`

#### Scenario: Convert Celsius to Fahrenheit
- **WHEN** a request is sent with `value: 100, fromUnit: "Celsius", toUnit: "Fahrenheit"`
- **THEN** the response is `200 OK` with the converted value `212`

#### Scenario: Same fromUnit and toUnit
- **WHEN** a request is sent with `fromUnit` equal to `toUnit`
- **THEN** the response is `200 OK` with the converted value equal to the original `value`

#### Scenario: Invalid or unsupported unit
- **WHEN** a request is sent with a `fromUnit` or `toUnit` that is not `"Fahrenheit"` or `"Celsius"`
- **THEN** the response is `400 Bad Request` with a message describing the invalid unit

### Requirement: Conversion Formula Accuracy
The system SHALL compute Fahrenheit-to-Celsius and Celsius-to-Fahrenheit conversions using the standard formulas `C = (F - 32) * 5 / 9` and `F = C * 9 / 5 + 32`.

#### Scenario: Known reference values
- **WHEN** converting 32°F to Celsius, 212°F to Celsius, and -40°F to Celsius
- **THEN** the results are `0`, `100`, and `-40` respectively (within floating-point tolerance)

### Requirement: Windows Service Hosting
The system SHALL run as an installable Windows Service using `Microsoft.Extensions.Hosting.WindowsServices`, while also being runnable as a normal console application without installation.

#### Scenario: Runs as a console app for local development
- **WHEN** the application is started directly (e.g. `dotnet run` or executing the published binary) without being launched by the Service Control Manager
- **THEN** it starts an HTTP listener and serves the conversion endpoint like a normal console application

#### Scenario: Installs and runs as a Windows Service
- **WHEN** the published application is registered as a Windows Service (e.g. via `sc.exe create`) and started
- **THEN** it runs under the Service Control Manager and serves the conversion endpoint over HTTP

### Requirement: API Documentation
The system SHALL expose OpenAPI/Swagger documentation describing the conversion endpoint, its request body, and its responses.

#### Scenario: Swagger UI is available
- **WHEN** a client requests `GET /swagger`
- **THEN** the response renders a Swagger UI page listing the conversion endpoint

#### Scenario: OpenAPI document is available
- **WHEN** a client requests `GET /swagger/v1/swagger.json`
- **THEN** the response is a valid OpenAPI document describing the `POST /api/temperature/convert` operation, its request schema, and its responses

### Requirement: Unit Test Coverage
The system SHALL have xUnit unit tests that verify the conversion logic independent of the HTTP host.

#### Scenario: Unit tests pass via dotnet test
- **WHEN** `dotnet test` is run against the unit test project
- **THEN** all tests covering conversion formulas, boundary values, and invalid-unit handling pass without starting an HTTP listener
