# BÁO CÁO THẨM ĐỊNH AI (Y7) — ĐỀ 11: Kiểm thử Phát hiện Bug Thực tế trên `problem_user` & Chụp ảnh Bằng chứng

- **Trang kiểm thử:** `https://www.saucedemo.com/`
- **Đối tượng thẩm định:** Bộ test case AI sinh ra & file `Tests/AI_Generated_Draft.cs`
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator, luồng nghiệp vụ và assertion đều được đối chiếu trực tiếp trên trang thật `saucedemo.com`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Bạn là QA Automation Engineer sử dụng C# (.NET 8), NUnit 4 và Selenium WebDriver 4.
Hãy sinh bộ test case kiểm thử chức năng cho website https://www.saucedemo.com/ (Đề 11: Phát hiện bug thực tế trên tài khoản problem_user so với standard_user), bao gồm các nhóm tính năng:
1. Đăng nhập (standard_user, problem_user, locked_out_user).
2. Danh sách sản phẩm (Inventory): hiển thị ảnh sản phẩm, phát hiện ảnh lỗi/trùng lặp (sl-404), sắp xếp (Sort).
3. Giỏ hàng (Add/Remove sản phẩm, badge giỏ hàng).
4. Thanh toán (Checkout Step One: First Name, Last Name, Postal Code).
Yêu cầu xuất bảng test case gồm: ID, Tên Test Case, Điều kiện tiên quyết, Các bước thực hiện, Kết quả mong đợi.
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)

> Ghi rõ lý do loại/sửa cho **6 test case** (vượt mức tối thiểu ≥ 3 ca).

| STT | Tên Test Case AI đề xuất | Quyết định | Lý do thẩm định trên trang thật `saucedemo.com` |
|-----|---------------------------|------------|---------------------------------------------------|
| 1 | `TC01_StandardUser_AllProductImagesUnique` — Kiểm tra tất cả ảnh sản phẩm của `standard_user` hiển thị khác nhau và không bị lỗi `sl-404` | **GIỮ** | Đúng trọng tâm Đề 11: trên `standard_user`, 6 sản phẩm có 6 `src` ảnh khác nhau và không chứa `sl-404`. |
| 2 | `TC02_ProblemUser_CheckProductImagesDisplayed` — Kiểm tra ảnh sản phẩm của `problem_user` có `Displayed == true` | **SỬA** | **Sai nghiệp vụ:** trên `problem_user`, ảnh bị thay bằng hình con chó lỗi `sl-404` nhưng vẫn render nên `Displayed` vẫn `true`, bỏ lọt bug. **Sửa:** kiểm tra số lượng `src` duy nhất (`Distinct().Count()`) và phát hiện `src` chứa `sl-404`. |
| 3 | `TC03_SearchProductByKeyword` — Nhập từ khóa `"Backpack"` vào thanh tìm kiếm sản phẩm | **BỎ** | **Bịa tính năng:** trang `inventory.html` của `saucedemo.com` không có ô tìm kiếm (chỉ có dropdown Sort `[data-test='product-sort-container']`). |
| 4 | `TC04_LoginWithRememberMeAndOTP` — Tích chọn "Remember me" và xác thực OTP khi đăng nhập | **BỎ** | **Bịa tính năng:** form đăng nhập `saucedemo.com` chỉ có `username`, `password`, `login-button`; không có checkbox Remember Me hay OTP. |
| 5 | `TC05_ProblemUser_SortPriceLowToHigh` — Chọn sắp xếp `lohi` trên `problem_user` và chờ 3 giây bằng `Thread.Sleep` | **SỬA** | **Lỗi kỹ thuật:** dùng `Thread.Sleep` gây chậm và dễ flaky trên CI; **Sửa:** dùng `WebDriverWait` (qua `InventoryPage.SortBy("lohi")`) và assert trạng thái danh sách sản phẩm sau khi sort. |
| 6 | `TC06_Checkout_PaymentCreditCardValidation` — Nhập số thẻ tín dụng, CVV, ngày hết hạn tại trang Checkout | **BỎ** | **Bịa tính năng:** `checkout-step-one.html` chỉ có 3 trường `firstName`, `lastName`, `postalCode`; không có form nhập thẻ tín dụng. |
| 7 | `TC07_ProblemUser_CheckoutLastNameBug` — Nhập thông tin Checkout trên `problem_user` | **GIỮ** | Đúng bug thực tế trên `saucedemo.com`: khi `problem_user` gõ vào ô `Last Name`, ký tự bị ghi đè sang `First Name`, khiến `Last Name` trống và báo lỗi khi bấm Continue. |
| 8 | `TC08_ProblemUser_RemoveItemFromInventory` — Thêm rồi xóa sản phẩm trên `inventory.html` bằng `problem_user` | **GIỮ** | Đúng bug thực tế trên `saucedemo.com`: `problem_user` bấm `Remove` tại trang Inventory nhưng nút không chuyển lại `Add to cart` và badge giỏ hàng không giảm. |

---

## 3. Biên bản Bắt lỗi AI (đối chiếu `Tests/AI_Generated_Draft.cs`)

| STT | Loại lỗi | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách đã sửa thành code chuẩn |
|-----|----------|-----------------------|--------------------------------------------------------|------------------------------|
| 1 | **Thread.Sleep (Anti-pattern)** | `Thread.Sleep(1000);` (dòng 11) | Chờ cứng làm chậm bộ test và dễ gây flaky trên GitHub Actions CI khi mạng chậm. | Xóa `Thread.Sleep`, sử dụng `WebDriverWait` trong `BasePage.WaitAllVisible(...)` thông qua `InventoryPage.GetProductImageSources()`. |
| 2 | **Locator bịa** | `By.CssSelector("img.product-photo")` (dòng 14) | Kiểm tra bằng DevTools trên `https://www.saucedemo.com/inventory.html`: không có class `.product-photo`; thẻ ảnh sản phẩm thực tế có selector là `img.inventory_item_img`. | Đưa locator thật `By.CssSelector("img.inventory_item_img")` vào `private readonly By _productImages` trong `InventoryPage` (Test không gọi `By.*`). |
| 3 | **Assert sai nghiệp vụ** | `Assert.That(img.Displayed, Is.True);` (dòng 19) | Khi đăng nhập bằng `problem_user`, cả 6 ảnh đều bị đổi thành `sl-404.168b1cce.jpg` nhưng thẻ `<img>` vẫn hiển thị bình thường (`Displayed == true`), nên test vẫn pass và **bỏ lọt hoàn toàn bug**. | Lấy toàn bộ `src` của 6 ảnh, kiểm tra `Distinct().Count() == imageSources.Count` và không chứa `sl-404` đối với `standard_user`; ngược lại xác nhận phát hiện ảnh trùng / `sl-404` đối với `problem_user`. |
| 4 | **Vi phạm chuẩn NUnit & POM** | Class không có `[TestFixture]`/`[Test]`, không kế thừa `BaseTest`, nhận `IWebDriver` trực tiếp | Không thể chạy độc lập bằng `dotnet test`, không tự động cấu hình Chrome Headless (`HEADLESS=true`) và không tuân thủ Page Object Model. | Tạo class `AI_Generated_FixedTests : BaseTest`, gắn `[TestFixture]`, `[Test]`, sử dụng `LoginPage`, `InventoryPage`, `Settings.BaseUrl` và `TestData/bug_detection_cases.json`. |

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ code đã sửa.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (`img.inventory_item_img`, `[data-test='username']`, `[data-test='password']`, `[data-test='login-button']`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong `LoginPage` / `InventoryPage`, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (kiểm tra tính duy nhất của `src` ảnh và lỗi `sl-404` trên `problem_user`).
- [x] 5. Không hardcode URL/dữ liệu test (đọc `Settings.BaseUrl`, `Settings.TimeoutSeconds` và `TestData/bug_detection_cases.json`).
- [x] 6. Sẵn sàng chạy trên cả local và Chrome headless CI (`HEADLESS=true`).
