@echo off
cd /d "%~dp0"
where mvn >nul 2>nul
if errorlevel 1 (
  echo Maven was not found. Install Apache Maven 3.9+ and add its bin folder to PATH.
  pause
  exit /b 1
)
mvn exec:java
pause
