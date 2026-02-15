using Database.Configuration;
using Database.Models;

namespace Database.Repositories;

public class ProductRepository : BaseRepository
{
    public ProductRepository(DatabaseSettings settings) : base(settings)
    {
    }

    public async Task<IEnumerable<ProductModel>> GetAllProductsAsync()
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            ORDER BY Id";

        return await QueryAsync<ProductModel>(sql);
    }

    public async Task<ProductModel?> GetProductByIdAsync(int productId)
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE Id = @Id";

        return await QuerySingleOrDefaultAsync<ProductModel>(sql, new { Id = productId });
    }

    public async Task<ProductModel?> GetProductBySkuAsync(string sku)
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE Sku = @Sku";

        return await QuerySingleOrDefaultAsync<ProductModel>(sql, new { Sku = sku });
    }

    public async Task<int> CreateProductAsync(ProductModel product)
    {
        const string sql = @"
            INSERT INTO Products (Name, Description, Sku, Price, DiscountPrice, 
                                  StockQuantity, Category, Brand, Status, CreatedAt)
            VALUES (@Name, @Description, @Sku, @Price, @DiscountPrice, 
                    @StockQuantity, @Category, @Brand, @Status, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        var productId = await ExecuteScalarAsync<int>(sql, new
        {
            product.Name,
            product.Description,
            product.Sku,
            product.Price,
            product.DiscountPrice,
            product.StockQuantity,
            product.Category,
            product.Brand,
            product.Status,
            CreatedAt = DateTime.UtcNow
        });

        return productId;
    }

    public async Task<bool> UpdateProductAsync(ProductModel product)
    {
        const string sql = @"
            UPDATE Products
            SET Name = @Name,
                Description = @Description,
                Price = @Price,
                DiscountPrice = @DiscountPrice,
                StockQuantity = @StockQuantity,
                Category = @Category,
                Brand = @Brand,
                Status = @Status,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        var affectedRows = await ExecuteAsync(sql, new
        {
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.DiscountPrice,
            product.StockQuantity,
            product.Category,
            product.Brand,
            product.Status,
            UpdatedAt = DateTime.UtcNow
        });

        return affectedRows > 0;
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        const string sql = "DELETE FROM Products WHERE Id = @Id";
        var affectedRows = await ExecuteAsync(sql, new { Id = productId });
        return affectedRows > 0;
    }

    public async Task<IEnumerable<ProductModel>> GetProductsByCategoryAsync(string category)
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE Category = @Category
            ORDER BY Name";

        return await QueryAsync<ProductModel>(sql, new { Category = category });
    }

    public async Task<IEnumerable<ProductModel>> GetProductsByBrandAsync(string brand)
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE Brand = @Brand
            ORDER BY Name";

        return await QueryAsync<ProductModel>(sql, new { Brand = brand });
    }

    public async Task<bool> UpdateStockQuantityAsync(int productId, int quantity)
    {
        const string sql = @"
            UPDATE Products
            SET StockQuantity = @Quantity,
                UpdatedAt = @UpdatedAt
            WHERE Id = @Id";

        var affectedRows = await ExecuteAsync(sql, new
        {
            Id = productId,
            Quantity = quantity,
            UpdatedAt = DateTime.UtcNow
        });

        return affectedRows > 0;
    }

    public async Task<IEnumerable<ProductModel>> GetOutOfStockProductsAsync()
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE StockQuantity = 0
            ORDER BY Name";

        return await QueryAsync<ProductModel>(sql);
    }

    public async Task<IEnumerable<ProductModel>> GetProductsOnSaleAsync()
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE DiscountPrice IS NOT NULL AND DiscountPrice < Price
            ORDER BY Name";

        return await QueryAsync<ProductModel>(sql);
    }

    public async Task<IEnumerable<ProductModel>> SearchProductsAsync(string searchTerm)
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE Name LIKE @SearchTerm 
               OR Description LIKE @SearchTerm
               OR Sku LIKE @SearchTerm
            ORDER BY Name";

        return await QueryAsync<ProductModel>(sql, new { SearchTerm = $"%{searchTerm}%" });
    }

    public async Task<IEnumerable<ProductModel>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        const string sql = @"
            SELECT Id, Name, Description, Sku, Price, DiscountPrice, 
                   StockQuantity, Category, Brand, Status, CreatedAt, UpdatedAt
            FROM Products
            WHERE Price BETWEEN @MinPrice AND @MaxPrice
            ORDER BY Price";

        return await QueryAsync<ProductModel>(sql, new { MinPrice = minPrice, MaxPrice = maxPrice });
    }
}