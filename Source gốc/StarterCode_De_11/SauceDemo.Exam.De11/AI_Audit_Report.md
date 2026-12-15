# BÁO CÁO THẨM ĐỊNH AI (Y7) — ĐỀ 11: Kiểm thử Phát hiện Bug Thực tế trên problem_user & Chụp ảnh Bằng chứng

- **Nhóm:** ...
- **Thành viên phụ trách chính (M4):** ...
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case
> *(Dán nguyên văn prompt nhóm đã nhập cho AI tại đây)*

```text
[Dán prompt của nhóm tại đây]
```

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Yêu cầu: ghi rõ lý do loại/sửa ít nhất **3 test case**)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1   |                           | GIỮ                         |                |
| 2   |                           | SỬA                         |                |
| 3   |                           | BỎ                          |                |
| 4   |                           | BỎ                          |                |
| 5   |                           | BỎ                          |                |

## 3. Biên bản Bắt lỗi AI (BẮT BUỘC — đối chiếu `Tests/AI_Generated_Draft.cs`)
> *(Ghi lại tối thiểu 2–3 lỗi nhóm đã phát hiện trong `AI_Generated_Draft.cs` hoặc từ câu trả lời của AI)*

| STT | Loại lỗi (Locator bịa / Thread.Sleep / Assert sai nghiệp vụ) | Đoạn code AI viết sai | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|--------------------------------------------------------------|-----------------------|--------------------------------------------------------|------------------|
| 1   |                                                              |                       |                                                        |                  |
| 2   |                                                              |                       |                                                        |                  |
| 3   |                                                              |                       |                                                        |                  |

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [ ] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [ ] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (ưu tiên `data-test` / `id`).
- [ ] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [ ] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (không assert lỏng lẻo hoặc bịa nội dung).
- [ ] 5. Không hardcode URL/credentials/dữ liệu test (đã tách ra `appsettings.json` và `TestData/*.json`).
- [ ] 6. Chạy xanh ổn định 3 lần liên tiếp ở cả local và Chrome headless CI.
