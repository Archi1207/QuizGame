#!/bin/bash

echo "=================================="
echo "🎮 QuizGame - Quick Start Setup"
echo "=================================="
echo ""

# Check if .NET SDK is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK is not installed. Please install .NET 8.0 SDK"
    exit 1
fi

# Check if Node.js is installed
if ! command -v node &> /dev/null; then
    echo "❌ Node.js is not installed. Please install Node.js"
    exit 1
fi

echo "✅ .NET $(dotnet --version) detected"
echo "✅ Node.js $(node --version) detected"
echo ""

# Navigate to backend
echo "📦 Setting up Backend..."
cd backend/QuizGame.API || exit
echo "   - Restoring NuGet packages..."
dotnet restore > /dev/null 2>&1
echo "   ✅ Backend setup complete"
cd ../.. || exit

# Navigate to frontend
echo "📦 Setting up Frontend..."
cd frontend/quiz-game || exit
echo "   - Installing npm dependencies..."
npm install > /dev/null 2>&1
echo "   ✅ Frontend setup complete"
cd ../.. || exit

echo ""
echo "=================================="
echo "✅ Setup Complete!"
echo "=================================="
echo ""
echo "🚀 To start the application:"
echo ""
echo "Terminal 1 - Backend:"
echo "  cd backend/QuizGame.API"
echo "  dotnet run"
echo ""
echo "Terminal 2 - Frontend:"
echo "  cd frontend/quiz-game"
echo "  npm start"
echo ""
echo "📱 Frontend will open at: http://localhost:4200"
echo "🔌 Backend API at: http://localhost:5196/api"
echo ""
echo "⚠️  Don't forget to:"
echo "   1. Create MongoDB Atlas account"
echo "   2. Add connection string to appsettings.json"
echo "   3. Check SETUP_GUIDE.md for detailed instructions"
