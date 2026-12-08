# Ngọc Rồng Online (NRO) — Phần mềm Game Đa Nền Tảng

Cấu trúc dự án chuẩn hóa theo **Agile/Scrum** gồm **FE Unity (PC, Android, iOS) + BE C# (.NET 6) + DB PostgreSQL**:

```text
NRO/
├── .github/            # CI/CD workflows & Issue/PR templates (Definition of Done)
├── be/                 # Backend Server C# (.NET 6 + Npgsql + Dockerfile)
├── fe/                 # Frontend Client Unity (fe/GameProject/DragonBoy) + QLTK
├── db/                 # PostgreSQL init/, migrations/, seeds/, mysql_source/ & pg_converted/
├── tests/              # Automated tests (BE unit/integration tests)
├── scripts/            # Script khởi chạy/dừng game (StartGame.bat, StopGame.bat)
├── docs/               # Tài liệu kiến trúc, phân tích & hướng dẫn build
├── .env.example        # Mẫu biến môi trường (copy thành .env khi chạy local)
├── .gitignore          # Loại trừ build/, bin/, obj/, svlogs/, Unity Library/
├── docker-compose.yml  # Khởi chạy đồng bộ DB (5432) + BE (14445)
└── README.md
```

*(Toàn bộ 15 repo tham khảo gốc được lưu tại `../NRO_References`.)*

## Khởi chạy nhanh
1. **Cách 1 — Dùng script tự động (Windows):**
   Chạy `scripts\StartGame.bat` (tự động bật Docker Compose và mở PC client hoặc Unity Editor) và `scripts\StopGame.bat` để dừng.
2. **Cách 2 — Thủ công:**
   ```powershell
   cd c:\Users\khang\Desktop\HocTap\Games\NRO
   docker compose up -d
   ```
   Mở `fe/GameProject/DragonBoy` bằng Unity `2023.2.20f1`, trỏ IP `127.0.0.1:14445` rồi nhấn **Play** (xem thêm [docs/ARCHITECTURE_AND_BUILD.md](docs/ARCHITECTURE_AND_BUILD.md)).

## Quản lý dự án (Agile / Scrum)
- [Product Backlog](docs/scrum/PRODUCT_BACKLOG.md)
- [Sprint 1 Backlog](docs/scrum/SPRINT_BACKLOG.md) | [Sprint 2 Backlog](docs/scrum/SPRINT_2_BACKLOG.md) | [Sprint 3 Backlog](docs/scrum/SPRINT_3_BACKLOG.md)
- [Scrum Roles & Ceremonies](docs/scrum/CEREMONIES.md)
- [Definition of Done (DoD)](docs/scrum/DEFINITION_OF_DONE.md)
- [Thiết lập GitHub Projects](docs/scrum/GITHUB_PROJECTS_SETUP.md) (`scripts/setup-github-scrum.ps1`)
