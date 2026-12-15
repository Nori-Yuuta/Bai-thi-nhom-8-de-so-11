# Báo cáo Dự án Kiểm thử Tự động — Đề 11: Phát hiện Bug thực tế trên `problem_user` & Chụp ảnh Bằng chứng

[![.NET Test CI](https://github.com/Nori-Yuuta/Bai-thi-nhom-8-de-so-11/actions/workflows/tests.yml/badge.svg)](https://github.com/Nori-Yuuta/Bai-thi-nhom-8-de-so-11/actions/workflows/tests.yml)

---

## 1. Thông tin chung & Phân công nhóm (Nhóm 8)

- **Môn học:** Kiểm thử nâng cao bằng AI (.NET) — FPT Polytechnic
- **Mã đề:** `DE-11`
- **Hệ thống kiểm thử (AUT):** `https://www.saucedemo.com/`
- **Công nghệ:** .NET 8 / C#, NUnit 4, Selenium WebDriver 4 (`WebDriverWait`), GitHub Actions (Chrome Headless)

| Thành viên | Vai trò | Phạm vi phụ trách |
|---|---|---|
| **Nguyễn Kim Song Thư** (TV1) | Architect / POM | Câu 1: `Pages/BasePage.cs`, `LoginPage.cs`, `InventoryPage.cs`, `CartPage.cs`, `CheckoutStepOnePage.cs` |
| **Mai Quốc Việt** (TV2) | Automation & Explicit Wait | Câu 2: Tái cấu trúc `LegacyBugDetectionTests.cs`, xóa `Thread.Sleep`, bắt bug `sl-404` & Last Name, chạy xanh 3 lần |
| **Nguyễn Tri Nguyên** (TV3) | Data-Driven, Parallel & Report | Câu 3 & 4: `appsettings.json`, `TestSettings.cs`, `BaseTest.cs`, `bug_detection_cases.json` (≥ 6 case), Parallel, `.trx`, screenshot khi fail |
| **Bùi Thái Hòa** (TV4) | AI Audit | Câu 5: Thẩm định `AI_Generated_Draft.cs`, lập bảng GIỮ / BỎ / SỬA & báo cáo lỗi AI trong `AI_Audit_Report.md` |
| **Quách Tùng Bách** (TV5) | Git PR, CI/CD & Docs | Câu 6, 7 & 8: Quản lý nhánh, PR, Conventional Commits, `.github/workflows/tests.yml`, hoàn thiện `README.md` |

---

## 2. Cấu trúc thư mục dự án

```text
SauceDemo.Exam.De11/
├── .github/workflows/tests.yml          # CI/CD GitHub Actions (Chrome Headless + upload .trx)
├── Config/TestSettings.cs               # Đọc cấu hình từ appsettings.json
├── Pages/                               # Page Object Model (locator private, WebDriverWait)
│   ├── BasePage.cs
│   ├── LoginPage.cs
│   ├── InventoryPage.cs
│   ├── CartPage.cs
│   └── CheckoutStepOnePage.cs
├── TestData/bug_detection_cases.json    # Dữ liệu kiểm thử Data-Driven (≥ 6 test case)
├── Tests/
│   ├── BaseTest.cs                      # Khởi tạo Driver, Headless, TearDown chụp ảnh khi fail
│   ├── LegacyBugDetectionTests.cs       # Bộ test đã tái cấu trúc (không Thread.Sleep)
│   └── AI_Generated_Draft.cs            # Code AI sinh đã được thẩm định & sửa chuẩn
├── screenshots/                         # Ảnh bằng chứng bug & test fail (.png)
├── AI_Audit_Report.md                   # Prompt AI, bảng GIỮ/BỎ/SỬA & phân tích lỗi AI
├── appsettings.json                     # BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize
└── SauceDemo.Exam.De11.csproj
```

---

## 3. Hướng dẫn cài đặt & Chạy Demo từng phần

### 3.1. Chuẩn bị môi trường
```bash
cd StarterCode_De_11/SauceDemo.Exam.De11
dotnet restore
dotnet build
```

### 3.2. Demo chạy toàn bộ bộ test & xuất báo cáo `.trx`
```bash
dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### 3.3. Demo chạy chế độ Headless (giống GitHub Actions CI)
- **Windows PowerShell:**
  ```powershell
  $env:HEADLESS="true"; dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
  ```
- **Linux / macOS / Git Bash:**
  ```bash
  HEADLESS=true dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
  ```

### 3.4. Demo chạy riêng từng phần (Filter theo tên class/test)
- **Demo Câu 2 (Luồng phát hiện bug `problem_user`):**
  ```bash
  dotnet test --filter "FullyQualifiedName~LegacyBugDetectionTests"
  ```
- **Demo Câu 3 (Data-Driven từ `bug_detection_cases.json`):**
  ```bash
  dotnet test --filter "TestCategory=DataDriven"
  ```
- **Demo Câu 5 (Test từ `AI_Generated_Draft.cs` đã sửa chuẩn):**
  ```bash
  dotnet test --filter "FullyQualifiedName~AI_Generated_Draft"
  ```

---

## 4. Tổng hợp & Phân tích chi tiết 8 Câu (Phục vụ bảo vệ)

### Câu 1 (15đ) — Thiết kế Page Object Model (POM) & Locator chuẩn
- **Thiết kế:** `BasePage` đóng gói `IWebDriver` và `WebDriverWait` với các hàm chờ tường minh (`WaitVisible`, `WaitClickable`, `WaitAllVisible`, `WaitInvisible`, `WaitUrlContains`, `GetAttribute`, `IsElementDisplayed`, `SelectByValue`).
- **Đóng gói:** Toàn bộ `By` locator đặt `private readonly` trong từng Page (`LoginPage`, `InventoryPage`, `CartPage`, `CheckoutStepOnePage`). File Test chỉ gọi phương thức nghiệp vụ, không chạm trực tiếp locator.
- **Locator ổn định:** Ưu tiên `[data-test='...']` và CSS selector ngắn gọn, không dùng XPath dài.

### Câu 2 (20đ) — Tự động hóa luồng nghiệp vụ & Chờ tường minh
- **Tái cấu trúc:** Xóa bỏ hoàn toàn `Thread.Sleep` và XPath dài trong `LegacyBugDetectionTests.cs`, thay bằng `WebDriverWait` thông qua POM.
- **2 luồng phát hiện bug thực tế:**
  1. **Ảnh sản phẩm (`img.inventory_item_img`):** `standard_user` có đủ 6 ảnh `src` khác nhau; `problem_user` bị trùng ảnh lỗi `sl-404`.
  2. **Checkout Step 1 (Last Name):** `standard_user` nhập và giữ nguyên giá trị Last Name; `problem_user` bị lỗi không giữ giá trị Last Name khi nhập.
- **Bằng chứng:** Tự động chụp ảnh `.png` vào `screenshots/` khi fail/phát hiện bug và chạy ổn định **3 lần liên tiếp XANH**.

### Câu 3 (15đ) — Cấu hình & Kiểm thử hướng dữ liệu (Data-Driven)
- Tách cấu hình (`BaseUrl`, `Browser`, `Headless`, `TimeoutSeconds`, `WindowSize`) vào `appsettings.json` và đọc qua `Config/TestSettings.cs` + `BaseTest.cs`.
- Mở rộng `TestData/bug_detection_cases.json` lên **≥ 6 test case** phủ 3 tài khoản (`standard_user`, `problem_user`, `visual_user`) cho các khía cạnh: ảnh sản phẩm, xóa sản phẩm khỏi giỏ, nhập form Checkout.
- Nạp dữ liệu JSON bằng `[TestCaseSource]` của NUnit.

### Câu 4 (10đ) — Chạy song song, Logging, Báo cáo & Chụp ảnh lỗi
- Bật chạy song song theo class với `[Parallelizable(ParallelScope.Fixtures)]`.
- Ghi log chi tiết tiến trình từng test (tên test, tài khoản, kết quả).
- Xuất báo cáo `.trx` vào `./TestResults` và tự động chụp ảnh màn hình vào `screenshots/` trong `TearDown` khi test FAIL.

### Câu 5 (15đ) — Khai thác AI có kiểm soát & Bắt lỗi AI
- Lưu prompt sinh test case và bảng chọn lọc **GIỮ / BỎ / SỬA** (kèm lý do cho ≥ 3 ca) trong `AI_Audit_Report.md`.
- Thẩm định `Tests/AI_Generated_Draft.cs` trên trang thật `saucedemo.com`, chỉ ra các lỗi AI hay mắc (sai locator, thiếu wait, assert lỏng/sai kỳ vọng `problem_user`) và sửa lại thành code chuẩn.

### Câu 6 (10đ) — Quản lý mã nguồn nhóm với Git
- Chia nhánh theo thành viên (`thanh-vien-1`, `thanh-vien-2`, ...), commit theo chuẩn Conventional Commits (`feat:`, `fix:`, `test:`, `ci:`, `docs:`).
- Tạo và merge **≥ 2 Pull Request** vào `main`; nhánh `main` luôn build và chạy xanh.

### Câu 7 (10đ) — Tích hợp CI/CD với GitHub Actions
- Hoàn thiện `.github/workflows/tests.yml` tự động chạy `dotnet test` với Chrome Headless khi `push` hoặc `pull_request` vào `main`.
- Upload artifact báo cáo `.trx` sau mỗi lần chạy; trạng thái CI gần nhất **XANH**.

### Câu 8 (5đ) — Đóng gói README & Nộp bài
- Hoàn thiện `README.md` (badge CI, danh sách thành viên, hướng dẫn chạy thật sự chạy được, phân tích bảo vệ, ảnh minh họa từ `screenshots/`).
- Nộp link GitHub Repository Public của nhóm.

---

## 5. Bộ câu hỏi vấn đáp nhanh (Q&A bảo vệ)

1. **Tại sao không dùng `Thread.Sleep` mà phải dùng `WebDriverWait`?**
   - `Thread.Sleep` chờ cứng, làm chậm bộ test và vẫn dễ fail nếu mạng chậm hơn thời gian sleep. `WebDriverWait` kiểm tra điều kiện liên tục và tiếp tục ngay khi phần tử sẵn sàng.
2. **Tại sao phải đặt locator là `private` trong Page?**
   - Để đảm bảo tính đóng gói của POM: nếu UI thay đổi `data-test` hoặc CSS, chỉ cần sửa đúng 1 chỗ trong lớp Page mà không phải sửa hàng loạt file Test.
3. **Bug thực tế trên `problem_user` mà bộ test đã chứng minh được là gì?**
   - Toàn bộ 6 ảnh sản phẩm bị trùng `sl-404` và ô `Last Name` ở Checkout Step 1 không giữ được giá trị khi nhập.
4. **Data-Driven bằng JSON + `[TestCaseSource]` có lợi ích gì?**
   - Tách dữ liệu khỏi code test; thêm/sửa kịch bản kiểm thử cho nhiều tài khoản (`standard_user`, `problem_user`, `visual_user`) chỉ cần sửa file JSON, không cần nhân bản code C#.

---

## 6. Kết quả & Ảnh minh họa
*(Chèn ảnh chụp test chạy xanh 3 lần liên tiếp, báo cáo `.trx`, Pull Request đã merge và GitHub Actions CI xanh từ thư mục `screenshots/`)*
