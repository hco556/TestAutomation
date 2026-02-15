using Core.API;
using Core.Utilities;
using Core.Constants;
using ApiServices.DTOs.Auth;
using FluentAssertions;

namespace ApiServices.Services;

public class AuthenticationService : BaseApiService
{
    public AuthenticationService(string? baseUrl = null) : base(baseUrl)
    {
    }

    public async Task<LoginResponse> LoginAsync(string username, string password, bool rememberMe = false)
    {
        var request = new LoginRequest
        {
            Username = username,
            Password = password,
            RememberMe = rememberMe
        };

        LogRequest("POST", ApiEndpoints.Authentication.Login, request);

        var options = new RequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.Login, options);

        var loginResponse = await DeserializeResponseAsync<LoginResponse>(response, "Login");

        // Automatically set the auth token for subsequent requests
        SetAuthToken(loginResponse.AccessToken);

        Logger.Info($"User '{username}' logged in successfully. Token expires at {loginResponse.ExpiresAt}");

        return loginResponse;
    }

    public async Task<LoginResponse> LoginWithValidationAsync(string username, string password)
    {
        var request = new LoginRequest
        {
            Username = username,
            Password = password
        };

        var options = new RequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.Login, options);

        // Validate response
        ResponseValidator.ValidateIsSuccessful(response);
        ResponseValidator.ValidateStatusCode(response, 200);
        await ResponseValidator.ValidateJsonPropertyExistsAsync(response, "accessToken");
        await ResponseValidator.ValidateJsonPropertyExistsAsync(response, "user");

        var loginResponse = await DeserializeResponseAsync<LoginResponse>(response, "Login");

        // Additional validations
        loginResponse.AccessToken.Should().NotBeNullOrEmpty("Access token should be provided");
        loginResponse.User.Should().NotBeNull("User information should be provided");
        loginResponse.User.Username.Should().Be(username, "Username should match");

        SetAuthToken(loginResponse.AccessToken);

        return loginResponse;
    }

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest)
    {
        LogRequest("POST", ApiEndpoints.Authentication.Register, registerRequest);

        var options = new RequestBuilder()
            .WithJsonBody(registerRequest)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.Register, options);

        var registerResponse = await DeserializeResponseAsync<RegisterResponse>(response, "Register");

        Logger.Info($"User '{registerRequest.Username}' registered successfully with ID: {registerResponse.UserId}");

        return registerResponse;
    }

    public async Task<LoginResponse> RefreshTokenAsync(string refreshToken)
    {
        var request = new RefreshTokenRequest
        {
            RefreshToken = refreshToken
        };

        LogRequest("POST", ApiEndpoints.Authentication.RefreshToken, request);

        var options = new RequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.RefreshToken, options);

        var loginResponse = await DeserializeResponseAsync<LoginResponse>(response, "RefreshToken");

        SetAuthToken(loginResponse.AccessToken);

        Logger.Info("Token refreshed successfully");

        return loginResponse;
    }

    public async Task LogoutAsync()
    {
        LogRequest("POST", ApiEndpoints.Authentication.Logout);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.Logout, options);

        await ValidateAndReturnResponseAsync(response, "Logout");

        ClearAuthToken();

        Logger.Info("User logged out successfully");
    }

    public async Task RequestPasswordResetAsync(string email)
    {
        var request = new ForgotPasswordRequest
        {
            Email = email
        };

        LogRequest("POST", ApiEndpoints.Authentication.ForgotPassword, request);

        var options = new RequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.ForgotPassword, options);

        await ValidateAndReturnResponseAsync(response, "RequestPasswordReset");

        Logger.Info($"Password reset requested for email: {email}");
    }

    public async Task ResetPasswordAsync(string token, string newPassword, string confirmPassword)
    {
        var request = new ResetPasswordRequest
        {
            Token = token,
            NewPassword = newPassword,
            ConfirmPassword = confirmPassword
        };

        LogRequest("POST", ApiEndpoints.Authentication.ResetPassword, request);

        var options = new RequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.ResetPassword, options);

        await ValidateAndReturnResponseAsync(response, "ResetPassword");

        Logger.Info("Password reset successfully");
    }

    public async Task ChangePasswordAsync(string currentPassword, string newPassword, string confirmPassword)
    {
        var request = new ChangePasswordRequest
        {
            CurrentPassword = currentPassword,
            NewPassword = newPassword,
            ConfirmPassword = confirmPassword
        };

        LogRequest("POST", ApiEndpoints.Authentication.ChangePassword, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ApiEndpoints.Authentication.ChangePassword, options);

        await ValidateAndReturnResponseAsync(response, "ChangePassword");

        Logger.Info("Password changed successfully");
    }

    public async Task<bool> VerifyTokenAsync()
    {
        try
        {
            LogRequest("GET", ApiEndpoints.Authentication.VerifyToken);

            var options = GetAuthenticatedRequestBuilder().Build();

            var response = await ApiClient.GetAsync(ApiEndpoints.Authentication.VerifyToken, options);

            Logger.Info($"Token verification result: {response.Ok}");

            return response.Ok;
        }
        catch (Exception ex)
        {
            Logger.Error($"Token verification failed: {ex.Message}");
            return false;
        }
    }

    public async Task<UserInfo> GetCurrentUserAsync()
    {
        LogRequest("GET", ApiEndpoints.Authentication.CurrentUser);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(ApiEndpoints.Authentication.CurrentUser, options);

        var userInfo = await DeserializeResponseAsync<UserInfo>(response, "GetCurrentUser");

        Logger.Info($"Retrieved current user: {userInfo.Username} (ID: {userInfo.Id})");

        return userInfo;
    }
}