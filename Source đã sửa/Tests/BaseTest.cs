using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De11.Config;

namespace SauceDemo.Exam.De11.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL hoặc phát hiện bug.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    private bool _bugDetected;
    private string _evidenceTag = string.Empty;

    [SetUp]
    public void BaseSetUp()
    {
        _bugDetected = false;
        _evidenceTag = string.Empty;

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

    protected void MarkBugDetected(string tag)
    {
        _bugDetected = true;
        _evidenceTag = tag;
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        try
        {
            if (outcome == TestStatus.Failed || _bugDetected)
            {
                var tag = outcome == TestStatus.Failed
                    ? "failed"
                    : (string.IsNullOrWhiteSpace(_evidenceTag) ? "bug" : _evidenceTag);
                CaptureScreenshot(tag);
            }
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    protected void CaptureScreenshot(string tag)
    {
        if (Driver is not ITakesScreenshot screenshotTaker)
        {
            return;
        }

        var screenshotsDir = ResolveScreenshotsDirectory();
        Directory.CreateDirectory(screenshotsDir);

        var safeTestName = SanitizeFileName(TestContext.CurrentContext.Test.MethodName ?? TestContext.CurrentContext.Test.Name);
        var safeTag = SanitizeFileName(tag);
        var fileName = $"{safeTestName}_{safeTag}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
        var filePath = Path.Combine(screenshotsDir, fileName);

        screenshotTaker.GetScreenshot().SaveAsFile(filePath);
        TestContext.AddTestAttachment(filePath);
        TestContext.Progress.WriteLine($"[SHOT]  Saved screenshot: {filePath}");
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(dir.FullName, "screenshots");
            }
            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }

    private static string SanitizeFileName(string raw)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(raw.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
        return cleaned.Replace(' ', '_');
    }
}
