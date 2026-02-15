# PageObjects Project

## Overview

The PageObjects project implements the **Page Object Model (POM)** pattern for UI test automation. It provides a clean, maintainable abstraction layer over UI elements and interactions, making tests more readable and resilient to UI changes.

## Features

✅ **Page Object Pattern** - Encapsulates page structure and behavior  
✅ **BasePage Class** - Common functionality for all pages  
✅ **Reusable Components** - Shared UI components (Navigation, Modals, etc.)  
✅ **Fluent API** - Readable, chainable methods  
✅ **Built-in Validations** - FluentAssertions integration  
✅ **Screenshot Support** - Automatic screenshot capture  
✅ **Thread-Safe** - Works with parallel test execution  
✅ **PageFactory** - Centralized page management  

## Project Structure

```
PageObjects/
├── Components/
│   └── NavigationComponent.cs       # Shared navigation menu
│
├── Pages/
│   ├── LoginPage.cs                 # Login page object
│   ├── UserManagementPage.cs        # User management page
│   └── ProductPage.cs               # Product detail page
│
├── BasePage.cs                      # Base class with common methods
├── PageFactory.cs                   # Singleton factory for pages
```

## BasePage Methods

The `BasePage` class provides common functionality for all page objects:

### Navigation
- `NavigateToAsync(url)` - Navigate to URL
- `NavigateToBaseUrlAsync()` - Navigate to base URL
- `ReloadPageAsync()` - Reload current page
- `GoBackAsync()` - Navigate back
- `GetCurrentUrl()` - Get current URL
- `GetPageTitleAsync()` - Get page title

### Element Interactions
- `ClickAsync(selector)` - Click element
- `DoubleClickAsync(selector)` - Double click
- `RightClickAsync(selector)` - Right click
- `TypeAsync(selector, text)` - Type text
- `TypeSlowlyAsync(selector, text, delay)` - Type with delay
- `PressKeyAsync(selector, key)` - Press keyboard key
- `SelectByValueAsync(selector, value)` - Select dropdown option
- `CheckAsync(selector)` - Check checkbox
- `UncheckAsync(selector)` - Uncheck checkbox
- `HoverAsync(selector)` - Hover over element

### Element State & Properties
- `IsVisibleAsync(selector)` - Check if visible
- `IsEnabledAsync(selector)` - Check if enabled
- `IsCheckedAsync(selector)` - Check if checked
- `GetTextAsync(selector)` - Get text content
- `GetAttributeAsync(selector, name)` - Get attribute value
- `GetValueAsync(selector)` - Get input value
- `GetElementCountAsync(selector)` - Count elements

### Waits
- `WaitForElementAsync(selector)` - Wait for element visible
- `WaitForElementToDisappearAsync(selector)` - Wait for element hidden
- `WaitForUrlContainsAsync(urlPart)` - Wait for URL
- `WaitForPageLoadAsync()` - Wait for page load
- `WaitAsync(milliseconds)` - Wait for time

### Other
- `ScrollIntoViewAsync(selector)` - Scroll to element
- `UploadFileAsync(selector, filePath)` - Upload file
- `TakeScreenshotAsync(fileName)` - Take screenshot
- `ExecuteJavaScriptAsync<T>(script)` - Execute JavaScript


## Creating New Page Objects

### 1. Create Page Class

```csharp
using Core.Utilities;
using FluentAssertions;

namespace PageObjects.Pages;

public class DashboardPage : BasePage
{
    // Page URL
    private const string PageUrl = "/dashboard";

    // Selectors
    private const string WelcomeMessage = "h1[data-testid='welcome']";
    private const string UserStats = "[data-testid='user-stats']";

    // Navigate to page
    public async Task NavigateAsync()
    {
        Logger.Info("Navigating to Dashboard");
        await NavigateToAsync(Settings.Environment.BaseUrl + PageUrl);
        await WaitForPageLoadAsync();
    }

    // Get welcome message
    public async Task<string> GetWelcomeMessageAsync()
    {
        return await GetTextAsync(WelcomeMessage);
    }

    // Validate page is displayed
    public async Task ValidatePageIsDisplayedAsync()
    {
        var message = await GetWelcomeMessageAsync();
        message.Should().Contain("Welcome", "Dashboard should display welcome message");
    }
}
```

### 2. Add to PageFactory

```csharp
public class PageFactory
{
    private DashboardPage? _dashboardPage;

    public DashboardPage DashboardPage
    {
        get
        {
            _dashboardPage ??= new DashboardPage();
            return _dashboardPage;
        }
    }
}
```

### 3. Use in Tests

```csharp
var dashboardPage = PageFactory.Instance.DashboardPage;
await dashboardPage.NavigateAsync();
await dashboardPage.ValidatePageIsDisplayedAsync();
```

## Creating Reusable Components

```csharp
namespace PageObjects.Components;

public class ModalComponent : BasePage
{
    private const string ModalContainer = "[data-testid='modal']";
    private const string ModalTitle = "[data-testid='modal-title']";
    private const string CloseButton = "button[data-testid='close-modal']";

    public async Task<bool> IsOpenAsync()
    {
        return await IsVisibleAsync(ModalContainer);
    }

    public async Task<string> GetTitleAsync()
    {
        return await GetTextAsync(ModalTitle);
    }

    public async Task CloseAsync()
    {
        await ClickAsync(CloseButton);
        await WaitForElementToDisappearAsync(ModalContainer);
    }
}
```

## Best Practices

### 1. Use Meaningful Selectors

```csharp
// Good ✅ - Uses data-testid
private const string LoginButton = "button[data-testid='login-btn']";

// Okay ⚠️ - Uses stable attributes
private const string LoginButton = "button[name='login']";

// Bad ❌ - Uses unstable selectors
private const string LoginButton = "button.btn-primary.mt-3";
```

### 2. Encapsulate Complex Actions

```csharp
// Good ✅ - Single method for complete action
public async Task LoginAsync(string username, string password)
{
    await EnterUsernameAsync(username);
    await EnterPasswordAsync(password);
    await ClickLoginButtonAsync();
}

// Bad ❌ - Exposing too many steps in tests
// (forces test to know page implementation details)
```

### 3. Add Validations to Pages

```csharp
// Good ✅ - Validation in page object
public async Task ValidateUserExistsAsync(string username)
{
    var isDisplayed = await IsUserDisplayedAsync(username);
    isDisplayed.Should().BeTrue($"User '{username}' should exist");
}

// Then in test:
await userPage.ValidateUserExistsAsync("johndoe");
```

### 4. Use Waits Appropriately

```csharp
// Good ✅ - Explicit waits
await WaitForElementAsync(SaveButton);
await ClickAsync(SaveButton);

// Bad ❌ - Hard-coded delays
await Task.Delay(3000);
await ClickAsync(SaveButton);
```

### 5. Return Values When Needed

```csharp
// Good ✅ - Returns value for assertions in tests
public async Task<string> GetErrorMessageAsync()
{
    return await GetTextAsync(ErrorMessage);
}

// Then in test:
var error = await loginPage.GetErrorMessageAsync();
error.Should().Contain("Invalid credentials");
```

## Integration with Tests

### In BDD Step Definitions

```csharp
[Given(@"I am on the login page")]
public async Task GivenIAmOnLoginPage()
{
    await PageFactory.Instance.LoginPage.NavigateAsync();
}

[When(@"I login with username ""(.*)"" and password ""(.*)""")]
public async Task WhenILogin(string username, string password)
{
    await PageFactory.Instance.LoginPage.LoginAsync(username, password);
}

[Then(@"I should be logged in successfully")]
public async Task ThenIShouldBeLoggedIn()
{
    await PageFactory.Instance.LoginPage.ValidateLoginSuccessfulAsync();
}
```

### In NUnit Tests

```csharp
[Test]
public async Task CanLoginSuccessfully()
{
    var loginPage = PageFactory.Instance.LoginPage;
    
    await loginPage.NavigateAsync();
    await loginPage.LoginAsync("admin", "admin123");
    await loginPage.ValidateLoginSuccessfulAsync();
}
```

## Thread Safety

The PageFactory uses `ThreadLocal` to ensure thread safety during parallel test execution:

```csharp
private static readonly ThreadLocal<PageFactory> _instance = 
    new(() => new PageFactory());
```

Each thread gets its own PageFactory instance, preventing cross-contamination between parallel tests.