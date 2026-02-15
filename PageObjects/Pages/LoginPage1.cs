using Core.Utilities;
using Core.WebDriver;
using FluentAssertions;
using Microsoft.Playwright;

namespace PageObjects.Pages
{
    public class LoginPage1 : BasePage
    {
        public LoginPage1(DriverContext driverContext) : base(driverContext)
        {
        }

        private ILocator UsernameField => Page.GetByPlaceholder("Username");
        private ILocator PasswordField => Page.GetByPlaceholder("Password");
        private ILocator LoginButton => Page.GetByRole(AriaRole.Button, new() { Name = "Login" });

        public async Task NavigateAsyc()
        {
            Logger.Info("Navigating to login page");
            await NavigateToAsync(Settings.Environment.BaseUrl);
            await WaitForLoadStateAsync();
        }

        public async Task EnterUsernameAsync(string username)
        {
            Logger.Info($"Entering username: {username}");
            await TypeAsync(UsernameField, username);
        }

        public async Task EnterPasswordAsync(string password)
        {
            Logger.Info($"Entering password: {password}");
            await TypeAsync(PasswordField, password);
        }

        public async Task ClickLoginButtonAsync()
        {
            Logger.Info("Clicking login button");
            await ClickAsync(LoginButton);
        }

        public async Task LoginAsync(string username, string password)
        {
            Logger.Info($"Performing login for username: {username}");
            await EnterUsernameAsync(username);
            await EnterPasswordAsync(password);
            await ClickLoginButtonAsync();
        }

        public async Task ValidatePageIsDisplayedSuccessfullyAsync()
        {
            var title = GetCurrentUrl();
            title.Should().Contain("https://www.saucedemo.com/");

            (await IsVisibleAsync(UsernameField)).Should().BeTrue();
            (await IsVisibleAsync(PasswordField)).Should().BeTrue();
            (await IsVisibleAsync(LoginButton)).Should().BeTrue();
        }
    }
}
