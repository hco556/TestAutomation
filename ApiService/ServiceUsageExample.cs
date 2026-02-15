using ApiServices.Services;
using ApiServices.DTOs.Auth;
using ApiServices.DTOs.Users;
using ApiServices.DTOs.Products;

namespace ApiServices.Examples;

/// <summary>
/// Comprehensive examples of how to use the API Services layer
/// This class is for documentation purposes only
/// </summary>
public class ServiceUsageExamples
{
    // Example 1: Simple login using AuthenticationService
    public async Task Example1_SimpleLogin()
    {
        await using var authService = new AuthenticationService();

        var loginResponse = await authService.LoginAsync("admin", "admin123");

        Console.WriteLine($"Logged in successfully!");
        Console.WriteLine($"Access Token: {loginResponse.AccessToken}");
        Console.WriteLine($"User: {loginResponse.User.Username}");
        Console.WriteLine($"Token expires at: {loginResponse.ExpiresAt}");
    }

    // Example 2: Login with validation
    public async Task Example2_LoginWithValidation()
    {
        await using var authService = new AuthenticationService();

        var loginResponse = await authService.LoginWithValidationAsync("admin", "admin123");

        // The validation ensures:
        // - Response is successful (200 OK)
        // - Access token is present
        // - User information is present
        // - Username matches

        Console.WriteLine($"Login validated and successful!");
    }

    // Example 3: Using ServiceFactory for multiple services
    public async Task Example3_UsingServiceFactory()
    {
        await using var factory = new ServiceFactory();

        // Login and set shared token
        await factory.LoginAndSetTokenAsync("admin", "admin123");

        // Now all services will use the same authentication token
        var userService = factory.CreateUserService();
        var productService = factory.CreateProductService();

        // Both services are authenticated
        var users = await userService.GetAllUsersAsync();
        var products = await productService.GetAllProductsAsync();

        Console.WriteLine($"Retrieved {users.Data.Count} users and {products.Data.Count} products");
    }

    // Example 4: Complete user management workflow
    public async Task Example4_UserManagementWorkflow()
    {
        await using var factory = new ServiceFactory();
        await factory.LoginAndSetTokenAsync("admin", "admin123");

        var userService = factory.CreateUserService();

        // Create a new user
        var newUser = await userService.CreateUserAsync(new CreateUserRequest
        {
            Username = "johndoe",
            Email = "john.doe@example.com",
            Password = "SecurePass123!",
            FirstName = "John",
            LastName = "Doe",
            Roles = new List<string> { "User" }
        });

        Console.WriteLine($"Created user: {newUser.Username} (ID: {newUser.Id})");

        // Get the user by ID
        var user = await userService.GetUserByIdAsync(newUser.Id);
        Console.WriteLine($"Retrieved user: {user.Email}");

        // Update the user
        var updatedUser = await userService.UpdateUserAsync(newUser.Id, new UpdateUserRequest
        {
            PhoneNumber = "+1234567890",
            Status = UserStatus.Active
        });

        Console.WriteLine($"Updated user phone: {updatedUser.PhoneNumber}");

        // Assign roles
        await userService.AssignRolesAsync(newUser.Id, new List<string> { "User", "Manager" });

        // Check if email exists
        var emailExists = await userService.EmailExistsAsync("john.doe@example.com");
        Console.WriteLine($"Email exists: {emailExists}");

        // Delete the user
        await userService.DeleteUserAsync(newUser.Id);
        Console.WriteLine("User deleted successfully");
    }

    // Example 5: Product search and filtering
    public async Task Example5_ProductSearchAndFiltering()
    {
        await using var factory = new ServiceFactory();
        await factory.LoginAndSetTokenAsync("admin", "admin123");

        var productService = factory.CreateProductService();

        // Search products with various criteria
        var searchResults = await productService.SearchProductsAsync(new ProductSearchCriteria
        {
            Category = "Electronics",
            MinPrice = 100,
            MaxPrice = 1000,
            InStock = true,
            Page = 1,
            PageSize = 20,
            SortBy = "price",
            SortOrder = "asc"
        });

        Console.WriteLine($"Found {searchResults.Data.Count} products");
        Console.WriteLine($"Total products: {searchResults.Pagination.TotalCount}");
        Console.WriteLine($"Total pages: {searchResults.Pagination.TotalPages}");

        foreach (var product in searchResults.Data)
        {
            Console.WriteLine($"- {product.Name}: ${product.Price}");
        }
    }

    // Example 6: Product inventory management
    public async Task Example6_ProductInventoryManagement()
    {
        await using var factory = new ServiceFactory();
        await factory.LoginAndSetTokenAsync("admin", "admin123");

        var productService = factory.CreateProductService();

        // Create a product
        var product = await productService.CreateProductAsync(new CreateProductRequest
        {
            Name = "Wireless Headphones",
            Description = "High-quality wireless headphones with noise cancellation",
            Sku = "WH-1000",
            Price = 299.99m,
            DiscountPrice = 249.99m,
            StockQuantity = 50,
            Category = "Electronics",
            Brand = "TechBrand",
            Tags = new List<string> { "wireless", "audio", "electronics" }
        });

        Console.WriteLine($"Created product: {product.Name} (SKU: {product.Sku})");

        // Update inventory
        var updatedProduct = await productService.UpdateInventoryAsync(product.Id,
            new InventoryUpdateRequest
            {
                Quantity = -5, // Reduce by 5
                Reason = "Sale"
            });

        Console.WriteLine($"New stock quantity: {updatedProduct.StockQuantity}");

        // Get products on sale
        var saleProducts = await productService.GetProductsOnSaleAsync();
        Console.WriteLine($"Products on sale: {saleProducts.Count}");

        // Get out of stock products
        var outOfStockProducts = await productService.GetOutOfStockProductsAsync();
        Console.WriteLine($"Out of stock products: {outOfStockProducts.Count}");
    }

    // Example 7: Error handling
    public async Task Example7_ErrorHandling()
    {
        await using var userService = new UserService();

        try
        {
            // This will fail because we're not authenticated
            var users = await userService.GetAllUsersAsync();
        }
        catch (ApiException ex)
        {
            Console.WriteLine($"API Error: {ex.Message}");
            Console.WriteLine($"Status Code: {ex.StatusCode}");
            Console.WriteLine($"Response Body: {ex.ResponseBody}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    // Example 8: User registration and email verification workflow
    public async Task Example8_RegistrationWorkflow()
    {
        await using var authService = new AuthenticationService();

        // Register a new user
        var registerResponse = await authService.RegisterAsync(new RegisterRequest
        {
            Username = "newuser",
            Email = "newuser@example.com",
            Password = "SecurePass123!",
            ConfirmPassword = "SecurePass123!",
            FirstName = "New",
            LastName = "User"
        });

        Console.WriteLine($"User registered: {registerResponse.Username}");
        Console.WriteLine($"User ID: {registerResponse.UserId}");
        Console.WriteLine($"Requires email verification: {registerResponse.RequiresEmailVerification}");
    }

    // Example 9: Password management
    public async Task Example9_PasswordManagement()
    {
        await using var authService = new AuthenticationService();

        // Login first
        var loginResponse = await authService.LoginAsync("testuser", "oldPassword");

        // Change password
        await authService.ChangePasswordAsync(
            currentPassword: "oldPassword",
            newPassword: "NewSecurePass123!",
            confirmPassword: "NewSecurePass123!"
        );

        Console.WriteLine("Password changed successfully");

        // Forgot password (sends reset email)
        await authService.RequestPasswordResetAsync("testuser@example.com");
        Console.WriteLine("Password reset email sent");

        // Reset password with token (usually from email link)
        await authService.ResetPasswordAsync(
            token: "reset-token-from-email",
            newPassword: "AnotherNewPass123!",
            confirmPassword: "AnotherNewPass123!"
        );

        Console.WriteLine("Password reset successfully");
    }

    // Example 10: Token refresh
    public async Task Example10_TokenRefresh()
    {
        await using var authService = new AuthenticationService();

        var loginResponse = await authService.LoginAsync("testuser", "password");

        Console.WriteLine($"Access token expires at: {loginResponse.ExpiresAt}");

        // Later, when token is about to expire, refresh it
        var refreshedResponse = await authService.RefreshTokenAsync(loginResponse.RefreshToken);

        Console.WriteLine($"New access token expires at: {refreshedResponse.ExpiresAt}");
    }

    // Example 11: Manual service management (without factory)
    public async Task Example11_ManualServiceManagement()
    {
        await using var authService = new AuthenticationService();

        // Login to get token
        var loginResponse = await authService.LoginAsync("admin", "admin123");

        // Create user service and manually set token
        await using var userService = new UserService();
        userService.SetAuthToken(loginResponse.AccessToken);

        // Now userService is authenticated
        var users = await userService.GetAllUsersAsync();

        Console.WriteLine($"Retrieved {users.Data.Count} users");

        // Clear token when done
        userService.ClearAuthToken();
    }

    // Example 12: Pagination handling
    public async Task Example12_PaginationHandling()
    {
        await using var factory = new ServiceFactory();
        await factory.LoginAndSetTokenAsync("admin", "admin123");

        var userService = factory.CreateUserService();

        int currentPage = 1;
        int pageSize = 10;
        bool hasMorePages = true;

        while (hasMorePages)
        {
            var paginatedResponse = await userService.GetAllUsersAsync(currentPage, pageSize);

            Console.WriteLine($"Page {currentPage}/{paginatedResponse.Pagination.TotalPages}");
            Console.WriteLine($"Users on this page: {paginatedResponse.Data.Count}");

            foreach (var user in paginatedResponse.Data)
            {
                Console.WriteLine($"  - {user.Username} ({user.Email})");
            }

            hasMorePages = paginatedResponse.Pagination.HasNext;
            currentPage++;
        }
    }
}