# Database Project

## Overview

The Database project provides a clean, efficient data access layer for test automation. Built on **Dapper** (lightweight ORM), it supports multiple database providers and follows the Repository pattern.

## Features

✅ **Multiple Database Support** - SQL Server, PostgreSQL, MySQL  
✅ **Repository Pattern** - Clean separation of data access logic  
✅ **Dapper ORM** - Fast, lightweight, and efficient  
✅ **Connection Pooling** - Automatic connection management  
✅ **Retry Logic** - Configurable retry on connection failures  
✅ **Transaction Support** - ACID compliant transactions  
✅ **Logging Integration** - Automatic query logging via Core.Utilities  
✅ **Type Safety** - Strongly-typed models and queries  

## Project Structure

```
Database/
├── Configuration/
│   └── DatabaseSettings.cs        # Database configuration
│
├── Connection/
│   └── DbConnectionFactory.cs     # Connection creation & management
│
├── Models/
│   ├── UserModel.cs               # User database model
│   └── ProductModel.cs            # Product database model
│
├── Repositories/
│   ├── BaseRepository.cs          # Base repository with common operations
│   ├── UserRepository.cs          # User-specific operations
│   └── ProductRepository.cs       # Product-specific operations
│
├── SQL/
│   └── schema.sql                 # Database schema & sample data
│
├── DatabaseManager.cs             # Central database manager
└── DatabaseUsageExamples.cs       # Usage examples
```

## Configuration

### appsettings.json

```json
{
  "DatabaseSettings": {
    "Provider": "SqlServer",
    "ConnectionString": "Server=localhost;Database=TestDB;User Id=sa;Password=YourPassword;",
    "CommandTimeout": 30,
    "EnableLogging": true,
    "EnableRetry": true,
    "MaxRetryAttempts": 3,
    "RetryDelayMilliseconds": 1000
  }
}
```

### Supported Providers

- **SqlServer** - Microsoft SQL Server
- **PostgreSQL** - PostgreSQL database
- **MySQL** - MySQL/MariaDB database

### Connection Strings

**SQL Server:**
```
Server=localhost;Database=TestDB;User Id=sa;Password=Pass123;TrustServerCertificate=True;
```

**PostgreSQL:**
```
Host=localhost;Database=testdb;Username=postgres;Password=Pass123;
```

**MySQL:**
```
Server=localhost;Database=testdb;Uid=root;Pwd=Pass123;
```

## Usage

### 1. Test Connection

```csharp
var dbManager = DatabaseManager.Instance;
var isConnected = dbManager.TestConnection();

if (isConnected)
{
    Console.WriteLine("Database connected successfully!");
}
```

### 2. Get All Users

```csharp
var dbManager = DatabaseManager.Instance;
var users = await dbManager.Users.GetAllUsersAsync();

foreach (var user in users)
{
    Console.WriteLine($"{user.Username} - {user.Email}");
}
```

### 3. Get User by ID

```csharp
var user = await dbManager.Users.GetUserByIdAsync(1);

if (user != null)
{
    Console.WriteLine($"Found: {user.Username}");
}
```

### 4. Create User

```csharp
var newUser = new UserModel
{
    Username = "johndoe",
    Email = "john@example.com",
    FirstName = "John",
    LastName = "Doe",
    Status = "Active"
};

var userId = await dbManager.Users.CreateUserAsync(newUser);
Console.WriteLine($"Created user with ID: {userId}");
```

### 5. Update User

```csharp
var user = await dbManager.Users.GetUserByIdAsync(1);

if (user != null)
{
    user.Email = "newemail@example.com";
    await dbManager.Users.UpdateUserAsync(user);
}
```

### 6. Delete User

```csharp
var deleted = await dbManager.Users.DeleteUserAsync(1);
Console.WriteLine($"User deleted: {deleted}");
```

### 7. Search Users

```csharp
var users = await dbManager.Users.SearchUsersAsync("john");

foreach (var user in users)
{
    Console.WriteLine($"- {user.Username}");
}
```

### 8. Pagination

```csharp
var (users, totalCount) = await dbManager.Users.GetPaginatedUsersAsync(
    page: 1, 
    pageSize: 10
);

Console.WriteLine($"Showing 10 of {totalCount} users");
```

### 9. Product Operations

```csharp
// Create product
var product = new ProductModel
{
    Name = "Wireless Mouse",
    Sku = "WM-001",
    Price = 29.99m,
    StockQuantity = 100,
    Category = "Electronics",
    Brand = "TechBrand"
};

var productId = await dbManager.Products.CreateProductAsync(product);

// Search products
var products = await dbManager.Products.SearchProductsAsync("mouse");

// Get products on sale
var saleProducts = await dbManager.Products.GetProductsOnSaleAsync();

// Get out of stock
var outOfStock = await dbManager.Products.GetOutOfStockProductsAsync();
```

## BaseRepository Methods

The `BaseRepository` provides common database operations:

### Query Methods

| Method | Description |
|--------|-------------|
| `QueryAsync<T>()` | Execute query and return multiple results |
| `QuerySingleOrDefaultAsync<T>()` | Return single result or null |
| `QueryFirstOrDefaultAsync<T>()` | Return first result or null |
| `ExecuteAsync()` | Execute command (INSERT/UPDATE/DELETE) |
| `ExecuteScalarAsync<T>()` | Execute and return single value |
| `ExecuteTransactionAsync()` | Execute multiple operations in transaction |

### Example: Custom Query

```csharp
public async Task<IEnumerable<UserModel>> GetActiveUsersAsync()
{
    const string sql = "SELECT * FROM Users WHERE Status = @Status";
    return await QueryAsync<UserModel>(sql, new { Status = "Active" });
}
```

## Creating Custom Repositories

### 1. Create Model

```csharp
public class OrderModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### 2. Create Repository

```csharp
public class OrderRepository : BaseRepository
{
    public OrderRepository(DatabaseSettings settings) : base(settings) { }

    public async Task<IEnumerable<OrderModel>> GetUserOrdersAsync(int userId)
    {
        const string sql = @"
            SELECT Id, UserId, TotalAmount, Status, CreatedAt
            FROM Orders
            WHERE UserId = @UserId
            ORDER BY CreatedAt DESC";

        return await QueryAsync<OrderModel>(sql, new { UserId = userId });
    }

    public async Task<int> CreateOrderAsync(OrderModel order)
    {
        const string sql = @"
            INSERT INTO Orders (UserId, TotalAmount, Status, CreatedAt)
            VALUES (@UserId, @TotalAmount, @Status, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        return await ExecuteScalarAsync<int>(sql, order) ?? 0;
    }
}
```

### 3. Add to DatabaseManager

```csharp
public class DatabaseManager
{
    private OrderRepository? _orderRepository;

    public OrderRepository Orders
    {
        get
        {
            _orderRepository ??= new OrderRepository(_settings);
            return _orderRepository;
        }
    }
}
```

## Transaction Example

```csharp
await ExecuteTransactionAsync(async (connection, transaction) =>
{
    // Operation 1
    await connection.ExecuteAsync(
        "INSERT INTO Orders (UserId, Total) VALUES (@UserId, @Total)",
        new { UserId = 1, Total = 100 },
        transaction
    );

    // Operation 2
    await connection.ExecuteAsync(
        "UPDATE Users SET LastOrderDate = @Date WHERE Id = @UserId",
        new { Date = DateTime.UtcNow, UserId = 1 },
        transaction
    );

    // Both operations commit together or rollback on error
});
```

## Best Practices

### 1. Always use parameters to prevent SQL injection

```csharp
// Good ✅
var user = await QuerySingleOrDefaultAsync<UserModel>(
    "SELECT * FROM Users WHERE Username = @Username",
    new { Username = username }
);

// Bad ❌
var user = await QuerySingleOrDefaultAsync<UserModel>(
    $"SELECT * FROM Users WHERE Username = '{username}'"
);
```

### 2. Use async/await consistently

```csharp
// Good ✅
var users = await dbManager.Users.GetAllUsersAsync();

// Bad ❌
var users = dbManager.Users.GetAllUsersAsync().Result;
```

### 3. Handle null results

```csharp
var user = await dbManager.Users.GetUserByIdAsync(id);

if (user == null)
{
    // Handle not found
    throw new NotFoundException($"User {id} not found");
}
```

### 4. Use transactions for related operations

```csharp
await ExecuteTransactionAsync(async (conn, trans) =>
{
    // Create user
    await conn.ExecuteAsync(insertUserSql, userData, trans);
    
    // Create user profile
    await conn.ExecuteAsync(insertProfileSql, profileData, trans);
});
```

## Database Setup

### 1. Create Database

Run the `SQL/schema.sql` script to create tables and sample data:

```bash
# SQL Server
sqlcmd -S localhost -U sa -P YourPassword -i schema.sql

# PostgreSQL
psql -h localhost -U postgres -d testdb -f schema.sql

# MySQL
mysql -h localhost -u root -p testdb < schema.sql
```

### 2. Update Connection String

Update `appsettings.json` with your database credentials.

### 3. Test Connection

```csharp
var dbManager = DatabaseManager.Instance;
var connected = dbManager.TestConnection();
```

## Integration with Tests

### In Step Definitions

```csharp
[Given(@"user ""(.*)"" exists in database")]
public async Task GivenUserExistsInDatabase(string username)
{
    var user = await DatabaseManager.Instance.Users
        .GetUserByUsernameAsync(username);
    
    user.Should().NotBeNull($"User '{username}' should exist");
}

[Then(@"user ""(.*)"" should be created in database")]
public async Task ThenUserShouldBeCreatedInDatabase(string username)
{
    var user = await DatabaseManager.Instance.Users
        .GetUserByUsernameAsync(username);
    
    user.Should().NotBeNull();
    user.Status.Should().Be("Active");
}
```

## See Also

- [DatabaseUsageExamples.cs](DatabaseUsageExamples.cs) - Comprehensive usage examples
- [SQL/schema.sql](SQL/schema.sql) - Database schema and sample data