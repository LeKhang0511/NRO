# Sprint 3 Backlog — Account, Character & Integration Test

- **Thời gian:** 2 tuần (Sprint 3)
- **Sprint Goal:** *"Hoàn thiện luồng đăng ký, đăng nhập, tạo/chọn và lưu nhân vật vào PostgreSQL, kèm bộ Integration Test xác nhận dữ liệu."*
- **Tổng Story Points cam kết:** 15 SP (`US-14`, `US-15`, `US-16`)

---

## Danh sách User Stories & Tasks

| Story | Tên | SP | Thành phần | Trạng thái |
| :---: | :--- | :---: | :---: | :---: |
| **US-14** | Đăng ký & Đăng nhập tài khoản từ Unity Client | 5 | `BE / FE` | `Todo` |
| **US-15** | Tạo, chọn và lưu nhân vật vào PostgreSQL | 5 | `BE / FE / DB` | `Todo` |
| **US-16** | Kiểm thử tích hợp Database & Vertical Slice cơ bản | 5 | `QA / CI` | `In Progress` |

---

## Tiêu chí nghiệm thu cuối Sprint 3
- [ ] Người chơi đăng ký/đăng nhập được bằng tài khoản lưu trong `nro_9sao_acc`.
- [ ] Tạo/chọn nhân vật, thoát game và đăng nhập lại vẫn giữ nguyên chỉ số và vị trí trong `nro_9sao_data`.
- [ ] Có integration test kiểm chứng kết nối PostgreSQL và lưu/tải nhân vật trong `tests/be/`.
