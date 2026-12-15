using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

/// <summary>
/// Page Object cho trang danh sách sản phẩm (inventory.html).
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _productImages = By.CssSelector("img.inventory_item_img");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _sortDropdown = By.CssSelector("[data-test='product-sort-container']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("inventory.html");

    public IReadOnlyList<string> GetProductImageSources()
    {
        var images = WaitAllVisible(_productImages);
        return images
            .Select(img => img.GetAttribute("src") ?? string.Empty)
            .ToList();
    }

    public void AddProductToCartBySlug(string productSlug)
        => Click(By.CssSelector($"[data-test='add-to-cart-{productSlug}']"));

    public void RemoveProductFromCartBySlug(string productSlug)
        => Click(By.CssSelector($"[data-test='remove-{productSlug}']"));

    public int GetCartBadgeCount()
    {
        if (!IsElementDisplayed(_cartBadge))
            return 0;

        return int.TryParse(GetText(_cartBadge), out var count) ? count : 0;
    }

    public void SortBy(string value) => SelectByValue(_sortDropdown, value);

    public void GoToCart() => Click(_cartLink);
}
