using ApiServices.DTOs.Petstore;
using Core.API;
using Core.Constants;
using Core.Utilities;

namespace ApiServices.Services
{
    public class PetstoreUserServices : BaseApiService
    {
        public PetstoreUserServices(string? baseUrl = null) : base(baseUrl)
        {
        }

        public async Task<ApiResponse> CreateUserAsync(User user)
        {
            LogRequest("POST", PetstoreEndpoints.User.Create);

            var options = new RequestBuilder()
                .WithJsonBody(user)
                .Build();

            var response = await ApiClient.PostAsync(PetstoreEndpoints.User.Create, options);

            await ValidateAndReturnResponseAsync(response, "CreateUser");

            Logger.Info($"User created successfully: {user.Username}");
            return new ApiResponse
            {
                Code = LastStatusCode,
                Type = "success",
                Message = "User created successfully"
            };
        }

        public async Task<ApiResponse> CreateUsersWithArrayAsync(List<User> users)
        {
            LogRequest("POST", PetstoreEndpoints.User.CreateWithArray);

            var options = new RequestBuilder()
                .WithJsonBody(users)
                .Build();

            var response = await ApiClient.PostAsync(PetstoreEndpoints.User.CreateWithArray, options);
            await ValidateAndReturnResponseAsync(response, "CreateUsersWithArray");

            Logger.Info($"Created {users.Count} users via array.");
            return new ApiResponse
            {
                Code = LastStatusCode,
                Type = "success",
                Message = "Users created"
            };
        }

        public async Task<ApiResponse> CreateUsersWithListAsync(List<User> users)
        {
            LogRequest("POST", PetstoreEndpoints.User.CreateWithList);

            var options = new RequestBuilder()
                .WithJsonBody(users)
                .Build();

            var response = await ApiClient.PostAsync(PetstoreEndpoints.User.CreateWithList);

            await ValidateAndReturnResponseAsync(response, "CreateUsersWithList");

            Logger.Info($"Created {users.Count} users via list.");

            return new ApiResponse
            {
                Code = LastStatusCode,
                Type = "success",
                Message = "Users created"
            };
        }

        public async Task<string> LoginAsync(string username, string password)
        {
            LogRequest("GET", PetstoreEndpoints.User.Login);

            var options = new RequestBuilder()
                .AddQueryParameter("username", username)
                .AddQueryParameter("password", password)
                .Build();

            var response = await ApiClient.GetAsync(PetstoreEndpoints.User.Login, options);

            var body = await response.TextAsync();

            Logger.Info($"User logged in successfully: {username}");

            return body;
        }

        public async Task LogoutAsync()
        {
            LogRequest("GET", PetstoreEndpoints.User.Logout);

            var options = new RequestBuilder().Build();
            var response = await ApiClient.GetAsync(PetstoreEndpoints.User.Logout, options);

            await ValidateAndReturnResponseAsync(response, "Logout");

            Logger.Info($"User logged out successfully");
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.User.GetUserByUsername, username);
            LogRequest("GET", endpoint);

            var options = new RequestBuilder().Build();
            var response = await ApiClient.GetAsync(endpoint, options);

            var user = await DeserializeResponseAsync<User>(response, "GetUserByUsername");

            Logger.Info($"User retrieved {user.Username} (ID: {user.Id})");

            return user;
        }

        public async Task UpdateUserAsync(string username, User user)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.User.UpdateUserByUsername, username);
            LogRequest("PUT", endpoint);

            var options = new RequestBuilder()
                .WithJsonBody(user)
                .Build();

            var response = await ApiClient.PutAsync(endpoint, options);
            await ValidateAndReturnResponseAsync(response, "UpdateUser");

            Logger.Info($"User updated successfully: {username}");
        }

        public async Task DeleteUserAsync(string username)
        {
            var endpoint = PetstoreEndpoints.Format(PetstoreEndpoints.User.DeleteUserByUsername, username);
            LogRequest("DELETE", endpoint);

            var options = new RequestBuilder().Build();

            var response = await ApiClient.DeleteAsync(endpoint, options);

            await ValidateAndReturnResponseAsync(response, "DeleteUser");

            Logger.Info($"User deleted successfully: {username}");

        }
    }
}
