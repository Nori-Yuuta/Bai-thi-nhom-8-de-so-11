using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Exam.De11.Tests;

// [LEGACY CODE - CẦN TÁI CẤU TRÚC]
public class LegacyBugDetectionTests
{
    private IWebDriver _driver = null!;

    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
    }

    [Test]
    public void CheckImages_Legacy()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _driver.FindElement(By.Id("user-name")).SendKeys("problem_user");
        _driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        _driver.FindElement(By.Id("login-button")).Click();
        Thread.Sleep(2000); // LỖI: Thread.Sleep

        var imgs = _driver.FindElements(By.TagName("img"));
        Assert.That(imgs.Count, Is.GreaterThan(0)); // LỖI: Assert quá lỏng, không bắt được bug ảnh lỗi!
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}
