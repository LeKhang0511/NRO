# Phân tích toàn bộ 15 Repo trong `NRO_References`

Bảng dưới đây đánh giá mức độ phù hợp của từng repository trong `NRO_References` với kiến trúc **FE Unity (PC, Android, iOS) + BE C# (.NET) + DB PostgreSQL**.

| STT | Repo trong `NRO_References` | Công nghệ chính | Đánh giá & Vai trò trong `NRO` | Vị trí hiện tại |
| :-: | :--- | :--- | :--- | :--- |
| 1 | `NRO_CSharp` | C# (.NET 6) | **Chọn làm BE chính (`be/`)**. Đã chuyển từ `MySql.Data` sang `Npgsql` (PostgreSQL). | `be/` |
| 2 | `Dragonboy` | Unity `2023.2.20f1` + C# | **Chọn làm FE chính (`fe/`) cho PC & Android**. Có sẵn `GameProject` và `QLTK`. *(Lưu ý: có `MonoHook` và `StandaloneFileBrowser`, cần gỡ khi build iOS).* | `fe/` |
| 3 | `Mod-nro-unity` | Unity `2022.3.62f1` LTS + C# | **Nền tảng sạch khuyên dùng cho iOS / Android / PC**. Không chứa plugin desktop-only (`MonoHook`, `StandaloneFileBrowser`), phù hợp IL2CPP AOT trên iOS. | `../NRO_References/Mod-nro-unity` |
| 4 | `DataNRO` | C# Headless + JSON/Assets | **Dữ liệu tham khảo** (item, quái, NPC, map). | `../NRO_References/DataNRO` |
| 5 | `QLTK-Nro` | C# WinForms/Socket | **Tool Dev/QA**: Quản lý nhiều tài khoản trên PC. | `../NRO_References/QLTK-Nro` |
| 6 | `NROIPChanger` | C# / C++ | **Tool Dev/QA**: Đổi IP server cho client Unity đã build. | `../NRO_References/NROIPChanger` |
| 7 | `ngoc-rong-online-linux` | Shell / Flatpak | **Tool**: Hỗ trợ chạy client trên Linux. | `../NRO_References/ngoc-rong-online-linux` |
| 8 | `NRO_Original` | Java 8 + MySQL | Chỉ tham khảo logic server Java cổ điển. | `../NRO_References/NRO_Original` |
| 9 | `nntruong-nro` | Java + MySQL | Chỉ tham khảo kiến trúc Client/Server Java. | `../NRO_References/nntruong-nro` |
| 10 | `ngoc-rong-online` | Java LibGDX + NestJS/Go | Bản remake kiến trúc khác (không dùng Unity/C#). | `../NRO_References/ngoc-rong-online` |
| 11 | `ngoc-rong-online-release` | JSON / Release | Bản phát hành của `ngoc-rong-online`. | `../NRO_References/ngoc-rong-online-release` |
| 12 | `dangph-nro` | Java LibGDX | **Trùng lặp** hoàn toàn với `ngoc-rong-online`. | `../NRO_References/dangph-nro` |
| 13 | `Nro-Offline` | PHP / Termux | Server offline chạy qua Termux/PHP, không dùng cho C#/PostgreSQL. | `../NRO_References/Nro-Offline` |
| 14 | `Nro-Offline_src` | PHP / Python | Mã nguồn phụ trợ cho bản offline. | `../NRO_References/Nro-Offline_src` |
| 15 | `Dragonboy-CommunityMod-Builds` | GitHub Actions CI | Chỉ chứa workflow tự động build bản mod. | `../NRO_References/Dragonboy-CommunityMod-Builds` |
