using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De11.Tests;

public class LegacyBugDetectionTests : BaseTest
{
    [Test]
    public void CheckImages_Legacy()
    {
        Driver.Navigate().GoToUrl(Settings.BaseUrl);
        Driver.FindElement(By.Id("user-name")).SendKeys("problem_user");
        Driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        Driver.FindElement(By.Id("login-button")).Click();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
        wait.Until(d => d.FindElements(By.TagName("img")).Count > 0);

        var imgs = Driver.FindElements(By.TagName("img"));
        Assert.That(imgs.Count, Is.GreaterThan(0));
    }
}
