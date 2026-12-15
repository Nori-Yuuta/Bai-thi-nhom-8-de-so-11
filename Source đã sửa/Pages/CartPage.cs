using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

/// <summary>
/// Page Object cho trang giỏ hàng (cart.html).
/// </summary>
public class CartPage : BasePage
{
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _continueShoppingButton = By.CssSelector("[data-test='continue-shopping']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("cart.html");

    public int GetCartItemCount() => Driver.FindElements(_cartItems).Count;

    public void RemoveProductBySlug(string productSlug)
        => Click(By.CssSelector($"[data-test='remove-{productSlug}']"));

    public void ClickCheckout() => Click(_checkoutButton);

    public void ClickContinueShopping() => Click(_continueShoppingButton);
}
