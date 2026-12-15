using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemo.Exam.De11.Pages;

namespace SauceDemo.Exam.De11.Tests;

/// <summary>
/// Bộ test tái cấu trúc từ LegacyBugDetectionTests (Thành viên 2 - Câu 2):
/// - Kế thừa BaseTest, loại bỏ hoàn toàn Thread.Sleep và XPath dài.
/// - Áp dụng Page Object Model (LoginPage, InventoryPage, CartPage, CheckoutStepOnePage) cùng WebDriverWait.
/// - Phát hiện bug thực tế trên problem_user so với standard_user (trùng ảnh sl-404, mất giá trị Last Name ở Checkout Step 1).
/// - Tự động chụp ảnh bằng chứng lưu vào screenshots/ trong TearDown khi test fail hoặc phát hiện bug.
/// </summary>
[TestFixture]
public class LegacyBugDetectionTests : BaseTest
{
    private const string DefaultPassword = "secret_sauce";
    private const string SampleProductSlug = "sauce-labs-backpack";

    private bool _bugDetected;
    private string _evidenceTag = string.Empty;

    [SetUp]
    public void ResetBugTracking()
    {
        _bugDetected = false;
        _evidenceTag = string.Empty;
    }

    [TearDown]
    public void CaptureEvidenceOnFailureOrBug()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        if (outcome == TestStatus.Failed || _bugDetected)
        {
            var tag = outcome == TestStatus.Failed
                ? "failed"
                : (string.IsNullOrWhiteSpace(_evidenceTag) ? "bug" : _evidenceTag);
            CaptureScreenshot(tag);
        }
    }

    [Test]
    public void CheckProductImages_StandardUser_AllSixImagesAreUnique()
    {
        const string username = "standard_user";
        var inventoryPage = LoginAndOpenInventory(username, DefaultPassword);

        var imageSources = inventoryPage.GetProductImageSources();
        var uniqueSources = imageSources.Distinct().ToList();
        var brokenSl404Count = imageSources.Count(src => src.Contains("sl-404", StringComparison.OrdinalIgnoreCase));

        TestContext.Progress.WriteLine(
            $"[CHECK] Test={TestContext.CurrentContext.Test.Name} | Account={username} | TotalImages={imageSources.Count} | UniqueImages={uniqueSources.Count} | Sl404Count={brokenSl404Count} | Result=NoImageBug");

        Assert.That(imageSources, Has.Count.EqualTo(6), "Trang Inventory phải hiển thị đủ 6 ảnh sản phẩm.");
        Assert.That(uniqueSources, Has.Count.EqualTo(6), "Trên standard_user, cả 6 ảnh sản phẩm phải có src khác nhau.");
        Assert.That(brokenSl404Count, Is.EqualTo(0), "Trên standard_user không được chứa ảnh lỗi sl-404.");
    }

    [Test]
    public void CheckProductImages_ProblemUser_DetectsDuplicateSl404Images()
    {
        const string username = "problem_user";
        var inventoryPage = LoginAndOpenInventory(username, DefaultPassword);

        var imageSources = inventoryPage.GetProductImageSources();
        var uniqueSources = imageSources.Distinct().ToList();
        var brokenSl404Count = imageSources.Count(src => src.Contains("sl-404", StringComparison.OrdinalIgnoreCase));

        if (uniqueSources.Count < imageSources.Count || brokenSl404Count > 0)
        {
            _bugDetected = true;
            _evidenceTag = "problem_user_sl404_images";
        }

        TestContext.Progress.WriteLine(
            $"[BUG]   Test={TestContext.CurrentContext.Test.Name} | Account={username} | TotalImages={imageSources.Count} | UniqueImages={uniqueSources.Count} | Sl404Count={brokenSl404Count} | SampleSrc={uniqueSources.FirstOrDefault()}");

        Assert.That(imageSources, Has.Count.EqualTo(6), "Trang Inventory phải hiển thị đủ 6 ảnh sản phẩm.");
        Assert.That(uniqueSources.Count, Is.LessThan(imageSources.Count), "Trên problem_user, danh sách ảnh sản phẩm phải bị trùng lặp.");
        Assert.That(brokenSl404Count, Is.GreaterThan(0), "Trên problem_user phải phát hiện ảnh lỗi sl-404.");
    }

    [Test]
    public void CheckCheckoutLastName_StandardUser_RetainsLastNameAndProceeds()
    {
        const string username = "standard_user";
        const string expectedFirstName = "Nguyen";
        const string expectedLastName = "VanA";
        const string expectedPostalCode = "70000";

        var checkoutPage = NavigateToCheckoutStepOne(username, DefaultPassword, SampleProductSlug);
        checkoutPage.FillCheckoutInfo(expectedFirstName, expectedLastName, expectedPostalCode);

        var actualFirstName = checkoutPage.GetFirstNameValue();
        var actualLastName = checkoutPage.GetLastNameValue();
        var actualPostalCode = checkoutPage.GetPostalCodeValue();

        Assert.That(actualFirstName, Is.EqualTo(expectedFirstName), "First Name phải giữ đúng giá trị đã nhập.");
        Assert.That(actualLastName, Is.EqualTo(expectedLastName), "Last Name trên standard_user phải giữ đúng giá trị đã nhập.");
        Assert.That(actualPostalCode, Is.EqualTo(expectedPostalCode), "Postal Code phải giữ đúng giá trị đã nhập.");

        checkoutPage.ClickContinue();
        var movedToStepTwo = WaitUntilUrlContains("checkout-step-two.html");

        TestContext.Progress.WriteLine(
            $"[CHECK] Test={TestContext.CurrentContext.Test.Name} | Account={username} | ExpectedLastName={expectedLastName} | ActualLastName={actualLastName} | MovedToStepTwo={movedToStepTwo}");

        Assert.That(movedToStepTwo, Is.True, "Sau khi nhập đủ thông tin hợp lệ trên standard_user, phải chuyển sang Checkout Step 2.");
    }

    [Test]
    public void CheckCheckoutLastName_ProblemUser_DetectsLastNameNotRetainedBug()
    {
        const string username = "problem_user";
        const string expectedFirstName = "Nguyen";
        const string expectedLastName = "VanA";
        const string expectedPostalCode = "70000";

        var checkoutPage = NavigateToCheckoutStepOne(username, DefaultPassword, SampleProductSlug);
        checkoutPage.FillCheckoutInfo(expectedFirstName, expectedLastName, expectedPostalCode);

        var actualFirstName = checkoutPage.GetFirstNameValue();
        var actualLastName = checkoutPage.GetLastNameValue();

        checkoutPage.ClickContinue();
        var errorMessage = checkoutPage.GetErrorMessage();

        if (!string.Equals(actualLastName, expectedLastName, StringComparison.Ordinal))
        {
            _bugDetected = true;
            _evidenceTag = "problem_user_lastname_bug";
        }

        TestContext.Progress.WriteLine(
            $"[BUG]   Test={TestContext.CurrentContext.Test.Name} | Account={username} | ExpectedLastName={expectedLastName} | ActualLastName='{actualLastName}' | ActualFirstName='{actualFirstName}' | Error='{errorMessage}'");

        Assert.That(actualLastName, Is.Not.EqualTo(expectedLastName), "Trên problem_user, ô Last Name không giữ được giá trị người dùng đã nhập.");
        Assert.That(errorMessage, Does.Contain("Last Name is required"), "Khi bấm Continue trên problem_user phải ghi nhận lỗi thiếu Last Name.");
    }

    private InventoryPage LoginAndOpenInventory(string username, string password)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(username, password);

        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventoryPage.IsLoaded(), Is.True, $"Tài khoản {username} phải đăng nhập và vào được trang Inventory.");
        return inventoryPage;
    }

    private CheckoutStepOnePage NavigateToCheckoutStepOne(string username, string password, string productSlug)
    {
        var inventoryPage = LoginAndOpenInventory(username, password);
        inventoryPage.AddProductToCartBySlug(productSlug);
        inventoryPage.GoToCart();

        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        Assert.That(cartPage.IsLoaded(), Is.True, "Phải mở được trang Cart.");
        cartPage.ClickCheckout();

        var checkoutStepOnePage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);
        Assert.That(checkoutStepOnePage.IsLoaded(), Is.True, "Phải mở được trang Checkout Step 1.");
        return checkoutStepOnePage;
    }

    private bool WaitUntilUrlContains(string partialUrl)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
        return wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
    }

    private void CaptureScreenshot(string tag)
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
