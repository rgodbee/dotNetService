## ADDED Requirements

### Requirement: Azure DevOps Build and Test Pipeline
The repository SHALL include an `azure-pipelines.yml` that defines a pipeline running on a Windows-hosted agent with stages to restore and build the solution, run the xUnit unit tests and publish their results, run the PowerShell integration test script against the built application, and publish the build output as a pipeline artifact.

#### Scenario: Passing commit runs all stages
- **WHEN** the pipeline runs for a commit where the code builds and all tests pass
- **THEN** the Build, UnitTest, IntegrationTest, and Publish stages all complete successfully and the build artifact is published

#### Scenario: Unit test failure stops the pipeline before integration tests
- **WHEN** the pipeline runs for a commit where a unit test fails
- **THEN** the pipeline reports the build as failed with the unit test results published, and the IntegrationTest and Publish stages do not run
