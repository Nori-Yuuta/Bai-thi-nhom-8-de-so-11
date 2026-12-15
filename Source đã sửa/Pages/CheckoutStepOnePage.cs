using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

/// <summary>
/// Page Object cho trang nhập thông tin giao hàng (checkout-step-one.html).
/// </summary>
public class CheckoutStepOnePage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutStepOnePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("checkout-step-one.html");

    public void EnterFirstName(string firstName) => Type(_firstNameInput, firstName);

    public void EnterLastName(string lastName) => Type(_lastNameInput, lastName);

    public void EnterPostalCode(string postalCode) => Type(_postalCodeInput, postalCode);

    public void FillCheckoutInfo(string firstName, string lastName, string postalCode)
    {
        EnterFirstName(firstName);
        EnterLastName(lastName);
        EnterPostalCode(postalCode);
    }

    public string GetFirstNameValue() => GetAttribute(_firstNameInput, "value");

    public string GetLastNameValue() => GetAttribute(_lastNameInput, "value");

    public string GetPostalCodeValue() => GetAttribute(_postalCodeInput, "value");

    public void ClickContinue() => Click(_continueButton);

    public void ClickCancel() => Click(_cancelButton);

    public string GetErrorMessage() => GetText(_errorBanner);
}
