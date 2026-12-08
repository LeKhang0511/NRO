@echo off
cd /d "%~dp0.."

echo [1/2] Dang khoi dong Database ^& Backend (Docker Compose)...
docker compose up -d
if errorlevel 1 (
    echo Loi: Khong the khoi dong Docker Compose. Hay dam bao Docker Desktop dang chay!
    pause
    exit /b 1
)

timeout /t 3 /nobreak >nul

echo [2/2] Dang mo Game Client...
if exist "build\PC\DragonBoy CommunityMod.exe" (
    start "" "build\PC\DragonBoy CommunityMod.exe"
) else (
    start "" "C:\Program Files\Unity\Hub\Editor\2023.2.20f1\Editor\Unity.exe" -projectPath "fe\GameProject\DragonBoy"
)
