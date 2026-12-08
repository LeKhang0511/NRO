# Database (PostgreSQL 16)

## 1. Khởi chạy PostgreSQL bằng Docker
```powershell
cd c:\Users\khang\Desktop\HocTap\Games\NRO
docker compose up -d postgres
```

Thông số kết nối mặc định:
- **Host:** `localhost` (trên máy host) hoặc `postgres` (trong mạng Docker Compose)
- **Port:** `5432`
- **User:** `nro`
- **Password:** `nro_password`
- **Databases:** `nro_9sao_data`, `nro_9sao_acc` (tự động tạo qua `db/init/01_create_databases.sql`)

## 2. Cấu trúc thư mục Database
- `init/`: Script SQL khởi tạo database ban đầu khi container PostgreSQL chạy lần đầu.
- `migrations/`: Script thay đổi schema theo từng Sprint (đặt tên dạng `V001__mo_ta.sql`).
- `seeds/`: Dữ liệu mẫu phục vụ môi trường Dev/Test.
- `mysql_source/`: 2 file dump MySQL gốc (`nro_acc2.sql`, `nro_data2.sql`).
- `pg_converted/`: 2 file SQL đã chuyển đổi sang PostgreSQL (`nro_acc2.pg.sql`, `nro_data2.pg.sql`) bằng `convert_mysql_to_pg.py`.
