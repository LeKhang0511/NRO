# Script tạo Labels và Sprint 1 Issues trên GitHub (yêu cầu GitHub CLI: gh)
$ErrorActionPreference = "Stop"
$Repo = "LeKhang0511/NRO"

if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
    Write-Error "Khong tim thay 'gh' CLI. Hay cai dat GitHub CLI (https://cli.github.com/) va chay 'gh auth login' truoc."
}

Write-Host "[1/2] Dang tao Scrum labels tren $Repo..." -ForegroundColor Cyan
$labels = @(
    @{ name = "priority:P0"; color = "B60205"; desc = "Uu tien cao nhat (Critical)" },
    @{ name = "priority:P1"; color = "D93F0B"; desc = "Uu tien cao" },
    @{ name = "priority:P2"; color = "FBCA04"; desc = "Uu tien trung binh" },
    @{ name = "comp:be";     color = "0E8A16"; desc = "Backend C# (.NET 6)" },
    @{ name = "comp:fe";     color = "1D76DB"; desc = "Frontend Unity / QLTK" },
    @{ name = "comp:db";     color = "5319E7"; desc = "Database PostgreSQL" },
    @{ name = "comp:ci";     color = "006B75"; desc = "CI/CD & Docker" },
    @{ name = "comp:qa";     color = "C5DEF5"; desc = "Automated Testing & QA" },
    @{ name = "sprint:1";    color = "BFD4F2"; desc = "Sprint 1" }
)

foreach ($l in $labels) {
    gh label create $l.name --repo $Repo --color $l.color --description $l.desc --force | Out-Null
}

Write-Host "[2/2] Dang tao Sprint 1 User Story Issues..." -ForegroundColor Cyan
gh issue create --repo $Repo `
    --title "[STORY] US-02: Tach cau hinh moi truong BE bang Environment Variables" `
    --label "priority:P0,comp:be,sprint:1" `
    --body "## User Story`n**La** Backend Dev, **toi muon** be/ doc chuoi ket noi PostgreSQL tu bien moi truong (fallback ve config.json), **de** chay local hoac Docker khong can sua tay file.`n`n## Acceptance Criteria`n- [ ] Ho tro override NRO_DB_HOST, NRO_DB_PORT, NRO_DB_USER, NRO_DB_PASSWORD.`n- [ ] Chay dotnet run tren host ket noi duoc localhost:5432."

gh issue create --repo $Repo `
    --title "[STORY] US-03: Nap & xac thuc du lieu PostgreSQL qua db/migrations/" `
    --label "priority:P0,comp:db,comp:ci,sprint:1" `
    --body "## User Story`n**La** Database Dev, **toi muon** dua schema/data tu db/pg_converted/ vao db/migrations/V001__initial_schema.sql, **de** moi thanh vien khoi tao DB dong bo.`n`n## Acceptance Criteria`n- [ ] Container nro_postgres khoi tao khong loi SQL.`n- [ ] Job db-init-check tren GitHub Actions pass 100%."

gh issue create --repo $Repo `
    --title "[STORY] US-05: Khoi tao bo Unit Test dau tien cho Backend (tests/be/)" `
    --label "priority:P0,comp:qa,comp:be,sprint:1" `
    --body "## User Story`n**La** Backend Dev, **toi muon** tao project xUnit tests/be/NRO.Tests.csproj, **de** CI thuc su chay dotnet test tren moi Pull Request.`n`n## Acceptance Criteria`n- [ ] Co it nhat 5 unit test cho logic loi trong be/Sources/.`n- [ ] Job be-build-test tren GitHub Actions pass dotnet test."

Write-Host "Hoan tat! Hay vao tab Issues va Projects tren GitHub de sap xep vao Sprint Board." -ForegroundColor Green
