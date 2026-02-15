using Database;
using Database.Models;
using Database.Repositories;

namespace Database.Examples;

/// <summary>
/// Examples demonstrating database layer usage
/// </summary>
public class DatabaseUsageExamples
{
    // Example 1: Test database connection
    public void Example1_TestConnection()
    {
        var dbManager = DatabaseManager.Instance;
        var isConnected = dbManager.TestConnection();

        Console.WriteLine($"Database connection: {(isConnected ? "Success" : "Failed")}");
    }

    // Example 2: Get all users
    public async Task Example2_GetAllUsers()
    {
        var dbManager = DatabaseManager.Instance;
        var users = await dbManager.Users.GetAllUsersAsync();

        foreach (var user in users)
        {
            Console.WriteLine($"User: {user.Username} ({user.Email})");
        }
    }

    // Example 3: Get user by ID
    public async Task Example3_GetUserById()
    {
        var dbManager = DatabaseManager.Instance;
        var user = await dbManager.Users.GetUserByIdAsync(1);

        if (user != null)
        {
            Console.WriteLine($"Found user: {user.Username}");
        }
        else
        {
            Console.WriteLine("User not found");
        }
    }

    // Example 4: Create a new user
    public async Task Example4_CreateUser()
    {
        var dbManager = DatabaseManager.Instance;

        var newUser = new UserModel
        {
            Username = "johndoe",
            Email = "john.doe@example.com",
            FirstName = "John",
            LastName = "Doe",
            Status = "Active"
        };

        var userId = await dbManager.Users.CreateUserAsync(newUser);
        Console.WriteLine($"Created user with ID: {userId}");
    }

    // Example 5: Update user
    public async Task Example5_UpdateUser()
    {
        var dbManager = DatabaseManager.Instance;

        var user = await dbManager.Users.GetUserByIdAsync(1);
        if (user != null)
        {
            user.Email = "newemail@example.com";
            user.Status = "Inactive";

            var updated = await dbManager.Users.UpdateUserAsync(user);
            Console.WriteLine($"User updated: {updated}");
        }
    }

    // Example 6: Delete user
    public async Task Example6_DeleteUser()
    {
        var dbManager = DatabaseManager.Instance;
        var deleted = await dbManager.Users.DeleteUserAsync(1);
        Console.WriteLine($"User deleted: {deleted}");
    }

    // Example 7: Check if username exists
    public async Task Example7_CheckUsernameExists()
    {
        var dbManager = DatabaseManager.Instance;
        var exists = await dbManager.Users.UsernameExistsAsync("johndoe");
        Console.WriteLine($"Username exists: {exists}");
    }

    // Example 8: Search users
    public async Task Example8_SearchUsers()
    {
        var dbManager = DatabaseManager.Instance;
        var users = await dbManager.Users.SearchUsersAsync("john");

        Console.WriteLine($"Found {users.Count()} users matching 'john'");
        foreach (var user in users)
        {
            Console.WriteLine($"- {user.Username} ({user.Email})");
        }
    }

    // Example 9: Get paginated users
    public async Task Example9_GetPaginatedUsers()
    {
        var dbManager = DatabaseManager.Instance;
        var (users, totalCount) = await dbManager.Users.GetPaginatedUsersAsync(page: 1, pageSize: 10);

        Console.WriteLine($"Page 1 of users (Total: {totalCount})");
        foreach (var user in users)
        {
            Console.WriteLine($"- {user.Username}");
        }
    }

    // Example 10: Product operations
    public async Task Example10_ProductOperations()
    {
        var dbManager = DatabaseManager.Instance;

        // Create product
        var newProduct = new ProductModel
        {
            Name = "Wireless Mouse",
            Description = "Ergonomic wireless mouse",
            Sku = "WM-001",
            Price = 29.99m,
            DiscountPrice = 24.99m,
            StockQuantity = 100,
            Category = "Electronics",
            Brand = "TechBrand",
            Status = "Active"
        };

        var productId = await dbManager.Products.CreateProductAsync(newProduct);
        Console.WriteLine($"Created product with ID: {productId}");

        // Get product
        var product = await dbManager.Products.GetProductByIdAsync(productId);
        Console.WriteLine($"Retrieved product: {product?.Name}");

        // Update stock
        await dbManager.Products.UpdateStockQuantityAsync(productId, 95);
        Console.WriteLine("Updated stock quantity");

        // Search products
        var products = await dbManager.Products.SearchProductsAsync("mouse");
        Console.WriteLine($"Found {products.Count()} products");
    }

    // Example 11: Get products on sale
    public async Task Example11_GetProductsOnSale()
    {
        var dbManager = DatabaseManager.Instance;
        var saleProducts = await dbManager.Products.GetProductsOnSaleAsync();

        Console.WriteLine($"Products on sale: {saleProducts.Count()}");
        foreach (var product in saleProducts)
        {
            Console.WriteLine($"- {product.Name}: ${product.Price} → ${product.DiscountPrice}");
        }
    }

    // Example 12: Get out of stock products
    public async Task Example12_GetOutOfStockProducts()
    {
        var dbManager = DatabaseManager.Instance;
        var outOfStock = await dbManager.Products.GetOutOfStockProductsAsync();

        Console.WriteLine($"Out of stock products: {outOfStock.Count()}");
        foreach (var product in outOfStock)
        {
            Console.WriteLine($"- {product.Name} (SKU: {product.Sku})");
        }
    }

    // Example 13: Get products by price range
    public async Task Example13_GetProductsByPriceRange()
    {
        var dbManager = DatabaseManager.Instance;
        var products = await dbManager.Products.GetProductsByPriceRangeAsync(10, 50);

        Console.WriteLine($"Products between $10-$50: {products.Count()}");
        foreach (var product in products)
        {
            Console.WriteLine($"- {product.Name}: ${product.Price}");
        }
    }

    // Example 14: Using custom repository instance
    public async Task Example14_CustomRepository()
    {
        var dbManager = DatabaseManager.Instance;
        var customUserRepo = dbManager.CreateRepository<UserRepository>();

        var users = await customUserRepo.GetAllUsersAsync();
        Console.WriteLine($"Retrieved {users.Count()} users using custom repository");
    }

    // Example 15: Direct repository usage (without DatabaseManager)
    public async Task Example15_DirectRepositoryUsage()
    {
        var settings = DatabaseManager.Instance.GetSettings();
        var userRepo = new UserRepository(settings);

        var user = await userRepo.GetUserByIdAsync(1);
        Console.WriteLine($"User: {user?.Username}");
    }
}