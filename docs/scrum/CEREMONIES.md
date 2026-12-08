# Scrum Roles & Ceremonies — Ngọc Rồng Online (NRO)

Tài liệu chuẩn hóa vai trò và các sự kiện Scrum để vận hành thực tế theo từng Sprint 2 tuần.

---

## 1. Phân công vai trò (Scrum Team)
| Vai trò | Trách nhiệm chính | Thành viên phụ trách |
| :--- | :--- | :--- |
| **Product Owner (PO)** | Quản lý & ưu tiên Product Backlog, định nghĩa Acceptance Criteria | `@LeKhang0511` |
| **Scrum Master (SM)** | Điều phối sự kiện Scrum, gỡ vướng mắc (blockers), giữ kỷ luật DoD | `@LeKhang0511` |
| **Developers (BE/FE/DB/QA)** | Thiết kế, code, viết test, review PR và bàn giao Increment mỗi Sprint | `@LeKhang0511` |

---

## 2. Mẫu ghi nhận Daily Scrum (15 phút/ngày)
```markdown
### Daily Scrum — Ngày YYYY-MM-DD
- **[Tên thành viên]**:
  - Hôm qua đã làm: ...
  - Hôm nay sẽ làm: ...
  - Vướng mắc (Blocker): Không / ...
```

---

## 3. Mẫu biên bản Sprint Review (Cuối Sprint)
```markdown
### Sprint [Số] Review — Ngày YYYY-MM-DD
- **Sprint Goal:** ... (Đạt / Chưa đạt)
- **Increment đã demo:**
  - [ ] ...
- **Phản hồi & Điều chỉnh Backlog:**
  - ...
```

---

## 5. Lịch sử các buổi Scrum thực tế

### Sprint 1 Review — Ngày 2026-12-08
- **Sprint Goal:** Ổn định môi trường Dev/CI, hoàn thiện luồng migration PostgreSQL và đưa unit test Backend đầu tiên vào CI. (**Đạt một phần**)
- **Increment đã hoàn thành:**
  - [x] Chuẩn hóa Monorepo (`be/`, `fe/`, `db/`, `tests/`, `scripts/`, `docs/`), `.gitignore`, `.env.example`.
  - [x] `US-02`: Hỗ trợ override cấu hình PostgreSQL bằng biến môi trường `NRO_DB_*` trong `be/Sources/DatabaseManager/Manager.cs`.
  - [x] `US-05`: Tạo `tests/be/NRO.Tests.csproj` với 5 unit test, CI pass toàn bộ 3 job tại commit `8cf3908`.
- **Chuyển sang Sprint 2:** `US-03` (mở rộng thành `US-11`, `US-12`, `US-13`) để hoàn thiện schema & import dữ liệu PostgreSQL.

### Sprint 1 Retrospective — Ngày 2026-12-08
- **Điểm làm tốt (Keep):** Cấu trúc monorepo rõ ràng, CI/CD tự động phát hiện sớm lỗi compile và lỗi test.
- **Điểm cần cải thiện (Improve):**
  - Sprint 2 ban đầu (31 SP) quá nặng -> đã tách thành Sprint 2 (16 SP, Database) và Sprint 3 (15 SP, Account & Character).
  - Cần dùng GitHub Issues + Pull Requests cho mọi thay đổi từ Sprint 2 trở đi.
