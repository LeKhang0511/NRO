# Automated Tests (`tests/`)

Thư mục này chứa các bộ kiểm thử tự động phục vụ Definition of Done (DoD) trong mỗi Sprint:

- **`be/`**: Unit tests & Integration tests cho Backend C# (.NET 6 / xUnit hoặc NUnit).
- **`fe/`**: PlayMode / EditMode tests cho Unity Client (nếu tách ngoài `Assets/`).

## Chạy test Backend
```powershell
dotnet test
```
