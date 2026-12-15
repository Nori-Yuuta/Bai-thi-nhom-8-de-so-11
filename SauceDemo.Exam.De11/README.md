# SauceDemo.Exam.De11 — Đề 11: Bug Detection & Screenshot Evidence

> *(Thành viên 4 hoàn thiện README này theo tiêu chuẩn Y10: gắn badge GitHub Actions CI, mô tả dự án, cấu trúc thư mục, hướng dẫn chạy thật sự chạy được, và ảnh minh họa kết quả.)*

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao cùng AI (.NET) — FPT Polytechnic
- **Chủ đề:** Kiểm thử Phát hiện Bug Thực tế trên problem_user & Chụp ảnh Bằng chứng
- **Trang kiểm thử:** `https://www.saucedemo.com/`
- **Thành viên nhóm (4 người):**
  - Thành viên 1 (Architect / POM): ...
  - Thành viên 2 (Automation & Explicit Wait): ...
  - Thành viên 3 (Data-Driven, Parallel & Report): ...
  - Thành viên 4 (AI Audit, Git PR, CI/CD & Docs): ...

## 2. Công nghệ sử dụng
- .NET 8 / C#
- NUnit 4 + NUnit3TestAdapter
- Selenium WebDriver 4 + `WebDriverWait`
- GitHub Actions CI (Chrome Headless)

## 3. Cách chạy kiểm thử
```bash
dotnet restore
dotnet build
dotnet test --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

Chạy chế độ Headless giống CI:
```bash
HEADLESS=true dotnet test
```

## 4. Kết quả & Ảnh minh họa
- *(Chèn ảnh test chạy xanh 3 lần liên tiếp, báo cáo `.trx`, Pull Request đã merge và CI xanh từ thư mục `screenshots/`)*
