using ApiServices.Services;
using Core.Configuration;

namespace ApiServices;

public class ServiceFactory : IAsyncDisposable
{
    private readonly string? _baseUrl;
    private readonly List<IAsyncDisposable> _services = new();
    private string? _sharedAuthToken;

    public ServiceFactory(string? baseUrl = null)
    {
        _baseUrl = baseUrl ?? ConfigurationManager.Instance.GetSettings().Environment.ApiBaseUrl;
    }

    public void SetSharedAuthToken(string token)
    {
        _sharedAuthToken = token;
    }

    public void ClearSharedAuthToken()
    {
        _sharedAuthToken = null;
    }

    public AuthenticationService CreateAuthenticationService()
    {
        var service = new AuthenticationService(_baseUrl);

        if (!string.IsNullOrEmpty(_sharedAuthToken))
        {
            service.SetAuthToken(_sharedAuthToken);
        }

        _services.Add(service);
        return service;
    }

    public UserService CreateUserService()
    {
        var service = new UserService(_baseUrl);

        if (!string.IsNullOrEmpty(_sharedAuthToken))
        {
            service.SetAuthToken(_sharedAuthToken);
        }

        _services.Add(service);
        return service;
    }

    public ProductService CreateProductService()
    {
        var service = new ProductService(_baseUrl);

        if (!string.IsNullOrEmpty(_sharedAuthToken))
        {
            service.SetAuthToken(_sharedAuthToken);
        }

        _services.Add(service);
        return service;
    }

    public PetstorePetServices CreatePetstorePetService()
    {
        var service = new PetstorePetServices(_baseUrl);
        if (!string.IsNullOrEmpty(_sharedAuthToken))
        {
            service.SetAuthToken(_sharedAuthToken);
        }
        _services.Add(service);
        return service;
    }

    public PetStoreStoreServices CreatePetstoreStoreService()
    {
        var service = new PetStoreStoreServices(_baseUrl);
        if (!string.IsNullOrEmpty(_sharedAuthToken))
        {
            service.SetAuthToken(_sharedAuthToken);
        }
        _services.Add(service);
        return service;
    }

    public PetstoreUserServices CreatePetstoreUserService()
    {
        var service = new PetstoreUserServices(_baseUrl);
        if (!string.IsNullOrEmpty(_sharedAuthToken))
        {
            service.SetAuthToken(_sharedAuthToken);
        }
        _services.Add(service);
        return service;
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var service in _services)
        {
            await service.DisposeAsync();
        }
        _services.Clear();
    }
}

public static class ServiceFactoryExtensions
{
    public static async Task<string> LoginAndSetTokenAsync(
        this ServiceFactory factory,
        string username,
        string password)
    {
        var authService = factory.CreateAuthenticationService();
        var loginResponse = await authService.LoginAsync(username, password);

        factory.SetSharedAuthToken(loginResponse.AccessToken);

        return loginResponse.AccessToken;
    }
}