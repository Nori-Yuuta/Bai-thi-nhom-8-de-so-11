using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

/// <summary>
/// Mẫu Page Object chuẩn: locator đặt trong field private, Test KHÔNG gọi trực tiếp locator.
/// Nhóm tạo thêm các Page riêng (InventoryPage, CartPage, CheckoutPage...) tương tự mẫu này.
/// </summary>
public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.CssSelector("[data-test='username']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _loginButton = By.CssSelector("[data-test='login-button']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void Open(string baseUrl) => Driver.Navigate().GoToUrl(baseUrl);

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }

    public string GetErrorMessage() => GetText(_errorBanner);
}
