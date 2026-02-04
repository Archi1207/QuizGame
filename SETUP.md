# 🚀 Quick Start Guide

## One-Click Setup

### Windows PowerShell

Run this in the root directory:

```powershell
# Terminal 1: Start the Backend
cd backend/QuizGame.API
dotnet run

# Terminal 2: Start the Frontend
cd frontend/quiz-game
npm install
npm start
```

Then open `http://localhost:4200` in your browser.

---

## Step-by-Step Setup

### Step 1: Prerequisites Check
```bash
dotnet --version      # Should show .NET 10.0+
node --version        # Should show v18+
npm --version         # Should show 9+
```

### Step 2: Backend Setup
```bash
cd backend/QuizGame.API
dotnet restore
dotnet run
```
✅ Backend running on: `https://localhost:5001`

### Step 3: Frontend Setup (New Terminal)
```bash
cd frontend/quiz-game
npm install
npm start
```
✅ Frontend running on: `http://localhost:4200`

### Step 4: Open the Application
- Navigate to `http://localhost:4200`
- Enter your name
- Select a category
- Start playing!

---

## 🎯 What You'll See

1. **Welcome Screen**
   - Enter player name
   - Select quiz category

2. **Quiz Screen**
   - Question with 4 options
   - Progress bar
   - Navigation buttons

3. **Results Screen**
   - Final score with percentage
   - Detailed answer review
   - Replay option

---

## 🆘 Common Issues

| Issue | Solution |
|-------|----------|
| Port 5001 already in use | Change port: `dotnet run --urls="https://localhost:5002"` |
| Port 4200 already in use | Change port: `ng serve --port 4300` |
| npm modules not found | Run `npm install` again |
| CORS error | Ensure backend is running on correct port |
| HTTPS certificate error | Run `dotnet dev-certs https --trust` |

---

## 📦 Project Files

**Backend** - `backend/QuizGame.API/`
- Models for questions and results
- Controllers for API endpoints
- Service layer for business logic

**Frontend** - `frontend/quiz-game/`
- Quiz component with full UI
- Quiz service for API communication
- Beautiful CSS styling

---

## 🎨 Customize Your Quiz

### Add More Questions
Edit: `backend/QuizGame.API/Services/QuizService.cs`

### Change Colors
Edit: `frontend/quiz-game/src/app/components/quiz/quiz.component.css`

Look for:
```css
background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
```

---

## ✅ Verification Checklist

- [ ] .NET SDK installed
- [ ] Node.js installed
- [ ] Backend runs without errors
- [ ] Frontend runs without errors
- [ ] Can access http://localhost:4200
- [ ] Can complete a quiz
- [ ] Can see results

---

**All set! Start building!** 🎉
