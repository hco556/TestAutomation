# ApiServices Project

## Overview

The ApiServices project provides a clean, maintainable service layer for API testing. It encapsulates API endpoints, request/response models (DTOs), and business logic for API interactions.

## Project Structure

```
ApiServices/
├── DTOs/
│   ├── Common/
│   │   └── ApiResponse.cs          # Generic response wrappers
│   ├── Auth/
│   │   └── AuthenticationDTOs.cs   # Authentication models
│   ├── Users/
│   │   └── UserDTOs.cs             # User management models
│   └── Products/
│       └── ProductDTOs.cs          # Product models
│
├── Services/
│   ├── AuthenticationService.cs    # Authentication operations
│   ├── UserService.cs              # User management operations
│   └── ProductService.cs           # Product management operations
│
├── BaseApiService.cs               # Base class for all services
├── ServiceFactory.cs               # Factory for creating services
└── ServiceUsageExamples.cs         # Documentation & examples
```

## Key Components

### BaseApiService

Base class that provides:
- Authentication token management
- Common request/response handling
- Automatic logging
- Error handling with custom `ApiException`
- Response validation and deserialization

### Services

Each service encapsulates a specific domain:

#### AuthenticationService
- Login/Logout
- Registration
- Token refresh
- Password management (change, forgot, reset)
- Token verification
- Get current user

#### UserService
- CRUD operations
- Search and filtering
- Pagination support
- Role assignment
- User activation/deactivation
- Email/username existence checks

#### ProductService
- CRUD operations
- Search and filtering
- Category and brand filtering
- Inventory management
- Featured products
- Products on sale
- Out of stock tracking

### DTOs (Data Transfer Objects)

Strongly-typed models for:
- Request payloads
- Response data
- Search criteria
- Pagination metadata
- Error responses

### ServiceFactory

Centralized service creation with:
- Shared authentication across services
- Automatic token injection
- Resource management
- Convenient extension methods

## Usage Examples

### Simple Login

```csharp
await using var authService = new AuthenticationService();
var loginResponse = await authService.LoginAsync("admin", "admin123");

Console.WriteLine($"Token: {loginResponse.AccessToken}");
```

### Using ServiceFactory

```csharp
await using var factory = new ServiceFactory();

// Login once
await factory.LoginAndSetTokenAsync("admin", "admin123");

// All services share the same auth token
var userService = factory.CreateUserService();
var productService = factory.CreateProductService();

var users = await userService.GetAllUsersAsync();
var products = await productService.GetAllProductsAsync();
```

### Complete User Workflow

```csharp
await using var factory = new ServiceFactory();
await factory.LoginAndSetTokenAsync("admin", "admin123");

var userService = factory.CreateUserService();

// Create user
var newUser = await userService.CreateUserAsync(new CreateUserRequest
{
    Username = "johndoe",
    Email = "john@example.com",
    Password = "SecurePass123!",
    FirstName = "John",
    LastName = "Doe"
});

// Update user
await userService.UpdateUserAsync(newUser.Id, new UpdateUserRequest
{
    PhoneNumber = "+1234567890"
});

// Assign roles
await userService.AssignRolesAsync(newUser.Id, new List<string> { "Admin" });

// Delete user
await userService.DeleteUserAsync(newUser.Id);
```

### Product Search

```csharp
var searchResults = await productService.SearchProductsAsync(new ProductSearchCriteria
{
    Category = "Electronics",
    MinPrice = 100,
    MaxPrice = 1000,
    InStock = true,
    Page = 1,
    PageSize = 20
});

foreach (var product in searchResults.Data)
{
    Console.WriteLine($"{product.Name}: ${product.Price}");
}
```

### Error Handling

```csharp
try
{
    var user = await userService.GetUserByIdAsync(999);
}
catch (ApiException ex)
{
    Console.WriteLine($"Status Code: {ex.StatusCode}");
    Console.WriteLine($"Error: {ex.Message}");
    Console.WriteLine($"Response: {ex.ResponseBody}");
}
```

## Design Principles

### Separation of Concerns
- **Services**: Business logic and API calls
- **DTOs**: Data structures
- **Core**: Low-level API client and infrastructure

### Single Responsibility
Each service handles one domain (Auth, Users, Products, etc.)

### DRY (Don't Repeat Yourself)
Common functionality in `BaseApiService`

### Type Safety
Strongly-typed DTOs prevent runtime errors

### Resource Management
Implements `IAsyncDisposable` for proper cleanup

### Logging
Automatic request/response logging via Core.Utilities.Logger

### Validation
Built-in validation using FluentAssertions

## Best Practices

### 1. Always use `await using` for proper disposal

```csharp
await using var service = new UserService();
// Service will be automatically disposed
```

### 2. Use ServiceFactory for multiple services

```csharp
await using var factory = new ServiceFactory();
await factory.LoginAndSetTokenAsync("user", "pass");

var service1 = factory.CreateUserService();
var service2 = factory.CreateProductService();
// Both services share authentication
```

### 3. Handle errors appropriately

```csharp
try
{
    var result = await service.SomeOperationAsync();
}
catch (ApiException ex)
{
    // API-specific error
    Logger.Error($"API error: {ex.StatusCode}");
}
catch (Exception ex)
{
    // Other errors
    Logger.Error($"Unexpected error: {ex.Message}");
}
```

### 4. Use DTOs for type safety

```csharp
// Good - type safe
var request = new CreateUserRequest
{
    Username = "john",
    Email = "john@example.com"
};

// Bad - anonymous objects
var request = new { username = "john", email = "john@example.com" };
```

## Adding New Services

To add a new service (e.g., OrderService):

1. **Create DTOs** in `DTOs/Orders/OrderDTOs.cs`
2. **Create Service** in `Services/OrderService.cs` extending `BaseApiService`
3. **Add to ServiceFactory** with a `CreateOrderService()` method
4. **Add examples** to `ServiceUsageExamples.cs`

Example:

```csharp
public class OrderService : BaseApiService
{
    private const string OrdersEndpoint = "/orders";

    public OrderService(string? baseUrl = null) : base(baseUrl) { }

    public async Task<Order> GetOrderByIdAsync(int orderId)
    {
        var options = GetAuthenticatedRequestBuilder().Build();
        var response = await ApiClient.GetAsync($"{OrdersEndpoint}/{orderId}", options);
        return await DeserializeResponseAsync<Order>(response, "GetOrderById");
    }
}
```

## Integration with Test Framework

This project is designed to be used in BDD tests with Reqnroll:

```gherkin
Scenario: User can create a new product
  Given I am authenticated as "admin"
  When I create a product with name "Test Product"
  Then the product should be created successfully
  And the product should have SKU "TEST-001"
```

```csharp
[Given(@"I am authenticated as ""(.*)""")]
public async Task GivenIAmAuthenticatedAs(string username)
{
    _factory = new ServiceFactory();
    await _factory.LoginAndSetTokenAsync(username, "password");
}

[When(@"I create a product with name ""(.*)""")]
public async Task WhenICreateProductWithName(string productName)
{
    var productService = _factory.CreateProductService();
    _createdProduct = await productService.CreateProductAsync(new CreateProductRequest
    {
        Name = productName,
        Sku = "TEST-001",
        Price = 99.99m
    });
}
```