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

- **US-02** `[P0 | 3 SP | Done]` — **Tách cấu hình môi trường BE bằng Environment Variables**
  - *Là* Backend Dev, *tôi muốn* `be/` đọc chuỗi kết nối PostgreSQL từ biến môi trường (fallback về `be/config.json`), *để* chạy `dotnet run` trên máy host (`localhost`) hoặc Docker (`postgres`) mà không phải sửa tay `config.json`.
  - *Phạm vi:* `be/Sources/`, `be/config.json`, `.env.example`.
  - *Acceptance Criteria:*
    - [x] Khi set `NRO_DB_HOST=localhost`, `dotnet run` kết nối được DB local.
    - [x] Khi chạy trong Docker Compose, mặc định dùng `host=postgres` từ `config.json` hoặc env.

### Epic E2: Database & Migration Stability
- **US-03** `[P0 | 5 SP | Superseded]` — **Nạp & xác thực toàn bộ dữ liệu PostgreSQL từ `pg_converted/`** *(Đã gộp và mở rộng thành `US-11`, `US-12` trong Sprint 2)*
  - *Là* Database Dev, *tôi muốn* đưa script khởi tạo schema & data từ `db/pg_converted/` vào luồng `db/migrations/` chuẩn, *để* bất kỳ thành viên nào chạy `docker compose up -d` đều có đủ bảng `nro_9sao_acc` và `nro_9sao_data` để chơi ngay.
  - *Phạm vi:* `db/init/`, `db/migrations/`, `db/pg_converted/`.
  - *Acceptance Criteria:*
    - [ ] Container `nro_postgres` khởi tạo sạch không lỗi SQL.
    - [ ] Job `db-init-check` trong CI pass 100% với các file migration mới.

- **US-04** `[P1 | 3 SP | Superseded]` — **Tạo dữ liệu mẫu (Seed Data) cho môi trường Dev/QA** *(Đã gộp thành `US-13` trong Sprint 2)*
  - *Là* QA/Tester, *tôi muốn* có script `db/seeds/dev_seed.sql` tạo sẵn tài khoản test (Admin + Player thường + vật phẩm cơ bản), *để* kiểm thử nhanh mỗi Sprint Review.
  - *Phạm vi:* `db/seeds/`.
  - *Acceptance Criteria:*
    - [ ] Chạy idempotent (`ON CONFLICT DO NOTHING`) không lỗi khi chạy lại nhiều lần.

### Epic E5: Automated Testing & QA
- **US-05** `[P0 | 5 SP | Done]` — **Khởi tạo bộ Unit Test đầu tiên cho Backend (`tests/be/`)**
  - *Là* Backend Dev, *tôi muốn* tạo project xUnit `tests/be/NRO.Tests.csproj` tham chiếu `be/NRO_9SAO.csproj`, *để* CI thực sự chạy `dotnet test` trên mỗi Pull Request.
  - *Phạm vi:* `tests/be/`, `.github/workflows/ci.yml`.
  - *Acceptance Criteria:*
    - [x] Có ít nhất 5 unit test cho các hàm xử lý dữ liệu/tính toán lõi trong `be/Sources/`.
    - [x] `dotnet test tests --configuration Release` pass trên GitHub Actions.

### Epic E3: Backend Gameplay & Security
- **US-06** `[P1 | 5 SP | Todo]` — **Kiểm tra & nâng cấp bảo mật mật khẩu / session đăng nhập**
  - *Là* Backend Dev, *tôi muốn* rà soát luồng đăng nhập trong `be/Sources/` để đảm bảo không log thông tin nhạy cảm và chống brute-force cơ bản, *để* bảo vệ tài khoản người chơi.
  - *Phạm vi:* `be/Sources/`.

- **US-07** `[P2 | 5 SP | In Progress]` — **Logging có cấu trúc & Health Endpoint cho Server**
  - *Là* DevOps/Admin, *tôi muốn* chuẩn hóa log Serilog của `be/` (stdout cho Docker) và thêm cơ chế kiểm tra trạng thái server, *để* dễ theo dõi lỗi trong `docker logs nro_be`.
  - *Phạm vi:* `be/Sources/`, `be/NRO_9SAO.csproj`.

- **US-17** `[P1 | 5 SP | In Progress]` — **Chống SQL Injection (Parameterized Queries) & chuẩn hóa Exception Handling**
  - *Là* Backend Dev, *tôi muốn* thay 27 truy vấn ghép chuỗi trong `be/Sources/DatabaseManager/` sang `NpgsqlParameter` và rà soát 336 khối `catch (Exception)` trong `be/Sources/`, *để* tránh lỗi bảo mật và nuốt lỗi âm thầm.
  - *Phạm vi:* `be/Sources/DatabaseManager/`, `be/Sources/`.

- **US-18** `[P1 | 3 SP | Done]` — **Nâng cấp Backend từ .NET 6 (EOL) lên .NET 8 LTS**
  - *Là* Tech Lead, *tôi muốn* cập nhật `be/NRO_9SAO.csproj`, `be/Dockerfile` và `.github/workflows/ci.yml` lên `.NET 8 LTS`, *để* đảm bảo bản vá bảo mật và hỗ trợ dài hạn.
  - *Phạm vi:* `be/NRO_9SAO.csproj`, `be/Dockerfile`, `.github/workflows/ci.yml`.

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

### Vertical Slice & Gameplay (Ưu tiên cho người chơi)
- **US-11** `[P0 | 5 SP | Todo]` — **Hoàn thiện PostgreSQL Schema (`nro_9sao_acc`, `nro_9sao_data`)**
  - *Là* Database Dev, *tôi muốn* có đầy đủ bảng, khóa chính/ngoại và index trong `db/migrations/`, *để* hệ thống lưu trữ tài khoản, nhân vật, vật phẩm, kỹ năng và nhiệm vụ nhất quán.
- **US-12** `[P0 | 8 SP | Done]` — **Import & kiểm chứng dữ liệu MySQL sang PostgreSQL**
  - *Là* Database Dev, *tôi muốn* import thành công `db/pg_converted/` vào PostgreSQL 16 và đối chiếu kiểu dữ liệu/sequence, *để* game có dữ liệu quái, NPC, map và vật phẩm đầy đủ.
- **US-13** `[P1 | 3 SP | Done]` — **Tạo Seed Data chuẩn cho QA (`db/seeds/`)**
  - *Là* QA, *tôi muốn* có script seed tài khoản test và nhân vật mẫu chạy idempotent, *để* kiểm thử nhanh mỗi Sprint Review.
- **US-14** `[P0 | 5 SP | Todo]` — **Đăng ký & Đăng nhập tài khoản từ Unity Client**
  - *Là* Người chơi, *tôi muốn* đăng ký và đăng nhập bằng tài khoản lưu trong `nro_9sao_acc`, *để* vào được màn hình chọn nhân vật an toàn.
- **US-15** `[P0 | 5 SP | Todo]` — **Tạo, chọn và lưu nhân vật vào PostgreSQL**
  - *Là* Người chơi, *tôi muốn* tạo nhân vật mới, thoát game và đăng nhập lại vẫn giữ nguyên chỉ số/vị trí, *để* không bị mất tiến trình.
- **US-16** `[P0 | 5 SP | In Progress]` — **Kiểm thử tích hợp Database & Vertical Slice cơ bản**
  - *Là* Team Dev, *tôi muốn* có integration test và kiểm thử luồng `Đăng nhập -> Chọn nhân vật -> Vào map -> Di chuyển -> Chiến đấu -> Lưu`, *để* xác nhận game chạy ổn định end-to-end.

---

## Lộ trình phát triển đề xuất (8 Sprint — mỗi Sprint 2 tuần)
| Sprint | Mục tiêu | Kết quả cần đạt |
| :---: | :--- | :--- |
| **Sprint 1** | Foundation | CI, config `NRO_DB_*`, unit test đầu tiên *(Đã xong phần hạ tầng)* |
| **Sprint 2** | Database Foundation | Schema PostgreSQL, import dữ liệu `pg_converted/`, Seed Data |
| **Sprint 3** | Account & Character | Đăng ký, đăng nhập, tạo/chọn/lưu nhân vật, integration test DB |
| **Sprint 4** | Network & World | Kết nối TCP Unity–BE, vào map, đồng bộ di chuyển |
| **Sprint 5** | Gameplay | Chiến đấu, kỹ năng, HP/MP/EXP, vật phẩm và nhiệm vụ cơ bản |
| **Sprint 6** | Graphics & UX | Cải tiến sprite 2D, animation, hiệu ứng, UI/UX |
| **Sprint 7** | Platform & Security | Nâng cấp `.NET` LTS, bảo mật, Android IL2CPP, cô lập plugin iOS |
| **Sprint 8** | Admin, QA & Release | Admin Dashboard, kiểm thử tải, phát hành Beta |
