# Definition of Done (DoD) — Ngọc Rồng Online (NRO)

Một User Story / Task chỉ được coi là **Done** khi thỏa mãn toàn bộ các tiêu chí dưới đây (đồng bộ với `.github/PULL_REQUEST_TEMPLATE.md` và `.github/workflows/ci.yml`):

## 1. Code & Cấu trúc
- [ ] Code nằm đúng phân hệ (`be/`, `fe/`, `db/`, `tests/`, `scripts/`, `docs/`).
- [ ] Không commit file build, log, cache hoặc thông tin nhạy cảm (`build/`, `be/bin/`, `be/obj/`, `be/svlogs/`, Unity `Library/`, `.env`).
- [ ] Không tạo nested `.git` trong thư mục con.

## 2. Kiểm thử & CI/CD (Tự động trên GitHub Actions)
- [ ] Job **`be-build-test`** pass (`dotnet restore`, `dotnet build --configuration Release`, và `dotnet test` nếu có test project).
- [ ] Job **`docker-build-check`** pass (`docker compose config -q` và build `be/Dockerfile` thành công).
- [ ] Job **`db-init-check`** pass (các file trong `db/init/*.sql` và `db/migrations/*.sql` chạy không lỗi trên PostgreSQL 16).

## 3. Kiểm thử thủ công (Local Verification)
- [ ] Nếu sửa `be/` hoặc `db/`: đã test chạy `docker compose up -d` và xác nhận `nro_postgres` (healthy) + `nro_be` chạy ổn định.
- [ ] Nếu sửa `fe/`: đã mở Unity `2023.2.20f1` kiểm tra không lỗi compile C# và kết nối được `127.0.0.1:14445`.

## 4. Quy trình & Tài liệu
- [ ] Pull Request có mô tả rõ ràng, liên kết User Story/Issue, và có ít nhất 1 người review (khi làm việc nhóm).
- [ ] Đã cập nhật `docs/` hoặc `README.md` nếu có thay đổi kiến trúc, biến môi trường hoặc cách chạy.
