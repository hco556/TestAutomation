using Microsoft.Playwright;
using Core.Utilities;
using FluentAssertions;
using Core.WebDriver;

namespace PageObjects.Pages;

public class LoginPage : BasePage
{
    public LoginPage(DriverContext driverContext) : base(driverContext)
    {
    }

    private ILocator UsernameInput => Page.Locator("[data-test='username']");
    private ILocator PasswordInput => Page.Locator("[data-test='password']");
    private ILocator RememberMeCheckbox => Page.GetByRole(AriaRole.Checkbox, new() { Name = "Remember Me" });
    private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });
    private ILocator ForgotPasswordLink => Page.GetByRole(AriaRole.Link, new() { Name = "Forgot Password" });
    private ILocator SignUpLink => Page.GetByRole(AriaRole.Link, new() { Name = "Sign up" });
    private ILocator ShowPasswordToggle => Page.GetByRole(AriaRole.Button, new() { Name = "Show password" });
    private ILocator PageTitle => Page.GetByRole(AriaRole.Heading, new() { Name = "Login" });
    private ILocator ErrorMessage => Page.Locator("[data-testid='error-message']");
    private ILocator SuccessMessage => Page.Locator("[data-testid='success-message']");

    public async Task NavigateAsync()
    {
        Logger.Info("Navigating to Login page");
        var url = Settings.Environment.BaseUrl;
        await NavigateToAsync(url);
        await WaitForLoadStateAsync();
    }

    public async Task EnterUsernameAsync(string username)
    {
        Logger.Info($"Entering username: {username}");
        await TypeAsync(UsernameInput, username);
    }

    public async Task EnterPasswordAsync(string password)
    {
        Logger.Info("Entering password");
        await TypeAsync(PasswordInput, password);
    }

    public async Task SetRememberMeAsync(bool check)
    {
        Logger.Info($"Setting Remember Me to: {check}");

        var isChecked = await IsCheckedAsync(RememberMeCheckbox);

        if (check && !isChecked)
        {
            await CheckAsync(RememberMeCheckbox);
        }
        else if (!check && isChecked)
        {
            await UncheckAsync(RememberMeCheckbox);
        }
    }

    public async Task ClickLoginButtonAsync()
    {
        Logger.Info("Clicking Login button");
        await ClickAsync(LoginButton);
    }

    public async Task LoginAsync(string username, string password, bool rememberMe = false)
    {
        Logger.Info($"Performing login for user: {username}");
        await EnterUsernameAsync(username);
        await EnterPasswordAsync(password);

        if (rememberMe)
        {
            await SetRememberMeAsync(true);
        }

        await ClickLoginButtonAsync();
    }

    public async Task ClickForgotPasswordAsync()
    {
        Logger.Info("Clicking Forgot Password link");
        await ClickAsync(ForgotPasswordLink);
    }

    public async Task ClickSignUpAsync()
    {
        Logger.Info("Clicking Sign Up link");
        await ClickAsync(SignUpLink);
    }

    public async Task TogglePasswordVisibilityAsync()
    {
        Logger.Info("Toggling password visibility");
        await ClickAsync(ShowPasswordToggle);
    }

    public async Task<string> GetErrorMessageAsync()
    {
        await WaitForVisibleAsync(ErrorMessage);
        return await GetTextAsync(ErrorMessage);
    }

    public async Task<string> GetSuccessMessageAsync()
    {
        await WaitForVisibleAsync(SuccessMessage);
        return await GetTextAsync(SuccessMessage);
    }

    public async Task<string> GetTitleAsync()
    {
        return await GetTextAsync(PageTitle);
    }

    public async Task<bool> IsLoginButtonEnabledAsync()
    {
        return await IsEnabledAsync(LoginButton);
    }

    public async Task<bool> IsErrorMessageDisplayedAsync()
    {
        return await IsVisibleAsync(ErrorMessage, timeout: 5000);
    }

    public async Task WaitForSuccessfulLoginAsync()
    {
        Logger.Info("Waiting for successful login");
        await WaitForUrlContainsAsync("/dashboard");
    }

    #region Validations

    public async Task ValidatePageIsDisplayedAsync()
    {
        //var title = await GetTitleAsync();
        //title.Should().Contain("Login", "Login page should be displayed");
        (await IsVisibleAsync(UsernameInput)).Should().BeTrue("Username input should be visible");
        (await IsVisibleAsync(PasswordInput)).Should().BeTrue("Password input should be visible");
        (await IsVisibleAsync(LoginButton)).Should().BeTrue("Login button should be visible");
    }

    public async Task ValidateErrorMessageAsync(string expectedMessage)
    {
        var isDisplayed = await IsErrorMessageDisplayedAsync();
        isDisplayed.Should().BeTrue("Error message should be displayed");

        var actualMessage = await GetErrorMessageAsync();
        actualMessage.Should().Contain(expectedMessage,
            $"Error message should contain '{expectedMessage}'");
    }

    public async Task ValidateLoginSuccessfulAsync()
    {
        await WaitForSuccessfulLoginAsync();
        var currentUrl = GetCurrentUrl();
        currentUrl.Should().Contain("/dashboard",
            "User should be redirected to dashboard after login");
    }

    #endregion
}