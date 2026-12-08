# Hướng dẫn thiết lập GitHub Projects (Scrum Board) & Branch Protection

Tài liệu này giúp đồng bộ quy trình Scrum của repo [LeKhang0511/NRO](https://github.com/LeKhang0511/NRO) lên **GitHub Projects**.

---

## 1. Tạo Labels & Seed Issues cho Sprint 1 (Tự động bằng Script)
Nếu máy bạn đã cài [GitHub CLI (`gh`)](https://cli.github.com/) và đã đăng nhập (`gh auth login`), chạy script sau từ thư mục gốc `NRO`:

```powershell
.\scripts\setup-github-scrum.ps1
```

Script sẽ tự động:
1. Tạo các label chuẩn Scrum (`epic:E1..E5`, `priority:P0..P2`, `comp:be/fe/db/ci/qa`, `sprint:1`).
2. Tạo sẵn 3 Issues cho Sprint 1 (`US-02`, `US-03`, `US-05`) kèm Acceptance Criteria.

---

## 2. Cấu hình GitHub Projects v2 Board
1. Vào tab **Projects** trên GitHub repo `LeKhang0511/NRO` -> **New project** -> chọn template **Board** (hoặc **Iterative development**).
2. Đặt tên Board: `NRO - Scrum Board`.
3. Thiết lập các cột trạng thái (**Status**):
   - `Backlog` (Toàn bộ User Story chưa vào Sprint)
   - `Sprint Ready` (Đã chọn vào Sprint hiện tại)
   - `In Progress` (Đang code)
   - `In Review` (Đã mở PR, đang chờ CI & review)
   - `Done` (Đã merge vào `main` và đạt DoD)
4. Thêm Custom Fields:
   - `Priority` (Single select: `P0`, `P1`, `P2`)
   - `Story Points` (Number)
   - `Sprint` (Iteration — chu kỳ 2 tuần)
   - `Component` (Single select: `BE`, `FE`, `DB`, `CI/CD`, `QA`)

---

## 3. Bật Branch Protection cho nhánh `main` (Khuyên dùng)
Vào **Settings -> Branches -> Add branch protection rule**:
- **Branch name pattern:** `main`
- Bật **Require a pull request before merging**
- Bật **Require status checks to pass before merging** và chọn các job từ `ci.yml`:
  - `Backend Build & Test (.NET 6)`
  - `Docker Compose & Image Build Check`
  - `PostgreSQL Init & Migrations Check`
