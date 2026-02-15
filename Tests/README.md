# Tests Project

## Overview

The Tests project contains all BDD feature files and step definitions using **Reqnroll** (modern SpecFlow alternative) and **NUnit** as the test runner. It brings together all framework components to execute end-to-end tests.

## Features

✅ **BDD with Reqnroll** - Gherkin syntax for readable scenarios  
✅ **NUnit Test Runner** - Parallel test execution support  
✅ **Comprehensive Hooks** - Setup/teardown with reporting  
✅ **UI & API Tests** - Separate features for different test types  
✅ **Tags Support** - Organize and filter tests  
✅ **Parallel Execution** - Run tests concurrently  
✅ **Automatic Reporting** - ExtentReports integration  
✅ **Screenshot on Failure** - Automatic capture for UI tests  

## Project Structure

```
Tests/
├── Features/
│   ├── UI/
│   │   ├── Login.feature              # Login functionality tests
│   │   └── UserManagement.feature     # User CRUD tests
│   └── API/
│       └── Authentication.feature     # Authentication API tests
│
├── StepDefinitions/
│   ├── UI/
│   │   ├── LoginSteps.cs              # Login step definitions
│   │   └── UserManagementSteps.cs     # User management steps
│   └── API/
│       └── AuthenticationSteps.cs     # Authentication API steps
│
├── Hooks/
│   ├── TestHooks.cs                   # Global test hooks
│   └── ApiHooks.cs                    # API-specific hooks
│
├── .runsettings                       # NUnit configuration
└── Tests.csproj                       # Project file
```

## Tags

### Test Categories
- `@UI` - UI automation tests
- `@API` - API automation tests
- `@Smoke` - Smoke test suite
- `@Regression` - Regression test suite

### Test Types
- `@Positive` - Happy path scenarios
- `@Negative` - Error handling scenarios
- `@Functional` - Functional tests
- `@CRUD` - Create/Read/Update/Delete operations

### Specific Features
- `@Login` - Login functionality
- `@UserManagement` - User management
- `@Authentication` - Authentication endpoints
- `@Search` - Search functionality
- `@Filter` - Filtering functionality
- `@Pagination` - Pagination tests

## Running Tests

### Run All Tests

```bash
dotnet test
```

### Run Specific Tags

```bash
# Run only smoke tests
dotnet test --filter "TestCategory=Smoke"

# Run only UI tests
dotnet test --filter "TestCategory=UI"

# Run only API tests
dotnet test --filter "TestCategory=API"

# Run smoke UI tests
dotnet test --filter "TestCategory=Smoke&TestCategory=UI"
```

### Run with Settings File

```bash
dotnet test --settings .runsettings
```

### Run in Specific Environment

```bash
# Set environment via environment variable
$env:TEST_ENVIRONMENT="Staging"
dotnet test

# Or via command line
dotnet test -e TEST_ENVIRONMENT=Staging
```

### Parallel Execution

```bash
# Specify number of parallel workers
dotnet test -- NUnit.NumberOfTestWorkers=4
```

## Configuration

### Environment Variables

Tests can be configured via environment variables:

```bash
# Browser settings
TEST_BROWSER=chromium
TEST_HEADLESS=true

# Execution settings
TEST_PARALLEL_THREADS=4
TEST_CAPTURE_TRACE=true

# Environment
TEST_ENVIRONMENT=Staging
TEST_BASE_URL=https://staging.example.com
TEST_API_BASE_URL=https://api.staging.example.com
```

### appsettings.json

Override settings in `appsettings.{Environment}.json`:

```json
{
  "BrowserSettings": {
    "Browser": "chromium",
    "Headless": false
  },
  "ExecutionSettings": {
    "ParallelThreads": 4,
    "CaptureScreenshotOnFailure": true
  },
  "Environment": {
    "BaseUrl": "https://test.example.com",
    "ApiBaseUrl": "https://api.test.example.com"
  }
}
```

## Hooks Lifecycle

### BeforeTestRun
- Initialize logger
- Initialize ExtentReports
- Runs once before all tests

### BeforeScenario
- Create ExtentReport test
- Initialize Playwright driver (for UI tests)
- Tag categorization

### AfterStep
- Log step execution to ExtentReports

### AfterScenario
- Capture screenshot on failure (UI tests)
- Capture API details on failure (API tests)
- Log test result
- Cleanup driver
- Reset PageFactory

### AfterTestRun
- Flush ExtentReports
- Close logger
- Runs once after all tests

## CI/CD Integration

### GitHub Actions

```yaml
name: Test Execution

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Install Playwright
      run: pwsh bin/Debug/net8.0/playwright.ps1 install
    
    - name: Run Tests
      run: dotnet test --settings .runsettings
      env:
        TEST_BROWSER: chromium
        TEST_HEADLESS: true
        TEST_PARALLEL_THREADS: 2
    
    - name: Upload Test Results
      if: always()
      uses: actions/upload-artifact@v3
      with:
        name: test-results
        path: TestResults/
```

### Azure DevOps

```yaml
trigger:
- main

pool:
  vmImage: 'ubuntu-latest'

steps:
- task: UseDotNet@2
  inputs:
    version: '8.0.x'

- script: |
    pwsh bin/Debug/net8.0/playwright.ps1 install
  displayName: 'Install Playwright'

- task: DotNetCoreCLI@2
  inputs:
    command: 'test'
    arguments: '--settings .runsettings --logger trx --collect:"XPlat Code Coverage"'
  env:
    TEST_BROWSER: 'chromium'
    TEST_HEADLESS: 'true'
  displayName: 'Run Tests'

- task: PublishTestResults@2
  inputs:
    testResultsFormat: 'VSTest'
    testResultsFiles: '**/*.trx'
  condition: always()

- task: PublishCodeCoverageResults@1
  inputs:
    codeCoverageTool: 'Cobertura'
    summaryFileLocation: '$(Agent.TempDirectory)/**/*coverage.cobertura.xml'
  condition: always()
```

## Reporting

### ExtentReports

After test execution, find the HTML report:
```
TestResults/TestExecutionReport_YYYYMMDD_HHMMSS.html
```

Open in browser to view:
- Test execution summary
- Pass/fail statistics
- Screenshots for failed tests
- API request/response details
- Test execution logs
- Tags and categories

### Test Results (TRX)

NUnit generates TRX files for CI/CD integration:
```
TestResults/TestResults.trx
```

## Troubleshooting

### Tests Not Running

1. Check if Playwright is installed:
```bash
pwsh bin/Debug/net8.0/playwright.ps1 install
```

2. Verify configuration:
```bash
# Check appsettings.json exists
# Verify connection strings
# Check environment variables
```

### Parallel Execution Issues

1. Reduce worker count:
```bash
dotnet test -- NUnit.NumberOfTestWorkers=2
```

2. Check thread-safe implementation in PageFactory

### Screenshot Not Captured

1. Verify screenshot path in appsettings.json
2. Check permissions on TestResults folder
3. Ensure driver is initialized