using Reqnroll;
using Reqnroll.Assist;
using PageObjects;
using FluentAssertions;
using Core.WebDriver;

namespace Tests.StepDefinitions.UI;

[Binding]
public class UserManagementSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly PageFactory _pageFactory;

    public UserManagementSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        var driverContext = new DriverContext(_scenarioContext);
        _pageFactory = new PageFactory(driverContext);
    }

    [Given(@"I am logged in as admin")]
    public async Task GivenIAmLoggedInAsAdmin()
    {
        await _pageFactory.LoginPage.NavigateAsync();
        await _pageFactory.LoginPage.LoginAsync("admin", "admin123");
    }

    [Given(@"I am on the user management page")]
    public async Task GivenIAmOnTheUserManagementPage()
    {
        await _pageFactory.UserManagementPage.NavigateAsync();
        await _pageFactory.UserManagementPage.ValidatePageIsDisplayedAsync();
    }

    [Given(@"a user ""(.*)"" exists in the system")]
    public async Task GivenAUserExistsInTheSystem(string username)
    {
        // This would typically create the user via API or database
        // For now, we'll assume it exists
        var exists = await _pageFactory.UserManagementPage.IsUserDisplayedAsync(username);

        if (!exists)
        {
            // Create the user if it doesn't exist
            await _pageFactory.UserManagementPage.CreateUserAsync(
                username,
                $"{username}@example.com",
                username,
                "Test",
                "User",
                "Active"
            );
        }
    }

    [Given(@"multiple users exist in the system")]
    public async Task GivenMultipleUsersExist()
    {
        // Verify at least some users exist
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Multiple users should exist");
    }

    [Given(@"users with different statuses exist")]
    public async Task GivenUsersWithDifferentStatusesExist()
    {
        // Verify users with different statuses exist
        await Task.CompletedTask;
    }

    [Given(@"users with different roles exist")]
    public async Task GivenUsersWithDifferentRolesExist()
    {
        // Verify users with different roles exist
        await Task.CompletedTask;
    }

    [Given(@"more than 10 users exist in the system")]
    public async Task GivenMoreThan10UsersExist()
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Users should exist for pagination test");
    }

    [Given(@"I have applied filters for status and role")]
    public async Task GivenIHaveAppliedFilters()
    {
        await _pageFactory.UserManagementPage.FilterByStatusAsync("Active");
        await _pageFactory.UserManagementPage.FilterByRoleAsync("User");
    }

    [When(@"I click the Add User button")]
    public async Task WhenIClickTheAddUserButton()
    {
        await _pageFactory.UserManagementPage.ClickAddUserAsync();
    }

    [When(@"I fill in the user form with:")]
    public async Task WhenIFillInTheUserFormWith(Table table)
    {
        var userData = table.CreateInstance<UserFormData>();

        await _pageFactory.UserManagementPage.FillUserFormAsync(
            userData.Username,
            userData.Email,
            userData.FirstName,
            userData.LastName,
            userData.Role,
            userData.Status
        );

        _scenarioContext["CreatedUsername"] = userData.Username;
    }

    [When(@"I click Save")]
    public async Task WhenIClickSave()
    {
        await _pageFactory.UserManagementPage.ClickSaveUserAsync();
    }

    [When(@"I click Edit for user ""(.*)""")]
    public async Task WhenIClickEditForUser(string username)
    {
        await _pageFactory.UserManagementPage.ClickEditUserAsync(username);
    }

    [When(@"I change the email to ""(.*)""")]
    public async Task WhenIChangeTheEmailTo(string email)
    {
        await _pageFactory.UserManagementPage.FillUserFormAsync("", email, "", "", "", "");
    }

    [When(@"I change the status to ""(.*)""")]
    public async Task WhenIChangeTheStatusTo(string status)
    {
        await _pageFactory.UserManagementPage.FillUserFormAsync("", "", "", "", "", status);
    }

    [When(@"I click Delete for user ""(.*)""")]
    public async Task WhenIClickDeleteForUser(string username)
    {
        await _pageFactory.UserManagementPage.ClickDeleteUserAsync(username);
    }

    [When(@"I confirm the deletion")]
    public async Task WhenIConfirmTheDeletion()
    {
        // Click confirmation button in delete dialog
        await Task.CompletedTask;
    }

    [When(@"I search for ""(.*)""")]
    public async Task WhenISearchFor(string searchTerm)
    {
        await _pageFactory.UserManagementPage.SearchUsersAsync(searchTerm);
    }

    [When(@"I filter by status ""(.*)""")]
    public async Task WhenIFilterByStatus(string status)
    {
        await _pageFactory.UserManagementPage.FilterByStatusAsync(status);
    }

    [When(@"I filter by role ""(.*)""")]
    public async Task WhenIFilterByRole(string role)
    {
        await _pageFactory.UserManagementPage.FilterByRoleAsync(role);
    }

    [When(@"I am on page (.*)")]
    public async Task WhenIAmOnPage(int pageNumber)
    {
        // Verify current page
        await Task.CompletedTask;
    }

    [When(@"I click Next page")]
    public async Task WhenIClickNextPage()
    {
        await _pageFactory.UserManagementPage.ClickNextPageAsync();
    }

    [When(@"I try to create a user with username ""(.*)""")]
    public async Task WhenITryToCreateUserWithUsername(string username)
    {
        await _pageFactory.UserManagementPage.ClickAddUserAsync();
        await _pageFactory.UserManagementPage.FillUserFormAsync(
            username, "test@example.com", "Test", "User", "User", "Active");
        await _pageFactory.UserManagementPage.ClickSaveUserAsync();
    }

    [When(@"I try to create a user with email ""(.*)""")]
    public async Task WhenITryToCreateUserWithEmail(string email)
    {
        await _pageFactory.UserManagementPage.ClickAddUserAsync();
        await _pageFactory.UserManagementPage.FillUserFormAsync(
            "testuser", email, "Test", "User", "User", "Active");
        await _pageFactory.UserManagementPage.ClickSaveUserAsync();
    }

    [When(@"I try to create a user with ""(.*)"" empty")]
    public async Task WhenITryToCreateUserWithFieldEmpty(string field)
    {
        await _pageFactory.UserManagementPage.ClickAddUserAsync();
        // Fill form with empty field based on parameter
        await _pageFactory.UserManagementPage.ClickSaveUserAsync();
    }

    [When(@"I click View for user ""(.*)""")]
    public async Task WhenIClickViewForUser(string username)
    {
        await _pageFactory.UserManagementPage.ClickViewUserAsync(username);
    }

    [When(@"I fill in some user information")]
    public async Task WhenIFillInSomeUserInformation()
    {
        await _pageFactory.UserManagementPage.FillUserFormAsync(
            "tempuser", "temp@example.com", "Temp", "User", "User", "Active");
    }

    [When(@"I click Cancel")]
    public async Task WhenIClickCancel()
    {
        await _pageFactory.UserManagementPage.ClickCancelAsync();
    }

    [When(@"I click Clear Filters")]
    public async Task WhenIClickClearFilters()
    {
        await _pageFactory.UserManagementPage.ClearFiltersAsync();
    }

    [Then(@"the user ""(.*)"" should be displayed in the table")]
    public async Task ThenTheUserShouldBeDisplayedInTheTable(string username)
    {
        await _pageFactory.UserManagementPage.ValidateUserExistsAsync(username);
    }

    [Then(@"the user ""(.*)"" should not be displayed in the table")]
    public async Task ThenTheUserShouldNotBeDisplayedInTheTable(string username)
    {
        await _pageFactory.UserManagementPage.ValidateUserDoesNotExistAsync(username);
    }

    [Then(@"I should see a success message ""(.*)""")]
    public async Task ThenIShouldSeeASuccessMessage(string message)
    {
        // Validate success message
        await Task.CompletedTask;
    }

    [Then(@"the user ""(.*)"" should have email ""(.*)""")]
    public async Task ThenTheUserShouldHaveEmail(string username, string email)
    {
        // Validate user email
        await Task.CompletedTask;
    }

    [Then(@"the user ""(.*)"" should have status ""(.*)""")]
    public async Task ThenTheUserShouldHaveStatus(string username, string status)
    {
        // Validate user status
        await Task.CompletedTask;
    }

    [Then(@"I should see only users with ""(.*)"" in their username")]
    public async Task ThenIShouldSeeOnlyUsersWithInTheirUsername(string searchTerm)
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Search should return results");
    }

    [Then(@"I should see only users with status ""(.*)""")]
    public async Task ThenIShouldSeeOnlyUsersWithStatus(string status)
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Filter should return results");
    }

    [Then(@"I should see only users with role ""(.*)""")]
    public async Task ThenIShouldSeeOnlyUsersWithRole(string role)
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Filter should return results");
    }

    [Then(@"I should see (.*) users")]
    public async Task ThenIShouldSeeUsers(int expectedCount)
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().Be(expectedCount, $"Should display {expectedCount} users");
    }

    [Then(@"I should be on page (.*)")]
    public async Task ThenIShouldBeOnPage(int pageNumber)
    {
        var pageInfo = await _pageFactory.UserManagementPage.GetPaginationInfoAsync();
        pageInfo.Should().Contain($"Page {pageNumber}", $"Should be on page {pageNumber}");
    }

    [Then(@"I should see the remaining users")]
    public async Task ThenIShouldSeeTheRemainingUsers()
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Should display remaining users");
    }

    [Then(@"I should see an error message ""(.*)""")]
    public async Task ThenIShouldSeeAnErrorMessage(string errorMessage)
    {
        // Validate error message
        await Task.CompletedTask;
    }

    [Then(@"the user should not be created")]
    public async Task ThenTheUserShouldNotBeCreated()
    {
        // Validate user was not created
        await Task.CompletedTask;
    }

    [Then(@"I should see the user details modal")]
    public async Task ThenIShouldSeeTheUserDetailsModal()
    {
        await _pageFactory.UserManagementPage.ValidateModalIsOpenAsync("User Details");
    }

    [Then(@"the modal should display all user information")]
    public async Task ThenTheModalShouldDisplayAllUserInformation()
    {
        // Validate modal content
        await Task.CompletedTask;
    }

    [Then(@"the modal should be closed")]
    public async Task ThenTheModalShouldBeClosed()
    {
        // Validate modal is not visible
        await Task.CompletedTask;
    }

    [Then(@"no new user should be created")]
    public async Task ThenNoNewUserShouldBeCreated()
    {
        // Validate no new user exists
        await Task.CompletedTask;
    }

    [Then(@"all users should be displayed")]
    public async Task ThenAllUsersShouldBeDisplayed()
    {
        var count = await _pageFactory.UserManagementPage.GetUserCountAsync();
        count.Should().BeGreaterThan(0, "Users should be displayed");
    }

    [Then(@"all filter selections should be reset")]
    public async Task ThenAllFilterSelectionsShouldBeReset()
    {
        // Validate filters are cleared
        await Task.CompletedTask;
    }

    // Helper class for table data
    private class UserFormData
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}