using Reqnroll;
using Reqnroll.Assist;
using ApiServices;
using ApiServices.Services;
using ApiServices.DTOs.Auth;
using FluentAssertions;

namespace Tests.StepDefinitions.API;

[Binding]
public class AuthenticationSteps
{
    private readonly ScenarioContext _scenarioContext;
    private ServiceFactory _serviceFactory = null!;
    private AuthenticationService _authService = null!;
    private LoginResponse? _loginResponse;
    private RegisterResponse? _registerResponse;
    private UserInfo? _currentUser;
    private bool _tokenValid;

    public AuthenticationSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario("API")]
    public void BeforeScenario()
    {
        _serviceFactory = _scenarioContext.Get<ServiceFactory>("ServiceFactory");
        _authService = _serviceFactory.CreateAuthenticationService();
    }

    [Given(@"I am authenticated as ""(.*)""")]
    public async Task GivenIAmAuthenticatedAs(string username)
    {
        _loginResponse = await _authService.LoginAsync(username, "admin123");
        _loginResponse.Should().NotBeNull();
        _loginResponse.AccessToken.Should().NotBeNullOrEmpty();

        _scenarioContext["LoginResponse"] = _loginResponse;
    }

    [Given(@"a user with username ""(.*)"" exists")]
    public async Task GivenAUserWithUsernameExists(string username)
    {
        // This would typically create the user or verify it exists
        await Task.CompletedTask;
    }

    [When(@"I send a login request with username ""(.*)"" and password ""(.*)""")]
    public async Task WhenISendALoginRequest(string username, string password)
    {
        try
        {
            _loginResponse = await _authService.LoginAsync(username, password);
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
            _scenarioContext["ErrorResponse"] = ex.ResponseBody;
        }
    }

    [When(@"I send a refresh token request")]
    public async Task WhenISendARefreshTokenRequest()
    {
        var previousLogin = _scenarioContext.Get<LoginResponse>("LoginResponse");

        try
        {
            _loginResponse = await _authService.RefreshTokenAsync(previousLogin.RefreshToken);
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
        }
    }

    [When(@"I send a get current user request")]
    public async Task WhenISendAGetCurrentUserRequest()
    {
        try
        {
            _currentUser = await _authService.GetCurrentUserAsync();
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
            _scenarioContext["ErrorResponse"] = ex.ResponseBody;
        }
    }

    [When(@"I send a get current user request without token")]
    public async Task WhenISendAGetCurrentUserRequestWithoutToken()
    {
        _authService.ClearAuthToken();

        try
        {
            _currentUser = await _authService.GetCurrentUserAsync();
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
            _scenarioContext["ErrorResponse"] = ex.ResponseBody;
        }
    }

    [When(@"I send a logout request")]
    public async Task WhenISendALogoutRequest()
    {
        try
        {
            await _authService.LogoutAsync();
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
        }
    }

    [When(@"I send a registration request with:")]
    public async Task WhenISendARegistrationRequestWith(Table table)
    {
        var registrationData = table.CreateInstance<RegistrationData>();

        var request = new RegisterRequest
        {
            Username = registrationData.Username,
            Email = registrationData.Email,
            Password = registrationData.Password,
            ConfirmPassword = registrationData.ConfirmPassword,
            FirstName = registrationData.FirstName,
            LastName = registrationData.LastName
        };

        try
        {
            _registerResponse = await _authService.RegisterAsync(request);
            _scenarioContext["StatusCode"] = 201;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
            _scenarioContext["ErrorResponse"] = ex.ResponseBody;
        }
    }

    [When(@"I send a registration request with username ""(.*)""")]
    public async Task WhenISendARegistrationRequestWithUsername(string username)
    {
        var request = new RegisterRequest
        {
            Username = username,
            Email = $"{username}@example.com",
            Password = "Password123!",
            ConfirmPassword = "Password123!",
            FirstName = "Test",
            LastName = "User"
        };

        try
        {
            _registerResponse = await _authService.RegisterAsync(request);
            _scenarioContext["StatusCode"] = 201;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
            _scenarioContext["ErrorResponse"] = ex.ResponseBody;
        }
    }

    [When(@"I send a registration request with password ""(.*)""")]
    public async Task WhenISendARegistrationRequestWithPassword(string password)
    {
        var request = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = password,
            ConfirmPassword = password,
            FirstName = "Test",
            LastName = "User"
        };

        try
        {
            _registerResponse = await _authService.RegisterAsync(request);
            _scenarioContext["StatusCode"] = 201;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
            _scenarioContext["ErrorResponse"] = ex.ResponseBody;
        }
    }

    [When(@"I send a verify token request")]
    public async Task WhenISendAVerifyTokenRequest()
    {
        try
        {
            _tokenValid = await _authService.VerifyTokenAsync();
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
        }
    }

    [When(@"I send a verify token request with invalid token")]
    public async Task WhenISendAVerifyTokenRequestWithInvalidToken()
    {
        _authService.SetAuthToken("invalid-token");

        try
        {
            _tokenValid = await _authService.VerifyTokenAsync();
            _scenarioContext["StatusCode"] = 200;
        }
        catch (ApiServices.ApiException ex)
        {
            _scenarioContext["StatusCode"] = ex.StatusCode;
        }
    }

    [Then(@"the response status code should be (.*)")]
    public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
    {
        var actualStatusCode = _scenarioContext.Get<int>("StatusCode");
        actualStatusCode.Should().Be(expectedStatusCode,
            $"Expected status code {expectedStatusCode} but got {actualStatusCode}");
    }

    [Then(@"the response should contain ""(.*)""")]
    public void ThenTheResponseShouldContain(string propertyName)
    {
        switch (propertyName.ToLower())
        {
            case "accesstoken":
                _loginResponse.Should().NotBeNull();
                _loginResponse!.AccessToken.Should().NotBeNullOrEmpty();
                break;
            case "refreshtoken":
                _loginResponse.Should().NotBeNull();
                _loginResponse!.RefreshToken.Should().NotBeNullOrEmpty();
                break;
            case "username":
                _currentUser.Should().NotBeNull();
                _currentUser!.Username.Should().NotBeNullOrEmpty();
                break;
            case "userid":
                _registerResponse.Should().NotBeNull();
                _registerResponse!.UserId.Should().BeGreaterThan(0);
                break;
            case "message":
                _registerResponse.Should().NotBeNull();
                _registerResponse!.Message.Should().NotBeNullOrEmpty();
                break;
        }
    }

    [Then(@"the response should contain a new ""(.*)""")]
    public void ThenTheResponseShouldContainANew(string propertyName)
    {
        var previousLogin = _scenarioContext.Get<LoginResponse>("LoginResponse");

        _loginResponse.Should().NotBeNull();
        _loginResponse!.AccessToken.Should().NotBeNullOrEmpty();
        _loginResponse.AccessToken.Should().NotBe(previousLogin.AccessToken,
            "New access token should be different from previous one");
    }

    [Then(@"the access token should not be empty")]
    public void ThenTheAccessTokenShouldNotBeEmpty()
    {
        _loginResponse.Should().NotBeNull();
        _loginResponse!.AccessToken.Should().NotBeNullOrEmpty();
    }

    [Then(@"the response should contain an error message")]
    public void ThenTheResponseShouldContainAnErrorMessage()
    {
        _scenarioContext.ContainsKey("ErrorResponse").Should().BeTrue();
        var errorResponse = _scenarioContext.Get<string>("ErrorResponse");
        errorResponse.Should().NotBeNullOrEmpty();
    }

    [Then(@"the username should be ""(.*)""")]
    public void ThenTheUsernameShouldBe(string expectedUsername)
    {
        _currentUser.Should().NotBeNull();
        _currentUser!.Username.Should().Be(expectedUsername);
    }

    [Then(@"the token should be invalidated")]
    public void ThenTheTokenShouldBeInvalidated()
    {
        // Token invalidation would be verified by attempting to use it
        // This is a placeholder for the validation logic
    }

    [Then(@"the response should indicate token is valid")]
    public void ThenTheResponseShouldIndicateTokenIsValid()
    {
        _tokenValid.Should().BeTrue("Token should be valid");
    }

    [Then(@"the response should indicate token is invalid")]
    public void ThenTheResponseShouldIndicateTokenIsInvalid()
    {
        _tokenValid.Should().BeFalse("Token should be invalid");
    }

    // Helper class for table data
    private class RegistrationData
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}