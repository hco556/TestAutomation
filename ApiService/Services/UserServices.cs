using Core.API;
using Core.Utilities;
using ApiServices.DTOs.Users;
using ApiServices.DTOs.Common;

namespace ApiServices.Services;

public class UserService : BaseApiService
{
    private const string UsersEndpoint = "/users";

    public UserService(string? baseUrl = null) : base(baseUrl)
    {
    }

    public async Task<PaginatedResponse<User>> GetAllUsersAsync(int page = 1, int pageSize = 10)
    {
        LogRequest("GET", UsersEndpoint);

        var options = GetAuthenticatedRequestBuilder()
            .AddQueryParameter("page", page)
            .AddQueryParameter("pageSize", pageSize)
            .Build();

        var response = await ApiClient.GetAsync(UsersEndpoint, options);

        var paginatedResponse = await DeserializeResponseAsync<PaginatedResponse<User>>(response, "GetAllUsers");

        Logger.Info($"Retrieved {paginatedResponse.Data.Count} users (Page {page}/{paginatedResponse.Pagination.TotalPages})");

        return paginatedResponse;
    }

    public async Task<User> GetUserByIdAsync(int userId)
    {
        var endpoint = $"{UsersEndpoint}/{userId}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "GetUserById");

        Logger.Info($"Retrieved user: {user.Username} (ID: {user.Id})");

        return user;
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        LogRequest("POST", UsersEndpoint, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(UsersEndpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "CreateUser");

        Logger.Info($"User created successfully: {user.Username} (ID: {user.Id})");

        return user;
    }

    public async Task<User> UpdateUserAsync(int userId, UpdateUserRequest request)
    {
        var endpoint = $"{UsersEndpoint}/{userId}";
        LogRequest("PUT", endpoint, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PutAsync(endpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "UpdateUser");

        Logger.Info($"User updated successfully: {user.Username} (ID: {user.Id})");

        return user;
    }

    public async Task<User> PatchUserAsync(int userId, UpdateUserRequest request)
    {
        var endpoint = $"{UsersEndpoint}/{userId}";
        LogRequest("PATCH", endpoint, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PatchAsync(endpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "PatchUser");

        Logger.Info($"User patched successfully: {user.Username} (ID: {user.Id})");

        return user;
    }

    public async Task DeleteUserAsync(int userId)
    {
        var endpoint = $"{UsersEndpoint}/{userId}";
        LogRequest("DELETE", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.DeleteAsync(endpoint, options);

        await ValidateAndReturnResponseAsync(response, "DeleteUser");

        Logger.Info($"User deleted successfully (ID: {userId})");
    }

    public async Task<PaginatedResponse<User>> SearchUsersAsync(UserSearchCriteria criteria)
    {
        LogRequest("GET", $"{UsersEndpoint}/search", criteria);

        var builder = GetAuthenticatedRequestBuilder()
            .AddQueryParameter("page", criteria.Page)
            .AddQueryParameter("pageSize", criteria.PageSize)
            .AddQueryParameter("sortBy", criteria.SortBy)
            .AddQueryParameter("sortOrder", criteria.SortOrder);

        if (!string.IsNullOrEmpty(criteria.Username))
            builder.AddQueryParameter("username", criteria.Username);

        if (!string.IsNullOrEmpty(criteria.Email))
            builder.AddQueryParameter("email", criteria.Email);

        if (criteria.Status.HasValue)
            builder.AddQueryParameter("status", criteria.Status.Value.ToString());

        if (!string.IsNullOrEmpty(criteria.Role))
            builder.AddQueryParameter("role", criteria.Role);

        var options = builder.Build();

        var response = await ApiClient.GetAsync($"{UsersEndpoint}/search", options);

        var paginatedResponse = await DeserializeResponseAsync<PaginatedResponse<User>>(response, "SearchUsers");

        Logger.Info($"Search returned {paginatedResponse.Data.Count} users");

        return paginatedResponse;
    }

    public async Task<List<User>> GetUsersByStatusAsync(UserStatus status)
    {
        var endpoint = $"{UsersEndpoint}/status/{status}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var users = await DeserializeResponseAsync<List<User>>(response, "GetUsersByStatus");

        Logger.Info($"Retrieved {users.Count} users with status: {status}");

        return users;
    }

    public async Task<User> ActivateUserAsync(int userId)
    {
        var endpoint = $"{UsersEndpoint}/{userId}/activate";
        LogRequest("POST", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.PostAsync(endpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "ActivateUser");

        Logger.Info($"User activated: {user.Username} (ID: {user.Id})");

        return user;
    }

    public async Task<User> DeactivateUserAsync(int userId)
    {
        var endpoint = $"{UsersEndpoint}/{userId}/deactivate";
        LogRequest("POST", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.PostAsync(endpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "DeactivateUser");

        Logger.Info($"User deactivated: {user.Username} (ID: {user.Id})");

        return user;
    }

    public async Task<User> AssignRolesAsync(int userId, List<string> roles)
    {
        var endpoint = $"{UsersEndpoint}/{userId}/roles";
        LogRequest("POST", endpoint, roles);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(new { roles })
            .Build();

        var response = await ApiClient.PostAsync(endpoint, options);

        var user = await DeserializeResponseAsync<User>(response, "AssignRoles");

        Logger.Info($"Roles assigned to user {user.Username}: {string.Join(", ", roles)}");

        return user;
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        var endpoint = $"{UsersEndpoint}/check-username/{username}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var result = await DeserializeResponseAsync<Dictionary<string, bool>>(response, "UsernameExists");

        var exists = result.GetValueOrDefault("exists", false);
        Logger.Info($"Username '{username}' exists: {exists}");

        return exists;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        var endpoint = $"{UsersEndpoint}/check-email/{email}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var result = await DeserializeResponseAsync<Dictionary<string, bool>>(response, "EmailExists");

        var exists = result.GetValueOrDefault("exists", false);
        Logger.Info($"Email '{email}' exists: {exists}");

        return exists;
    }
}