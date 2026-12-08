# Sprint 2 Backlog — Database Foundation

- **Thời gian:** 2 tuần (Sprint 2)
- **Sprint Goal:** *"Hoàn thiện schema PostgreSQL (`nro_9sao_acc`, `nro_9sao_data`), import & kiểm chứng dữ liệu từ `db/pg_converted/`, và có Seed Data chuẩn cho QA."*
- **Tổng Story Points cam kết:** 16 SP (`US-11`, `US-12`, `US-13`) *(đã tách phần Account/Character sang [Sprint 3](./SPRINT_3_BACKLOG.md) để giảm tải)*

---

## Danh sách User Stories & Tasks

| Story | Tên | SP | Thành phần | Trạng thái |
| :---: | :--- | :---: | :---: | :---: |
| **US-11** | Hoàn thiện PostgreSQL Schema (`nro_9sao_acc`, `nro_9sao_data`) | 5 | `DB` | `Todo` |
| **US-12** | Import & kiểm chứng dữ liệu từ `db/pg_converted/` | 8 | `DB` | `Todo` |
| **US-13** | Tạo Seed Data (`db/seeds/dev_seed.sql`) cho QA | 3 | `DB / QA` | `Todo` |

---

## Tiêu chí nghiệm thu cuối Sprint 2
- [ ] Container `nro_postgres` khởi tạo sạch, có đầy đủ bảng, khóa ngoại, sequence và index trong `nro_9sao_acc` và `nro_9sao_data`.
- [ ] Job `db-init-check` trên GitHub Actions chạy toàn bộ migration và xác nhận schema thành công.
- [ ] `db/seeds/dev_seed.sql` chạy idempotent và tạo được dữ liệu test chuẩn cho QA.
