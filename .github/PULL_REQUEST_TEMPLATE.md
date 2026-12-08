## Mô tả thay đổi
<!-- Tóm tắt ngắn gọn thay đổi và liên kết tới User Story / Issue (ví dụ: Closes #12) -->

## Loại thay đổi
- [ ] Feature (User Story mới)
- [ ] Bugfix
- [ ] Refactor / Tech Debt
- [ ] Documentation / Config

## Definition of Done (DoD)
- [ ] Code build thành công (`dotnet build` cho `be/` hoặc Unity build cho `fe/`)
- [ ] Đã kiểm thử local (Docker Compose / Client-Server kết nối ổn định)
- [ ] Không commit file build, log hoặc secrets (`.env`, `bin/`, `obj/`, `svlogs/`)
- [ ] Đã cập nhật `db/migrations/` (nếu có thay đổi schema DB)
- [ ] Đã cập nhật tài liệu liên quan (nếu cần)
