# Product Backlog — Ngọc Rồng Online (NRO)

Tài liệu quản lý toàn bộ yêu cầu sản phẩm theo **Epic** và **User Story**, đồng bộ trực tiếp với cấu trúc monorepo (`be/`, `fe/`, `db/`, `tests/`, `.github/`).

---

## Tổng quan Epics
| Epic ID | Tên Epic | Mục tiêu chính |
| :---: | :--- | :--- |
| **E1** | Core Infrastructure & CI/CD | Docker Compose, GitHub Actions CI/CD, quản lý cấu hình đa môi trường |
| **E2** | Database & Migration Stability | Chuẩn hóa PostgreSQL 16, migration theo Sprint, seed dữ liệu dev |
| **E3** | Backend Gameplay & Security | Ổn định server C# (.NET 6), bảo mật kết nối/account, tối ưu hiệu năng |
| **E4** | Cross-Platform Unity Client | Build mượt trên PC, Android (IL2CPP) và xử lý tương thích iOS |
| **E5** | Automated Testing & QA | Unit test & Integration test cho Backend (`tests/be/`) và Client |

---

## Danh sách User Stories (Ưu tiên theo thứ tự)

### Epic E1: Core Infrastructure & CI/CD
- **US-01** `[P0 | 3 SP | Done]` — **Chuẩn hóa cấu trúc Monorepo & CI/CD**
  - *Là* Tech Lead, *tôi muốn* repo có `.gitignore`, `.env.example`, `scripts/` và GitHub Actions CI/CD, *để* team làm việc theo Sprint không bị xung đột file build và luôn kiểm chứng được code trước khi merge.
  - *Phạm vi:* `.gitignore`, `.env.example`, `.github/workflows/ci.yml`, `.github/workflows/cd-be-ghcr.yml`, `docker-compose.yml`.
  - *Acceptance Criteria:*
    - [x] `ci.yml` tự động chạy build `.NET 6`, kiểm tra Docker và test SQL init.
    - [x] `docker-compose.yml` có `healthcheck` cho PostgreSQL và profile `dev` cho Adminer.

- **US-02** `[P0 | 3 SP | Todo]` — **Tách cấu hình môi trường BE bằng Environment Variables**
  - *Là* Backend Dev, *tôi muốn* `be/` đọc chuỗi kết nối PostgreSQL từ biến môi trường (fallback về `be/config.json`), *để* chạy `dotnet run` trên máy host (`localhost`) hoặc Docker (`postgres`) mà không phải sửa tay `config.json`.
  - *Phạm vi:* `be/Sources/`, `be/config.json`, `.env.example`.
  - *Acceptance Criteria:*
    - [ ] Khi set `NRO_DB_HOST=localhost`, `dotnet run` kết nối được DB local.
    - [ ] Khi chạy trong Docker Compose, mặc định dùng `host=postgres` từ `config.json` hoặc env.

### Epic E2: Database & Migration Stability
- **US-03** `[P0 | 5 SP | Todo]` — **Nạp & xác thực toàn bộ dữ liệu PostgreSQL từ `pg_converted/`**
  - *Là* Database Dev, *tôi muốn* đưa script khởi tạo schema & data từ `db/pg_converted/` vào luồng `db/migrations/` chuẩn, *để* bất kỳ thành viên nào chạy `docker compose up -d` đều có đủ bảng `nro_9sao_acc` và `nro_9sao_data` để chơi ngay.
  - *Phạm vi:* `db/init/`, `db/migrations/`, `db/pg_converted/`.
  - *Acceptance Criteria:*
    - [ ] Container `nro_postgres` khởi tạo sạch không lỗi SQL.
    - [ ] Job `db-init-check` trong CI pass 100% với các file migration mới.

- **US-04** `[P1 | 3 SP | Todo]` — **Tạo dữ liệu mẫu (Seed Data) cho môi trường Dev/QA**
  - *Là* QA/Tester, *tôi muốn* có script `db/seeds/dev_seed.sql` tạo sẵn tài khoản test (Admin + Player thường + vật phẩm cơ bản), *để* kiểm thử nhanh mỗi Sprint Review.
  - *Phạm vi:* `db/seeds/`.
  - *Acceptance Criteria:*
    - [ ] Chạy idempotent (`ON CONFLICT DO NOTHING`) không lỗi khi chạy lại nhiều lần.

### Epic E5: Automated Testing & QA
- **US-05** `[P0 | 5 SP | Todo]` — **Khởi tạo bộ Unit Test đầu tiên cho Backend (`tests/be/`)**
  - *Là* Backend Dev, *tôi muốn* tạo project xUnit `tests/be/NRO.Tests.csproj` tham chiếu `be/NRO_9SAO.csproj`, *để* CI thực sự chạy `dotnet test` trên mỗi Pull Request.
  - *Phạm vi:* `tests/be/`, `.github/workflows/ci.yml`.
  - *Acceptance Criteria:*
    - [ ] Có ít nhất 5 unit test cho các hàm xử lý dữ liệu/tính toán lõi trong `be/Sources/`.
    - [ ] `dotnet test tests --configuration Release` pass trên GitHub Actions.

### Epic E3: Backend Gameplay & Security
- **US-06** `[P1 | 5 SP | Todo]` — **Kiểm tra & nâng cấp bảo mật mật khẩu / session đăng nhập**
  - *Là* Backend Dev, *tôi muốn* rà soát luồng đăng nhập trong `be/Sources/` để đảm bảo không log thông tin nhạy cảm và chống brute-force cơ bản, *để* bảo vệ tài khoản người chơi.
  - *Phạm vi:* `be/Sources/`.

- **US-07** `[P2 | 5 SP | Todo]` — **Logging có cấu trúc & Health Endpoint cho Server**
  - *Là* DevOps/Admin, *tôi muốn* chuẩn hóa log Serilog của `be/` (stdout cho Docker) và thêm cơ chế kiểm tra trạng thái server, *để* dễ theo dõi lỗi trong `docker logs nro_be`.
  - *Phạm vi:* `be/Sources/`, `be/NRO_9SAO.csproj`.

### Epic E4: Cross-Platform Unity Client
- **US-08** `[P1 | 3 SP | Todo]` — **Cấu hình Server List linh hoạt cho Client Unity**
  - *Là* Frontend Dev, *tôi muốn* tách cấu hình IP/Port server (`127.0.0.1:14445` cho Dev, domain/IP thật cho Prod) trong `fe/GameProject/DragonBoy`, *để* chuyển môi trường test nhanh mà không sửa cứng trong code.
  - *Phạm vi:* `fe/GameProject/DragonBoy/Assets/`.

- **US-09** `[P1 | 5 SP | Todo]` — **Chuẩn hóa quy trình Build Android (APK/AAB - IL2CPP ARM64)**
  - *Là* Mobile Dev, *tôi muốn* kiểm thử và ghi nhận preset build Android chuẩn trong `fe/GameProject/DragonBoy`, *để* xuất `.apk` cài đặt và kết nối được tới `nro_be` qua mạng LAN.
  - *Phạm vi:* `fe/GameProject/DragonBoy/ProjectSettings/`, `docs/ARCHITECTURE_AND_BUILD.md`.

- **US-10** `[P2 | 8 SP | Todo]` — **Xử lý tương thích iOS (loại bỏ/cô lập plugin Desktop-only)**
  - *Là* Mobile Dev, *tôi muốn* bọc `#if !UNITY_IOS` cho `MonoHook` và `StandaloneFileBrowser` (hoặc đồng bộ base từ `NRO_References/Mod-nro-unity`), *để* build được Xcode project cho iOS với IL2CPP AOT.
  - *Phạm vi:* `fe/GameProject/DragonBoy/Assets/MonoHook/`, `fe/GameProject/DragonBoy/Assets/StandaloneFileBrowser/`.
