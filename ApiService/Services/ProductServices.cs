using ApiServices.DTOs.Common;
using ApiServices.DTOs.Products;
using Core.API;
using Core.Utilities;
using Product = ApiServices.DTOs.Products.Product;

namespace ApiServices.Services;

public class ProductService : BaseApiService
{
    private const string ProductsEndpoint = "/products";

    public ProductService(string? baseUrl = null) : base(baseUrl)
    {
    }

    public async Task<PaginatedResponse<Product>> GetAllProductsAsync(int page = 1, int pageSize = 10)
    {
        LogRequest("GET", ProductsEndpoint);

        var options = GetAuthenticatedRequestBuilder()
            .AddQueryParameter("page", page)
            .AddQueryParameter("pageSize", pageSize)
            .Build();

        var response = await ApiClient.GetAsync(ProductsEndpoint, options);

        var paginatedResponse = await DeserializeResponseAsync<PaginatedResponse<Product>>(response, "GetAllProducts");

        Logger.Info($"Retrieved {paginatedResponse.Data.Count} products (Page {page}/{paginatedResponse.Pagination.TotalPages})");

        return paginatedResponse;
    }

    public async Task<Product> GetProductByIdAsync(int productId)
    {
        var endpoint = $"{ProductsEndpoint}/{productId}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var product = await DeserializeResponseAsync<Product>(response, "GetProductById");

        Logger.Info($"Retrieved product: {product.Name} (ID: {product.Id})");

        return product;
    }

    public async Task<Product> GetProductBySkuAsync(string sku)
    {
        var endpoint = $"{ProductsEndpoint}/sku/{sku}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var product = await DeserializeResponseAsync<Product>(response, "GetProductBySku");

        Logger.Info($"Retrieved product by SKU: {product.Name} (SKU: {product.Sku})");

        return product;
    }

    public async Task<Product> CreateProductAsync(CreateProductRequest request)
    {
        LogRequest("POST", ProductsEndpoint, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PostAsync(ProductsEndpoint, options);

        var product = await DeserializeResponseAsync<Product>(response, "CreateProduct");

        Logger.Info($"Product created successfully: {product.Name} (ID: {product.Id})");

        return product;
    }

    public async Task<Product> UpdateProductAsync(int productId, UpdateProductRequest request)
    {
        var endpoint = $"{ProductsEndpoint}/{productId}";
        LogRequest("PUT", endpoint, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PutAsync(endpoint, options);

        var product = await DeserializeResponseAsync<Product>(response, "UpdateProduct");

        Logger.Info($"Product updated successfully: {product.Name} (ID: {product.Id})");

        return product;
    }

    public async Task DeleteProductAsync(int productId)
    {
        var endpoint = $"{ProductsEndpoint}/{productId}";
        LogRequest("DELETE", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.DeleteAsync(endpoint, options);

        await ValidateAndReturnResponseAsync(response, "DeleteProduct");

        Logger.Info($"Product deleted successfully (ID: {productId})");
    }

    public async Task<PaginatedResponse<Product>> SearchProductsAsync(ProductSearchCriteria criteria)
    {
        LogRequest("GET", $"{ProductsEndpoint}/search", criteria);

        var builder = GetAuthenticatedRequestBuilder()
            .AddQueryParameter("page", criteria.Page)
            .AddQueryParameter("pageSize", criteria.PageSize)
            .AddQueryParameter("sortBy", criteria.SortBy)
            .AddQueryParameter("sortOrder", criteria.SortOrder);

        if (!string.IsNullOrEmpty(criteria.Name))
            builder.AddQueryParameter("name", criteria.Name);

        if (!string.IsNullOrEmpty(criteria.Category))
            builder.AddQueryParameter("category", criteria.Category);

        if (!string.IsNullOrEmpty(criteria.Brand))
            builder.AddQueryParameter("brand", criteria.Brand);

        if (criteria.MinPrice.HasValue)
            builder.AddQueryParameter("minPrice", criteria.MinPrice.Value);

        if (criteria.MaxPrice.HasValue)
            builder.AddQueryParameter("maxPrice", criteria.MaxPrice.Value);

        if (criteria.Status.HasValue)
            builder.AddQueryParameter("status", criteria.Status.Value.ToString());

        if (criteria.InStock.HasValue)
            builder.AddQueryParameter("inStock", criteria.InStock.Value);

        var options = builder.Build();

        var response = await ApiClient.GetAsync($"{ProductsEndpoint}/search", options);

        var paginatedResponse = await DeserializeResponseAsync<PaginatedResponse<Product>>(response, "SearchProducts");

        Logger.Info($"Search returned {paginatedResponse.Data.Count} products");

        return paginatedResponse;
    }

    public async Task<List<Product>> GetProductsByCategoryAsync(string category)
    {
        var endpoint = $"{ProductsEndpoint}/category/{category}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var products = await DeserializeResponseAsync<List<Product>>(response, "GetProductsByCategory");

        Logger.Info($"Retrieved {products.Count} products in category: {category}");

        return products;
    }

    public async Task<List<Product>> GetProductsByBrandAsync(string brand)
    {
        var endpoint = $"{ProductsEndpoint}/brand/{brand}";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var products = await DeserializeResponseAsync<List<Product>>(response, "GetProductsByBrand");

        Logger.Info($"Retrieved {products.Count} products from brand: {brand}");

        return products;
    }

    public async Task<Product> UpdateInventoryAsync(int productId, InventoryUpdateRequest request)
    {
        var endpoint = $"{ProductsEndpoint}/{productId}/inventory";
        LogRequest("PATCH", endpoint, request);

        var options = GetAuthenticatedRequestBuilder()
            .WithJsonBody(request)
            .Build();

        var response = await ApiClient.PatchAsync(endpoint, options);

        var product = await DeserializeResponseAsync<Product>(response, "UpdateInventory");

        Logger.Info($"Inventory updated for product {product.Name}: {product.StockQuantity} units");

        return product;
    }

    public async Task<List<Product>> GetFeaturedProductsAsync(int limit = 10)
    {
        var endpoint = $"{ProductsEndpoint}/featured";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder()
            .AddQueryParameter("limit", limit)
            .Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var products = await DeserializeResponseAsync<List<Product>>(response, "GetFeaturedProducts");

        Logger.Info($"Retrieved {products.Count} featured products");

        return products;
    }

    public async Task<List<Product>> GetProductsOnSaleAsync()
    {
        var endpoint = $"{ProductsEndpoint}/on-sale";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var products = await DeserializeResponseAsync<List<Product>>(response, "GetProductsOnSale");

        Logger.Info($"Retrieved {products.Count} products on sale");

        return products;
    }

    public async Task<List<Product>> GetOutOfStockProductsAsync()
    {
        var endpoint = $"{ProductsEndpoint}/out-of-stock";
        LogRequest("GET", endpoint);

        var options = GetAuthenticatedRequestBuilder().Build();

        var response = await ApiClient.GetAsync(endpoint, options);

        var products = await DeserializeResponseAsync<List<Product>>(response, "GetOutOfStockProducts");

        Logger.Info($"Retrieved {products.Count} out of stock products");

        return products;
    }
}