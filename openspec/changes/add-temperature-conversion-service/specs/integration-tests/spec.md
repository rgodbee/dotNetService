## ADDED Requirements

### Requirement: Bruno Collection
The repository SHALL include a Bruno collection that exercises the temperature conversion endpoint's success and error paths against a running instance of the service.

#### Scenario: Manual exploratory run
- **WHEN** a developer opens the Bruno collection and runs its requests against a locally running instance of the service
- **THEN** each request returns the expected status code and response body, demonstrating both successful conversions and validation errors

### Requirement: PowerShell Integration Test Script
The repository SHALL include a PowerShell script that starts the built application as a console process, waits for it to become ready, invokes the conversion endpoint via `Invoke-RestMethod` for both conversion directions and an invalid-unit case, asserts the responses match expectations, and stops the process.

#### Scenario: Successful run against a correctly behaving service
- **WHEN** the script is run against a build where the service behaves correctly
- **THEN** the script exits with code `0` and reports all assertions passed

#### Scenario: Failing run reports details and non-zero exit
- **WHEN** the script is run and a response does not match the expected value or status code
- **THEN** the script exits with a non-zero code and prints which assertion failed and why
