# Kiến trúc & Hướng dẫn Build Đa Nền Tảng (PC, Android, iOS)

## 1. Kiến trúc tổng thể
```text
+-----------------------------------+
|   FE: Unity Client (fe/)          |
|   - PC (Windows / macOS / Linux)  |
|   - Android (APK / AAB - IL2CPP)  |
|   - iOS (Xcode / IPA - IL2CPP)    |
+-----------------+-----------------+
                  | TCP Socket (Port 14445)
                  v
+-----------------------------------+
|   BE: C# .NET Server (be/)        |
|   - NRO_9SAO.csproj (.NET 6)      |
|   - Driver: Npgsql                |
+-----------------+-----------------+
                  | PostgreSQL Protocol (Port 5432)
                  v
+-----------------------------------+
|   DB: PostgreSQL 16 (db/)         |
|   - nro_9sao_data                 |
|   - nro_9sao_acc                  |
+-----------------------------------+
```

---

## 2. Database (`db/`)
1. Khởi chạy PostgreSQL (tự động tạo sẵn 2 database `nro_9sao_data` và `nro_9sao_acc` qua `db/init/01_create_databases.sql`):
   ```powershell
   cd c:\Users\khang\Desktop\HocTap\Games\NRO\db
   docker compose up -d
   ```
2. Nạp dữ liệu từ 2 file MySQL gốc trong `db/mysql_source/` (`nro_acc2.sql`, `nro_data2.sql`) sang PostgreSQL (có thể dùng `pgloader` hoặc script chuyển đổi DDL/DML).

---

## 3. Backend C# (`be/`)
1. Kiểm tra `be/config.json` (đã cấu hình sẵn `database.postgres` trỏ `postgres:5432` cho Docker Compose; nếu chạy `dotnet run` trực tiếp trên máy host, đổi `"host"` thành `"localhost"`).
2. Restore, build và chạy server:
   ```powershell
   cd c:\Users\khang\Desktop\HocTap\Games\NRO\be
   dotnet restore
   dotnet build
   dotnet run --project NRO_9SAO.csproj
   ```

---

## 4. Frontend Unity (`fe/`) — Build cho PC, Android & iOS

### A. Build cho PC (Windows / macOS / Linux)
- Mở `fe/GameProject/DragonBoy` bằng **Unity 2023.2.20f1**.
- Trỏ IP server về `127.0.0.1:14445` (hoặc IP LAN/VPS nếu chạy qua mạng).
- Vào **File > Build Settings > PC, Mac & Linux Standalone** -> chọn Target Platform -> **Build**.

### B. Build cho Android (APK / AAB)
- Trong **Build Settings**, chuyển sang **Android** (**Switch Platform**).
- Trong **Player Settings > Other Settings**:
  - Scripting Backend: **IL2CPP**
  - Target Architectures: bật **ARM64** (bắt buộc cho Google Play).
  - Internet Access: **Require**.
- Nhấn **Build** để xuất `.apk` hoặc `.aab`.

### C. Build cho iOS (Xcode / IPA)
> **Lưu ý quan trọng về iOS:**
> - `fe/` (`Dragonboy`) hiện có chứa `Assets/MonoHook/` và `Assets/StandaloneFileBrowser/` (chỉ hỗ trợ Desktop/JIT, sẽ lỗi khi compile IL2CPP AOT trên iOS).
> - **Cách 1 (Khuyên dùng):** Dùng `archive/clients/Mod-nro-unity` (Unity `2022.3.62f1` LTS) làm base sạch cho iOS vì không có 2 plugin trên.
> - **Cách 2:** Nếu build trực tiếp từ `fe/GameProject/DragonBoy`, cần xóa/vô hiệu hóa `MonoHook` và `StandaloneFileBrowser` (hoặc bọc `#if !UNITY_IOS`).
- Các bước build trên macOS:
  1. Trong **Build Settings**, chọn **iOS** -> **Switch Platform** -> **Build** ra thư mục Xcode project.
  2. Mở file `.xcodeproj` bằng **Xcode**, chọn **Signing & Capabilities** với Apple Developer Team của bạn.
  3. Build & Run lên thiết bị thật hoặc **Archive** để xuất `.ipa`.
