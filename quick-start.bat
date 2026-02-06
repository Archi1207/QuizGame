@echo off
cls
echo ==================================
echo 🎮 QuizGame - Quick Start Setup
echo ==================================
echo.

REM Check if .NET SDK is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ❌ .NET SDK is not installed. Please install .NET 8.0 SDK
    pause
    exit /b 1
)

REM Check if Node.js is installed
node --version >nul 2>&1
if errorlevel 1 (
    echo ❌ Node.js is not installed. Please install Node.js
    pause
    exit /b 1
)

echo ✅ .NET SDK detected
node --version | findstr . >nul
echo ✅ Node.js detected
echo.

REM Navigate to backend
echo 📦 Setting up Backend...
cd backend\QuizGame.API
echo    - Restoring NuGet packages...
dotnet restore >nul 2>&1
echo    ✅ Backend setup complete
cd ..\..

REM Navigate to frontend
echo 📦 Setting up Frontend...
cd frontend\quiz-game
echo    - Installing npm dependencies...
call npm install >nul 2>&1
echo    ✅ Frontend setup complete
cd ..\..

echo.
echo ==================================
echo ✅ Setup Complete!
echo ==================================
echo.
echo 🚀 To start the application:
echo.
echo Terminal 1 - Backend:
echo   cd backend\QuizGame.API
echo   dotnet run
echo.
echo Terminal 2 - Frontend:
echo   cd frontend\quiz-game
echo   npm start
echo.
echo 📱 Frontend will open at: http://localhost:4200
echo 🔌 Backend API at: http://localhost:5196/api
echo.
echo ⚠️  Don't forget to:
echo    1. Create MongoDB Atlas account
echo    2. Add connection string to appsettings.json
echo    3. Check SETUP_GUIDE.md for detailed instructions
echo.
pause
