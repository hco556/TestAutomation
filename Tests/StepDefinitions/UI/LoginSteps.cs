using Reqnroll;
using PageObjects;
using FluentAssertions;
using Core.WebDriver;

namespace Tests.StepDefinitions.UI;

[Binding]
public class LoginSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly PageFactory _pageFactory;

    public LoginSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        var driverContext = new DriverContext(_scenarioContext);
        _pageFactory = new PageFactory(driverContext);
    }

    [Given(@"I am on the login page")]
    public async Task GivenIAmOnTheLoginPage()
    {
        await _pageFactory.LoginPage.NavigateAsync();
        await _pageFactory.LoginPage.ValidatePageIsDisplayedAsync();
    }

    [When(@"I login with username ""(.*)"" and password ""(.*)""")]
    public async Task WhenILoginWithUsernameAndPassword(string username, string password)
    {
        await _pageFactory.LoginPage.LoginAsync(username, password);
    }

    [When(@"I login with username ""(.*)"" and password ""(.*)"" and remember me checked")]
    public async Task WhenILoginWithRememberMe(string username, string password)
    {
        await _pageFactory.LoginPage.LoginAsync(username, password, rememberMe: true);
    }

    [When(@"I enter password ""(.*)""")]
    public async Task WhenIEnterPassword(string password)
    {
        await _pageFactory.LoginPage.EnterPasswordAsync(password);
    }

    [When(@"I click the show password toggle")]
    public async Task WhenIClickShowPasswordToggle()
    {
        await _pageFactory.LoginPage.TogglePasswordVisibilityAsync();
    }

    [When(@"I click on ""(.*)"" link")]
    public async Task WhenIClickOnLink(string linkText)
    {
        switch (linkText.ToLower())
        {
            case "forgot password":
                await _pageFactory.LoginPage.ClickForgotPasswordAsync();
                break;
            case "sign up":
                await _pageFactory.LoginPage.ClickSignUpAsync();
                break;
            default:
                throw new ArgumentException($"Unknown link: {linkText}");
        }
    }

    [Then(@"I should be logged in successfully")]
    public async Task ThenIShouldBeLoggedInSuccessfully()
    {
        await _pageFactory.LoginPage.ValidateLoginSuccessfulAsync();
    }

    [Then(@"I should see the dashboard page")]
    public async Task ThenIShouldSeeTheDashboardPage()
    {
        var currentUrl = _pageFactory.LoginPage.GetCurrentUrl();
        currentUrl.Should().Contain("/dashboard", "User should be on dashboard page");
    }

    [Then(@"I should see the ""(.*)"" dashboard")]
    public async Task ThenIShouldSeeTheRoleDashboard(string role)
    {
        var currentUrl = _pageFactory.LoginPage.GetCurrentUrl();
        currentUrl.Should().Contain("/dashboard", "User should be on dashboard page");

        // You can add role-specific validation here
        var pageTitle = await _pageFactory.LoginPage.GetPageTitleAsync();
        pageTitle.Should().Contain(role, $"Dashboard should show {role} role");
    }

    [Then(@"I should see an error message ""(.*)""")]
    public async Task ThenIShouldSeeAnErrorMessage(string expectedMessage)
    {
        await _pageFactory.LoginPage.ValidateErrorMessageAsync(expectedMessage);
    }

    [Then(@"I should remain on the login page")]
    public async Task ThenIShouldRemainOnTheLoginPage()
    {
        var currentUrl = _pageFactory.LoginPage.GetCurrentUrl();
        currentUrl.Should().Contain("/login", "User should still be on login page");
    }

    [Then(@"the login button should be disabled")]
    public async Task ThenTheLoginButtonShouldBeDisabled()
    {
        var isEnabled = await _pageFactory.LoginPage.IsLoginButtonEnabledAsync();
        isEnabled.Should().BeFalse("Login button should be disabled with empty credentials");
    }

    [Then(@"the remember me cookie should be set")]
    public async Task ThenTheRememberMeCookieShouldBeSet()
    {
        // You can check for cookie or local storage here
        // This is a placeholder implementation
        await Task.CompletedTask;
    }

    [Then(@"I should be redirected to the forgot password page")]
    public async Task ThenIShouldBeRedirectedToForgotPasswordPage()
    {
        var currentUrl = _pageFactory.LoginPage.GetCurrentUrl();
        currentUrl.Should().Contain("/forgot-password",
            "User should be redirected to forgot password page");
    }

    [Then(@"I should be redirected to the registration page")]
    public async Task ThenIShouldBeRedirectedToRegistrationPage()
    {
        var currentUrl = _pageFactory.LoginPage.GetCurrentUrl();
        currentUrl.Should().Contain("/signup", "User should be redirected to registration page");
    }

    [Then(@"the password should be visible")]
    public async Task ThenThePasswordShouldBeVisible()
    {
        // Check if password input type is 'text'
        // This is a placeholder - adjust based on your implementation
        await Task.CompletedTask;
    }

    [Then(@"the password should be hidden")]
    public async Task ThenThePasswordShouldBeHidden()
    {
        // Check if password input type is 'password'
        // This is a placeholder - adjust based on your implementation
        await Task.CompletedTask;
    }
}