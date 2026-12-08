# Sprint 2 Backlog — Database & Account Foundation

- **Thời gian:** 2 tuần (Sprint 2)
- **Sprint Goal:** *"Hoàn thiện schema & dữ liệu PostgreSQL, xác minh luồng đăng nhập, tạo/chọn và lưu nhân vật hoạt động end-to-end."*
- **Tổng Story Points cam kết:** 31 SP (`US-11`–`US-16`)

---

## Danh sách User Stories & Tasks

| Story | Tên | SP | Thành phần | Trạng thái |
| :---: | :--- | :---: | :---: | :---: |
| **US-11** | Hoàn thiện PostgreSQL Schema (`nro_9sao_acc`, `nro_9sao_data`) | 5 | `DB` | `Todo` |
| **US-12** | Import & kiểm chứng dữ liệu từ `db/pg_converted/` | 8 | `DB` | `Todo` |
| **US-13** | Tạo Seed Data (`db/seeds/dev_seed.sql`) cho QA | 3 | `DB / QA` | `Todo` |
| **US-14** | Đăng ký & Đăng nhập tài khoản từ Unity Client | 5 | `BE / FE` | `Todo` |
| **US-15** | Tạo, chọn và lưu nhân vật vào PostgreSQL | 5 | `BE / FE / DB` | `Todo` |
| **US-16** | Kiểm thử tích hợp Database & Vertical Slice cơ bản | 5 | `QA / CI` | `Todo` |

---

## Tiêu chí nghiệm thu cuối Sprint 2
- [ ] Container `nro_postgres` khởi tạo sạch, có đầy đủ bảng trong `nro_9sao_acc` và `nro_9sao_data`.
- [ ] Job `db-init-check` trên GitHub Actions chạy toàn bộ migration và xác nhận schema thành công.
- [ ] Người chơi đăng nhập được bằng tài khoản seed, tạo/chọn nhân vật, thoát ra đăng nhập lại vẫn giữ nguyên dữ liệu.
