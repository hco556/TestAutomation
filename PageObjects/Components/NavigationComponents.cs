using Core.Utilities;
using Core.WebDriver;
using Microsoft.Playwright;

namespace PageObjects.Components;

public class NavigationComponent : BasePage
{
    public NavigationComponent(DriverContext driverContext) : base(driverContext)
    {
    }
    private ILocator HomeLink => Page.Locator("a[href='/']");
    private ILocator ProductsLink => Page.Locator("a[href='/products']");
    private ILocator AboutLink => Page.Locator("a[href='/about']");
    private ILocator ContactLink => Page.Locator("a[href='/contact']");
    private ILocator LoginLink => Page.Locator("a[href='/login']");
    private ILocator LogoutButton => Page.Locator("button#logout");
    private ILocator UserMenuDropdown => Page.Locator("[data-testid='user-menu']");
    private ILocator ProfileLink => Page.Locator("a[href='/profile']");
    private ILocator SettingsLink => Page.Locator("a[href='/settings']");
    private ILocator SearchInput => Page.Locator("input[name='search']");
    private ILocator SearchButton => Page.Locator("button[type='submit']");
    private ILocator CartIcon => Page.Locator("[data-testid='cart-icon']");
    private ILocator CartBadge => Page.Locator("[data-testid='cart-badge']");

    public async Task ClickHomeAsync()
    {
        Logger.Info("Clicking Home link");
        await ClickAsync(HomeLink);
    }

    public async Task ClickProductsAsync()
    {
        Logger.Info("Clicking Products link");
        await ClickAsync(ProductsLink);
    }

    public async Task ClickAboutAsync()
    {
        Logger.Info("Clicking About link");
        await ClickAsync(AboutLink);
    }

    public async Task ClickContactAsync()
    {
        Logger.Info("Clicking Contact link");
        await ClickAsync(ContactLink);
    }

    public async Task ClickLoginAsync()
    {
        Logger.Info("Clicking Login link");
        await ClickAsync(LoginLink);
    }

    public async Task ClickLogoutAsync()
    {
        Logger.Info("Clicking Logout button");
        await ClickAsync(LogoutButton);
    }

    public async Task OpenUserMenuAsync()
    {
        Logger.Info("Opening user menu");
        await ClickAsync(UserMenuDropdown);
    }

    public async Task ClickProfileAsync()
    {
        Logger.Info("Clicking Profile link");
        await OpenUserMenuAsync();
        await ClickAsync(ProfileLink);
    }

    public async Task ClickSettingsAsync()
    {
        Logger.Info("Clicking Settings link");
        await OpenUserMenuAsync();
        await ClickAsync(SettingsLink);
    }

    public async Task SearchAsync(string searchTerm)
    {
        Logger.Info($"Searching for: {searchTerm}");
        await TypeAsync(SearchInput, searchTerm);
        await ClickAsync(SearchButton);
    }

    public async Task ClickCartAsync()
    {
        Logger.Info("Clicking cart icon");
        await ClickAsync(CartIcon);
    }

    public async Task<string> GetCartCountAsync()
    {
        return await GetTextAsync(CartBadge);
    }

    public async Task<bool> IsLoggedInAsync()
    {
        return await IsVisibleAsync(LogoutButton, timeout: 2000);
    }

    public async Task<bool> IsLoginLinkVisibleAsync()
    {
        return await IsVisibleAsync(LoginLink, timeout: 2000);
    }
}