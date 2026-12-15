using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De11.Pages;

namespace SauceDemo.Exam.De11.Tests;

/// <summary>
/// Phiên bản đã được thẩm định và sửa lỗi từ AI_Generated_Draft.cs (Y7 - Câu 5).
/// - Loại bỏ Thread.Sleep, dùng Explicit Wait trong POM.
/// - Dùng đúng locator thật trên saucedemo.com (img.inventory_item_img) thông qua InventoryPage.
/// - Kiểm tra đúng nghiệp vụ phát hiện ảnh lỗi sl-404 / trùng src trên problem_user.
/// </summary>
[TestFixture]
public class AI_Generated_FixedTests : BaseTest
{
    private sealed record BugDetectionCase(
        string CaseName,
        string Username,
        string Password,
        bool ExpectUniqueImages);

    private static IEnumerable<TestCaseData> GetImageBugCases()
    {
        var dataPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "bug_detection_cases.json");

        var json = File.ReadAllText(dataPath);
        var cases = JsonSerializer.Deserialize<List<BugDetectionCase>>(json)
                    ?? throw new InvalidOperationException("Không đọc được TestData/bug_detection_cases.json");

        foreach (var item in cases)
        {
            yield return new TestCaseData(item.Username, item.Password, item.ExpectUniqueImages)
                .SetName(item.CaseName);
        }
    }

    [TestCaseSource(nameof(GetImageBugCases))]
    public void VerifyProductImages_Audited(string username, string password, bool expectUniqueImages)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(username, password);

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Không điều hướng được tới trang inventory.html");

        var imageSources = inventoryPage.GetProductImageSources();
        Assert.That(imageSources.Count, Is.EqualTo(6), "Trang SauceDemo phải hiển thị đủ 6 ảnh sản phẩm.");

        var distinctCount = imageSources.Distinct().Count();
        var hasBroken404Image = imageSources.Any(src => src.Contains("sl-404", StringComparison.OrdinalIgnoreCase));

        if (expectUniqueImages)
        {
            Assert.Multiple(() =>
            {
                Assert.That(distinctCount, Is.EqualTo(imageSources.Count),
                    "standard_user phải có 6 ảnh sản phẩm khác nhau.");
                Assert.That(hasBroken404Image, Is.False,
                    "standard_user không được chứa ảnh lỗi sl-404.");
            });
        }
        else
        {
            if (distinctCount < imageSources.Count || hasBroken404Image)
            {
                MarkBugDetected("ai_audited_problem_user_sl404");
            }

            Assert.Multiple(() =>
            {
                Assert.That(distinctCount, Is.LessThan(imageSources.Count),
                    "problem_user phải phát hiện được bug ảnh bị trùng lặp src.");
                Assert.That(hasBroken404Image, Is.True,
                    "problem_user phải phát hiện được ảnh lỗi sl-404.");
            });
        }
    }
}
