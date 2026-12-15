using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De11.Config;

namespace SauceDemo.Exam.De11.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// Nhiệm vụ nhóm:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        var options = new ChromeOptions();

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--incognito"); // Tránh popup Password Leak / Save Password của Chrome chặn nhập liệu ở Checkout
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        Driver = new ChromeDriver(options);
        TestContext.Progress.WriteLine($"[START] {TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        // TODO (Thành viên 3): Hoàn thiện cơ chế chụp ảnh màn hình khi outcome == TestStatus.Failed
        // lưu vào thư mục screenshots/ với tên file gồm tên test + timestamp.

        Driver?.Quit();
        Driver?.Dispose();
    }
}
