@echo off
cd /d "%~dp0.."

echo Dang dung Database ^& Backend (Docker Compose)...
docker compose down
echo Da dung xong!
pause
