using Core.Utilities;
using Core.WebDriver;
using FluentAssertions;
using Microsoft.Playwright;

namespace PageObjects.Pages;

public class ProductPage : BasePage
{
    public ProductPage(DriverContext driverContext) : base(driverContext)
    {
    }
    private string GetPageUrl(int productId) => $"/products/{productId}";

    // Selectors
    private ILocator ProductName => Page.Locator("h1[data-testid='product-name']");
    private ILocator ProductPrice => Page.Locator("[data-testid='product-price']");
    private ILocator ProductDiscountPrice => Page.Locator("[data-testid='discount-price']");
    private ILocator ProductDescription => Page.Locator("[data-testid='product-description']");
    private ILocator ProductSku => Page.Locator("[data-testid='product-sku']");
    private ILocator ProductCategory => Page.Locator("[data-testid='product-category']");
    private ILocator ProductBrand => Page.Locator("[data-testid='product-brand']");
    private ILocator ProductStock => Page.Locator("[data-testid='product-stock']");
    private ILocator ProductImage => Page.Locator("img[data-testid='product-image']");
    private ILocator ProductImageThumbnails => Page.Locator("[data-testid='image-thumbnail']");

    // Actions
    private ILocator QuantityInput => Page.Locator("input[name='quantity']");
    private ILocator IncreaseQuantityButton => Page.Locator("button[data-testid='increase-quantity']");
    private ILocator DecreaseQuantityButton => Page.Locator("button[data-testid='decrease-quantity']");
    private ILocator AddToCartButton => Page.Locator("button[data-testid='add-to-cart']");
    private ILocator BuyNowButton => Page.Locator("button[data-testid='buy-now']");
    private ILocator AddToWishlistButton => Page.Locator("button[data-testid='add-to-wishlist']");

    // Tabs
    private ILocator DescriptionTab => Page.Locator("button[data-tab='description']");
    private ILocator SpecificationsTab => Page.Locator("button[data-tab='specifications']");
    private ILocator ReviewsTab => Page.Locator("button[data-tab='reviews']");

    // Reviews
    private ILocator ReviewsList => Page.Locator("[data-testid='reviews-list']");
    private ILocator ReviewItems => Page.Locator("[data-testid='review-item']");
    private ILocator AverageRating => Page.Locator("[data-testid='average-rating']");
    private ILocator TotalReviews => Page.Locator("[data-testid='total-reviews']");
    private ILocator WriteReviewButton => Page.Locator("button[data-testid='write-review']");

    // Messages
    private ILocator OutOfStockMessage => Page.Locator("[data-testid='out-of-stock']");
    private ILocator AddedToCartMessage => Page.Locator("[data-testid='added-to-cart-message']");
    private ILocator ErrorMessage => Page.Locator("[data-testid='error-message']");

    public async Task NavigateAsync(int productId)
    {
        Logger.Info($"Navigating to Product page: {productId}");
        await NavigateToAsync(Settings.Environment.BaseUrl + GetPageUrl(productId));
        await WaitForLoadStateAsync();
    }

    #region Product Information

    public async Task<string> GetProductNameAsync()
    {
        return await GetTextAsync(ProductName);
    }

    public async Task<string> GetProductPriceAsync()
    {
        return await GetTextAsync(ProductPrice);
    }

    public async Task<string> GetDiscountPriceAsync()
    {
        return await GetTextAsync(ProductDiscountPrice);
    }

    public async Task<string> GetProductDescriptionAsync()
    {
        return await GetTextAsync(ProductDescription);
    }

    public async Task<string> GetProductSkuAsync()
    {
        return await GetTextAsync(ProductSku);
    }

    public async Task<string> GetProductCategoryAsync()
    {
        return await GetTextAsync(ProductCategory);
    }

    public async Task<string> GetProductBrandAsync()
    {
        return await GetTextAsync(ProductBrand);
    }

    public async Task<string> GetStockQuantityAsync()
    {
        return await GetTextAsync(ProductStock);
    }

    public async Task<bool> IsOnSaleAsync()
    {
        return await IsVisibleAsync(ProductDiscountPrice);
    }

    public async Task<bool> IsOutOfStockAsync()
    {
        return await IsVisibleAsync(OutOfStockMessage);
    }

    #endregion

    #region Product Actions

    public async Task SetQuantityAsync(int quantity)
    {
        Logger.Info($"Setting quantity to: {quantity}");
        await TypeAsync(QuantityInput, quantity.ToString());
    }

    public async Task IncreaseQuantityAsync()
    {
        Logger.Info("Increasing quantity");
        await ClickAsync(IncreaseQuantityButton);
    }

    public async Task DecreaseQuantityAsync()
    {
        Logger.Info("Decreasing quantity");
        await ClickAsync(DecreaseQuantityButton);
    }

    public async Task<int> GetQuantityAsync()
    {
        var value = await GetValueAsync(QuantityInput);
        return int.TryParse(value, out var quantity) ? quantity : 0;
    }

    public async Task ClickAddToCartAsync()
    {
        Logger.Info("Clicking Add to Cart button");
        await ClickAsync(AddToCartButton);
    }

    public async Task AddToCartAsync(int quantity = 1)
    {
        Logger.Info($"Adding {quantity} item(s) to cart");
        await SetQuantityAsync(quantity);
        await ClickAddToCartAsync();
    }

    public async Task ClickBuyNowAsync()
    {
        Logger.Info("Clicking Buy Now button");
        await ClickAsync(BuyNowButton);
    }

    public async Task ClickAddToWishlistAsync()
    {
        Logger.Info("Clicking Add to Wishlist button");
        await ClickAsync(AddToWishlistButton);
    }

    public async Task<bool> IsAddToCartEnabledAsync()
    {
        return await IsEnabledAsync(AddToCartButton);
    }

    #endregion

    #region Product Images

    public async Task<int> GetImageCountAsync()
    {
        return await GetElementCountAsync(ProductImageThumbnails);
    }

    #endregion

    #region Tabs

    public async Task ClickDescriptionTabAsync()
    {
        Logger.Info("Clicking Description tab");
        await ClickAsync(DescriptionTab);
    }

    public async Task ClickSpecificationsTabAsync()
    {
        Logger.Info("Clicking Specifications tab");
        await ClickAsync(SpecificationsTab);
    }

    public async Task ClickReviewsTabAsync()
    {
        Logger.Info("Clicking Reviews tab");
        await ClickAsync(ReviewsTab);
    }

    #endregion

    #region Reviews

    public async Task<string> GetAverageRatingAsync()
    {
        return await GetTextAsync(AverageRating);
    }

    public async Task<string> GetTotalReviewsAsync()
    {
        return await GetTextAsync(TotalReviews);
    }

    public async Task<int> GetDisplayedReviewCountAsync()
    {
        return await GetElementCountAsync(ReviewItems);
    }

    public async Task ClickWriteReviewAsync()
    {
        Logger.Info("Clicking Write Review button");
        await ClickAsync(WriteReviewButton);
    }

    #endregion

    #region Validations

    public async Task ValidatePageIsDisplayedAsync(string expectedProductName)
    {
        var productName = await GetProductNameAsync();
        productName.Should().Be(expectedProductName,
            $"Product name should be '{expectedProductName}'");

        await IsVisibleAsync(ProductPrice);
        await IsVisibleAsync(AddToCartButton);
    }

    public async Task ValidateAddedToCartAsync()
    {
        var isVisible = await IsVisibleAsync(AddedToCartMessage);
        isVisible.Should().BeTrue("Added to cart message should be displayed");
    }

    public async Task ValidateOutOfStockAsync()
    {
        var isOutOfStock = await IsOutOfStockAsync();
        isOutOfStock.Should().BeTrue("Out of stock message should be displayed");

        var isEnabled = await IsAddToCartEnabledAsync();
        isEnabled.Should().BeFalse("Add to cart button should be disabled");
    }

    public async Task ValidatePriceAsync(string expectedPrice)
    {
        var actualPrice = await GetProductPriceAsync();
        actualPrice.Should().Contain(expectedPrice,
            $"Product price should contain '{expectedPrice}'");
    }

    #endregion
}