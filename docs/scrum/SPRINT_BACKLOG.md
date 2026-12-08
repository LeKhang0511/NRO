# Sprint 1 Backlog — Foundation & Quality Gate

- **Thời gian:** 2 tuần (Sprint 1)
- **Sprint Goal:** *"Ổn định môi trường Dev/CI, hoàn thiện luồng migration PostgreSQL và đưa bộ unit test Backend đầu tiên vào CI."*
- **Tổng Story Points cam kết:** 13 SP (`US-02`, `US-03`, `US-05`)

---

## Danh sách Công việc (Sprint Tasks)

| Task ID | User Story | Công việc cụ thể | Thành phần | Effort | Trạng thái |
| :--- | :---: | :--- | :---: | :---: | :---: |
| **T1.1** | US-02 | Kiểm tra chỗ đọc `config.json` trong `be/Sources/` và hỗ trợ override `NRO_DB_*` từ env | `BE` | 3h | `Todo` |
| **T1.2** | US-02 | Cập nhật `.env.example` và test chạy `dotnet run` trực tiếp trên máy host | `BE` | 1h | `Todo` |
| **T2.1** | US-03 | Đưa schema/data chuẩn từ `db/pg_converted/` thành `db/migrations/V001__initial_schema.sql` | `DB` | 4h | `Todo` |
| **T2.2** | US-03 | Kiểm thử khởi tạo sạch Docker volume + xác nhận job `db-init-check` trên GitHub Actions pass | `DB / CI` | 2h | `Todo` |
| **T3.1** | US-05 | Khởi tạo `tests/be/NRO.Tests.csproj` (xUnit) và tham chiếu `be/NRO_9SAO.csproj` | `QA / BE` | 2h | `Todo` |
| **T3.2** | US-05 | Viết tối thiểu 5 unit test cho logic tính toán/validation cốt lõi trong `be/Sources/` | `QA / BE` | 4h | `Todo` |
| **T3.3** | US-05 | Xác nhận job `be-build-test` trong `.github/workflows/ci.yml` chạy và pass `dotnet test` | `CI` | 1h | `Todo` |

---

## Quy ước cập nhật trạng thái
- Khi bắt đầu làm task: tạo nhánh từ `main` theo format `feat/us-02-env-config` hoặc `fix/...`.
- Khi mở Pull Request: liên kết Issue/Story (`Closes #...`) và tick đủ checklist trong [.github/PULL_REQUEST_TEMPLATE.md](../../.github/PULL_REQUEST_TEMPLATE.md).
- Chỉ chuyển sang `Done` khi đáp ứng đầy đủ [Definition of Done](./DEFINITION_OF_DONE.md).
