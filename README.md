# Bai-thi-nhom-8-de-so-11

Thành viên 1 Nguyễn Kim Song Thư thực hiện: Architect / POM:
Hoàn thiện Pages/BasePage.cs (wrapper WebDriverWait, FindElement, Click, SendKeys, GetText, v.v.).
Hoàn thiện các lớp Page (LoginPage.cs, InventoryPage.cs, CartPage.cs, CheckoutStepOnePage.cs, ...) với locator private dùng data-test / id.

Thành viên 2 Mai Quốc Việt thực hiện: Automation & Explicit Wait:
Tái cấu trúc Tests/LegacyBugDetectionTests.cs (bỏ Thread.Sleep và XPath dài).
Triển khai các kịch bản phát hiện bug trên problem_user (trùng ảnh sl-404, lỗi nhập Last Name ở Checkout Step 1) so với standard_user.
Chạy kiểm chứng 3 lần liên tiếp XANH và lưu ảnh bằng chứng vào screenshots/.

Thành viên 3 Nguyễn Tri Nguyễn thực hiện: Data-Driven, Parallel & Report:
Cấu hình appsettings.json, Config/TestSettings.cs, Tests/BaseTest.cs (đọc cấu hình, bật [Parallelizable(ParallelScope.Fixtures)], logging, chụp ảnh trong TearDown khi fail/bug).
Mở rộng TestData/bug_detection_cases.json (≥ 6 case trên standard_user, problem_user, visual_user) và viết test dùng [TestCaseSource].
Đảm bảo xuất báo cáo .trx qua dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults.

Thành viên 4 Bùi Thái Hòa thực hiện: AI Audit, Git PR, CI/CD & Docs:
Thẩm định Tests/AI_Generated_Draft.cs, ghi prompt + bảng GIỮ/BỎ/SỬA + lỗi AI vào AI_Audit_Report.md và sửa code chuẩn.

Thành Viên 5 Quách Tùng Bách Điều phối nhánh Git, tạo & merge ≥ 2 Pull Request vào main với Conventional Commits.
Hoàn thiện .github/workflows/tests.yml (Chrome Headless + upload .trx) và README.md (badge CI, thành viên, hướng dẫn, ảnh minh họa).
