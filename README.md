# Test Automation Framework

A comprehensive, production-ready test automation framework built with **C#**, **Playwright**, **Reqnroll (BDD)**, and **NUnit**.

## 🎯 Features

- ✅ **UI Automation** - Playwright for fast, reliable browser automation
- ✅ **API Testing** - Native Playwright API testing support
- ✅ **Database Testing** - Dapper-based data access layer
- ✅ **BDD Support** - Reqnroll for readable, business-friendly scenarios
- ✅ **Page Object Model** - Clean, maintainable UI test structure
- ✅ **Service Layer** - Reusable API service abstractions
- ✅ **Parallel Execution** - NUnit parallel test execution
- ✅ **Rich Reporting** - ExtentReports with screenshots and API logs
- ✅ **CI/CD Ready** - Environment-based configuration
- ✅ **Multi-Database** - SQL Server, PostgreSQL, MySQL support

## 📁 Solution Structure

```
TestAutomation/
│
├── Core/                          # Core framework functionality
│   ├── Configuration/             # Settings management
│   ├── WebDriver/                 # Playwright driver management
│   ├── API/                       # API client infrastructure
│   ├── Reporting/                 # ExtentReports integration
│   └── Utilities/                 # Logger, helpers
│
├── PageObjects/                   # Page Object Model
│   ├── Pages/                     # Page objects (Login, Users, etc.)
│   ├── Components/                # Reusable UI components
│   └── PageFactory.cs             # Centralized page management
│
├── ApiServices/                   # API Service Layer
│   ├── Services/                  # API service classes
│   ├── DTOs/                      # Data transfer objects
│   └── ServiceFactory.cs          # Service management
│
├── Database/                      # Data Access Layer
│   ├── Repositories/              # Database repositories
│   ├── Models/                    # Database models
│   └── DatabaseManager.cs         # Database access management
│
├── Tests/                         # Test project
│   ├── Features/                  # BDD feature files
│   │   ├── UI/                    # UI test scenarios
│   │   └── API/                   # API test scenarios
│   ├── StepDefinitions/           # Reqnroll step definitions
│   └── Hooks/                     # Test lifecycle hooks
│
└── config/                        # Configuration files
    ├── appsettings.json           # Default settings
    ├── appsettings.Development.json
    ├── appsettings.Staging.json
    └── appsettings.Production.json
```

## 🚀 Quick Start

### Prerequisites

- .NET 10.0 SDK or higher
- Visual Studio 2022 or VS Code
- Node.js (for Playwright browsers)

### Setup

1. **Clone the repository**
```bash
git clone <repository-url>
cd TestAutomation
```

2. **Restore packages**
```bash
dotnet restore
```

3. **Install Playwright browsers**
```bash
pwsh Tests/bin/Debug/net8.0/playwright.ps1 install
```

4. **Update configuration**
```bash
# Edit config/appsettings.json with your settings
```

5. **Run tests**
```bash
dotnet test
```

## ⚙️ Configuration

### appsettings.json

```json
{
  "BrowserSettings": {
    "Browser": "chromium",
    "Headless": false,
    "Timeout": 30000
  },
  "ExecutionSettings": {
    "ParallelThreads": 4,
    "CaptureScreenshotOnFailure": true,
    "CaptureTrace": true
  },
  "Environment": {
    "BaseUrl": "https://your-app.com",
    "ApiBaseUrl": "https://api.your-app.com"
  },
  "DatabaseSettings": {
    "Provider": "SqlServer",
    "ConnectionString": "Server=localhost;Database=TestDB;..."
  },
  "Reporting": {
    "ReportPath": "./TestResults/",
    "ReportName": "TestExecutionReport"
  }
}
```

### Environment Variables

Override settings for CI/CD:

```bash
TEST_BROWSER=chromium
TEST_HEADLESS=true
TEST_BASE_URL=https://staging.example.com
TEST_API_BASE_URL=https://api.staging.example.com
TEST_PARALLEL_THREADS=4
TEST_ENVIRONMENT=Staging
```

## 🧪 Running Tests

### Run All Tests
```bash
dotnet test
```

### Run Specific Tags
```bash
# Smoke tests only
dotnet test --filter "TestCategory=Smoke"

# UI tests only
dotnet test --filter "TestCategory=UI"

# API tests only
dotnet test --filter "TestCategory=API"

# Combined filters
dotnet test --filter "TestCategory=Smoke&TestCategory=UI"
```

### Run with Settings
```bash
dotnet test --settings Tests/.runsettings
```

### Parallel Execution
```bash
dotnet test -- NUnit.NumberOfTestWorkers=4
```

### Specific Environment
```bash
$env:TEST_ENVIRONMENT="Staging"
dotnet test
```

## 📝 Writing Tests

### UI Test Example

**Feature File** (`Tests/Features/UI/Login.feature`):
```gherkin
@UI @Login @Smoke
Feature: Login Functionality
    As a user
    I want to login to the application

@Positive
Scenario: Successful login
    Given I am on the login page
    When I login with username "admin" and password "admin123"
    Then I should be logged in successfully
```

**Step Definition** (`Tests/StepDefinitions/UI/LoginSteps.cs`):
```csharp
[When(@"I login with username ""(.*)"" and password ""(.*)""")]
public async Task WhenILogin(string username, string password)
{
    await PageFactory.Instance.LoginPage.LoginAsync(username, password);
}
```

### API Test Example

**Feature File** (`Tests/Features/API/Authentication.feature`):
```gherkin
@API @Authentication @Smoke
Feature: Authentication API

@Positive
Scenario: Successful login returns token
    When I send a login request with username "admin" and password "admin123"
    Then the response status code should be 200
    And the response should contain "accessToken"
```

**Step Definition** (`Tests/StepDefinitions/API/AuthenticationSteps.cs`):
```csharp
[When(@"I send a login request with username ""(.*)"" and password ""(.*)""")]
public async Task WhenISendLoginRequest(string username, string password)
{
    _loginResponse = await _authService.LoginAsync(username, password);
}
```

## 🏗️ Architecture

### Core Layer
Foundation for the entire framework:
- Configuration management
- Playwright driver lifecycle
- API client wrapper
- ExtentReports integration
- Logging utilities

### PageObjects Layer
Implements Page Object Model pattern:
- Page classes for UI interactions
- Reusable components (Navigation, Modals)
- PageFactory for centralized management
- Built-in validations with FluentAssertions

### ApiServices Layer
Service layer for API testing:
- Service classes for different domains
- DTOs for type-safe requests/responses
- ServiceFactory for authentication management
- Built-in logging and error handling

### Database Layer
Data access for test data management:
- Repository pattern with Dapper
- Multi-database support
- Connection pooling and retry logic
- Thread-safe operations

### Tests Layer
BDD tests with Reqnroll:
- Gherkin feature files
- Step definitions
- Test hooks for setup/teardown
- NUnit test runner

## 📊 Reporting

### ExtentReports

After execution, HTML reports are generated:
```
TestResults/TestExecutionReport_YYYYMMDD_HHMMSS.html
```

Features:
- Executive summary with pass/fail stats
- Test hierarchy (Features → Scenarios → Steps)
- Screenshots for failed UI tests
- API request/response details for failed API tests
- Playwright traces
- Execution logs
- Tag-based filtering
- Dashboard view

### Console Output

Real-time execution feedback with:
- Test progress
- Pass/fail status
- Execution time
- Summary statistics

### TRX Files

For CI/CD integration:
```
TestResults/TestResults.trx
```

## 📚 Documentation

Detailed documentation for each project:

- [Core README](Core/README.md) - Core framework components
- [PageObjects README](PageObjects/README.md) - Page Object Model guide
- [ApiServices README](ApiServices/README.md) - API service layer guide
- [Database README](Database/README.md) - Data access layer guide
- [Tests README](Tests/README.md) - Test execution guide

## 🛠️ Tech Stack

| Component | Technology |
|-----------|-----------|
| Language | C# 12 / .NET 10.0 |
| UI Automation | Playwright 1.48.0 |
| API Testing | Playwright API |
| BDD Framework | Reqnroll 2.2.0 |
| Test Runner | NUnit 4.2.2 |
| ORM | Dapper 2.1.35 |
| Reporting | ExtentReports 5.0.4 |
| Logging | Serilog 4.1.0 |
| Assertions | FluentAssertions 6.12.1 |
| Databases | SQL Server, PostgreSQL, MySQL |

## 🎨 Best Practices

✅ **Use Page Object Model** - Encapsulate page structure  
✅ **Write Readable Scenarios** - Business-friendly Gherkin  
✅ **Tag Appropriately** - Organize tests with tags  
✅ **Reuse Step Definitions** - DRY principle  
✅ **Handle Waits Properly** - Use explicit waits  
✅ **Implement Proper Logging** - Debug easily  
✅ **Use Configuration Files** - Environment-specific settings  
✅ **Capture Evidence** - Screenshots, traces, API logs  
✅ **Keep Tests Independent** - No test dependencies  
✅ **Version Control Config** - Track configuration changes  

## 🤝 Contributing

1. Create a feature branch
2. Follow existing patterns and conventions
3. Add tests for new functionality
4. Update documentation
5. Submit pull request

## 📄 License

[Your License Here]

## 🙋 Support

For questions or issues:
- Create an issue in the repository
- Check documentation
- Contact the automation team

---

**Happy Testing! 🚀**
