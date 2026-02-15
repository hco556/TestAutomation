using Core.Utilities;
using Core.WebDriver;
using FluentAssertions;
using Microsoft.Playwright;

namespace PageObjects.Pages;

public class UserManagementPage : BasePage
{
    public UserManagementPage(DriverContext driverContext) : base(driverContext)
    {
    }
    // Page URL
    private const string PageUrl = "/admin/users";

    // Selectors
    private ILocator PageTitle => Page.Locator("h1");
    private ILocator AddUserButton => Page.Locator("button[data-testid='add-user-btn']");
    private ILocator SearchInput => Page.Locator("input[name='search']");
    private ILocator SearchButton => Page.Locator("button[data-testid='search-btn']");
    private ILocator UserTable => Page.Locator("table[data-testid='users-table']");
    private ILocator UserTableRows => Page.Locator("table[data-testid='users-table'] tbody tr");
    private ILocator NoDataMessage => Page.Locator("[data-testid='no-data-message']");
    private ILocator LoadingSpinner => Page.Locator("[data-testid='loading-spinner']");

    // Filter selectors
    private ILocator StatusFilter => Page.Locator("select[name='status']");
    private ILocator RoleFilter => Page.Locator("select[name='role']");
    private ILocator ApplyFiltersButton => Page.Locator("button[data-testid='apply-filters']");
    private ILocator ClearFiltersButton => Page.Locator("button[data-testid='clear-filters']");

    // Pagination selectors
    private ILocator PreviousPageButton => Page.Locator("button[data-testid='previous-page']");
    private ILocator NextPageButton => Page.Locator("button[data-testid='next-page']");
    private ILocator PageInfo => Page.Locator("[data-testid='page-info']");

    // User row actions (dynamic based on username)
    private ILocator GetEditButtonSelector(string username) => Page.Locator(
        $"tr[data-username='{username}'] button[data-action='edit']");

    private ILocator GetDeleteButtonSelector(string username) => Page.Locator(
        $"tr[data-username='{username}'] button[data-action='delete']");

    private ILocator GetViewButtonSelector(string username) => Page.Locator(
        $"tr[data-username='{username}'] button[data-action='view']");

    private ILocator GetUserRowSelector(string username) => Page.Locator(
        $"tr[data-username='{username}']");

    // Modal selectors
    private ILocator Modal => Page.Locator("[data-testid='user-modal']");
    private ILocator ModalTitle => Page.Locator("[data-testid='modal-title']");
    private ILocator ModalUsernameInput => Page.Locator("input[name='username']");
    private ILocator ModalEmailInput => Page.Locator("input[name='email']");
    private ILocator ModalFirstNameInput => Page.Locator("input[name='firstName']");
    private ILocator ModalLastNameInput => Page.Locator("input[name='lastName']");
    private ILocator ModalRoleSelect => Page.Locator("select[name='role']");
    private ILocator ModalStatusSelect => Page.Locator("select[name='status']");
    private ILocator ModalSaveButton => Page.Locator("button[data-testid='save-user-btn']");
    private ILocator ModalCancelButton => Page.Locator("button[data-testid='cancel-btn']");
    private ILocator ModalCloseButton => Page.Locator("button[data-testid='close-modal']");

    public async Task NavigateAsync()
    {
        Logger.Info("Navigating to User Management page");
        await NavigateToAsync(Settings.Environment.BaseUrl + PageUrl);
        await WaitForLoadStateAsync();
    }

    public async Task ClickAddUserAsync()
    {
        Logger.Info("Clicking Add User button");
        await ClickAsync(AddUserButton);
        await WaitForPageLoadAsync(Modal);
    }

    public async Task SearchUsersAsync(string searchTerm)
    {
        Logger.Info($"Searching for users: {searchTerm}");
        await TypeAsync(SearchInput, searchTerm);
        await ClickAsync(SearchButton);
        await WaitForPageLoadAsync();
    }

    public async Task FilterByStatusAsync(string status)
    {
        Logger.Info($"Filtering users by status: {status}");
        await SelectByLabelAsync(StatusFilter, status);
        await ClickAsync(ApplyFiltersButton);
        await WaitForPageLoadAsync();
    }

    public async Task FilterByRoleAsync(string role)
    {
        Logger.Info($"Filtering users by role: {role}");
        await SelectByLabelAsync(RoleFilter, role);
        await ClickAsync(ApplyFiltersButton);
        await WaitForPageLoadAsync();
    }

    public async Task ClearFiltersAsync()
    {
        Logger.Info("Clearing all filters");
        await ClickAsync(ClearFiltersButton);
        await WaitForPageLoadAsync();
    }

    public async Task<int> GetUserCountAsync()
    {
        return await GetElementCountAsync(UserTableRows);
    }

    public async Task<bool> IsUserDisplayedAsync(string username)
    {
        return await IsVisibleAsync(GetUserRowSelector(username), timeout: 5000);
    }

    public async Task ClickEditUserAsync(string username)
    {
        Logger.Info($"Clicking Edit button for user: {username}");
        await ClickAsync(GetEditButtonSelector(username));
        await WaitForPageLoadAsync(Modal);
    }

    public async Task ClickDeleteUserAsync(string username)
    {
        Logger.Info($"Clicking Delete button for user: {username}");
        await ClickAsync(GetDeleteButtonSelector(username));
    }

    public async Task ClickViewUserAsync(string username)
    {
        Logger.Info($"Clicking View button for user: {username}");
        await ClickAsync(GetViewButtonSelector(username));
        await WaitForPageLoadAsync(Modal);
    }

    public async Task ClickNextPageAsync()
    {
        Logger.Info("Navigating to next page");
        await ClickAsync(NextPageButton);
        await WaitForPageLoadAsync();
    }

    public async Task ClickPreviousPageAsync()
    {
        Logger.Info("Navigating to previous page");
        await ClickAsync(PreviousPageButton);
        await WaitForPageLoadAsync();
    }

    public async Task<string> GetPaginationInfoAsync()
    {
        return await GetTextAsync(PageInfo);
    }

    #region Modal Operations

    public async Task FillUserFormAsync(string username, string email, string firstName,
        string lastName, string role, string status)
    {
        Logger.Info($"Filling user form for: {username}");

        await TypeAsync(ModalUsernameInput, username);
        await TypeAsync(ModalEmailInput, email);
        await TypeAsync(ModalFirstNameInput, firstName);
        await TypeAsync(ModalLastNameInput, lastName);
        await SelectByLabelAsync(ModalRoleSelect, role);
        await SelectByLabelAsync(ModalStatusSelect, status);
    }

    public async Task ClickSaveUserAsync()
    {
        Logger.Info("Clicking Save button");
        await ClickAsync(ModalSaveButton);
        await WaitForPageLoadAsync(Modal);
    }

    public async Task ClickCancelAsync()
    {
        Logger.Info("Clicking Cancel button");
        await ClickAsync(ModalCancelButton);
        await WaitForPageLoadAsync(Modal);
    }

    public async Task CloseModalAsync()
    {
        Logger.Info("Closing modal");
        await ClickAsync(ModalCloseButton);
        await WaitForPageLoadAsync(Modal);
    }

    public async Task CreateUserAsync(string username, string email, string firstName,
        string lastName, string role, string status)
    {
        Logger.Info($"Creating new user: {username}");

        await ClickAddUserAsync();
        await FillUserFormAsync(username, email, firstName, lastName, role, status);
        await ClickSaveUserAsync();
    }

    public async Task EditUserAsync(string username, string newEmail, string newStatus)
    {
        Logger.Info($"Editing user: {username}");

        await ClickEditUserAsync(username);
        await TypeAsync(ModalEmailInput, newEmail);
        await SelectByLabelAsync(ModalStatusSelect, newStatus);
        await ClickSaveUserAsync();
    }

    #endregion

    #region Validations

    public async Task ValidatePageIsDisplayedAsync()
    {
        var title = await GetTextAsync(PageTitle);
        title.Should().Contain("User Management", "User Management page should be displayed");

        await IsVisibleAsync(UserTable);
    }

    public async Task ValidateUserExistsAsync(string username)
    {
        var isDisplayed = await IsUserDisplayedAsync(username);
        isDisplayed.Should().BeTrue($"User '{username}' should be displayed in the table");
    }

    public async Task ValidateUserDoesNotExistAsync(string username)
    {
        var isDisplayed = await IsUserDisplayedAsync(username);
        isDisplayed.Should().BeFalse($"User '{username}' should not be displayed in the table");
    }

    public async Task ValidateModalIsOpenAsync(string expectedTitle)
    {
        var isVisible = await IsVisibleAsync(Modal);
        isVisible.Should().BeTrue("User modal should be visible");

        var modalTitle = await GetTextAsync(ModalTitle);
        modalTitle.Should().Contain(expectedTitle, $"Modal title should contain '{expectedTitle}'");
    }

    public async Task ValidateNoUsersDisplayedAsync()
    {
        var isVisible = await IsVisibleAsync(NoDataMessage);
        isVisible.Should().BeTrue("No data message should be displayed");
    }

    #endregion
}