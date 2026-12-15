using NUnit.Framework;
using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Tests;

// [AI GENERATED DRAFT - CẦN THẨM ĐỊNH & BẮT LỖI AI (Y7)]
public class AI_Generated_BugDetectionDraft
{
    public void VerifyProductImages_AIDraft(IWebDriver driver)
    {
        Thread.Sleep(1000); // AI lỗi 1: Thread.Sleep

        // AI lỗi 2: Bịa locator img.product-photo (thực tế: img.inventory_item_img)
        var images = driver.FindElements(By.CssSelector("img.product-photo"));

        // AI lỗi 3: Chỉ check Displayed, bỏ lọt hoàn toàn bug ảnh bị trùng sl-404 trên problem_user!
        foreach (var img in images)
        {
            Assert.That(img.Displayed, Is.True);
        }
    }
}
