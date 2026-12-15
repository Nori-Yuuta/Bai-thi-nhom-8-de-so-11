using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De11.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Y4).
/// Nhiệm vụ nhóm: hoàn thiện các hàm chờ tường minh (WebDriverWait) dùng chung
/// để KHÔNG còn bất kỳ lệnh Thread.Sleep nào trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected string GetAttribute(By locator, string attributeName)
        => WaitVisible(locator).GetAttribute(attributeName) ?? string.Empty;

    protected IReadOnlyCollection<IWebElement> WaitAllVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var els = d.FindElements(locator);
            return (els.Count > 0 && els.All(e => e.Displayed)) ? els : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            var els = d.FindElements(locator);
            return els.Count == 0 || els.All(e => !e.Displayed);
        });
    }

    protected bool WaitUrlContains(string partialUrl)
        => Wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));

    protected bool IsElementDisplayed(By locator)
    {
        var els = Driver.FindElements(locator);
        return els.Count > 0 && els[0].Displayed;
    }

    protected void SelectByValue(By locator, string value)
    {
        var select = new SelectElement(WaitVisible(locator));
        select.SelectByValue(value);
    }
}
