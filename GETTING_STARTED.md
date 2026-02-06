# ✅ QuizGame - Getting Started Checklist

## 🎯 Your Complete Launch Plan

---

## PHASE 1: Prerequisites (Do This First!)

### Install Required Software
- [ ] **.NET 8 SDK**
  - Download: https://dotnet.microsoft.com/download
  - Verify: `dotnet --version` (should show 8.0.x)

- [ ] **Node.js LTS**
  - Download: https://nodejs.org
  - Verify: `node --version` && `npm --version`

- [ ] **Visual Studio Code** (Optional but recommended)
  - Download: https://code.visualstudio.com

### Verify Installations
```bash
# Run these commands in terminal
dotnet --version        # Should show 8.0.x
node --version          # Should show v18+ or v20+
npm --version           # Should show 9.x or 10.x
```

**Status: [ ] All software installed and verified**

---

## PHASE 2: MongoDB Setup (Critical!)

### Create MongoDB Atlas Account
- [ ] Go to https://www.mongodb.com/cloud/atlas
- [ ] Click "Register for free"
- [ ] Complete email verification
- [ ] Create password

### Create Free Database
- [ ] Click "Build a Database"
- [ ] Select **M0 FREE** tier (Important!)
- [ ] Choose cloud provider (AWS/Azure/GCP)
- [ ] Select closest region
- [ ] Click "Create Cluster"
- [ ] Wait 2-3 minutes for cluster to be ready

### Create Database User
- [ ] In MongoDB Atlas, go to **Database Access**
- [ ] Click **"Add New Database User"**
- [ ] Username: `quizmaster`
- [ ] Password: `Quiz123` (or choose your own)
- [ ] Make note of your password!
- [ ] Click **"Add User"**

### Configure IP Whitelist
- [ ] Go to **Network Access**
- [ ] Click **"Add IP Address"**
- [ ] Select **"Allow access from anywhere"** (for development only!)
- [ ] Click **"Confirm"**

### Get Connection String
- [ ] Go to **Databases** (left menu)
- [ ] Find your cluster, click **"Connect"**
- [ ] Select **"Drivers"**
- [ ] Choose **"Node.js"** (any driver works)
- [ ] Copy connection string that looks like:
  ```
  mongodb+srv://quizmaster:Quiz123@clusterX.xxxxx.mongodb.net/?retryWrites=true&w=majority&appName=QuizGame
  ```
- [ ] **Save this string! You need it in the next step**

### Update Backend Configuration
- [ ] Open `backend/QuizGame.API/appsettings.json`
- [ ] Find the MongoDB section:
  ```json
  "MongoDB": {
    "ConnectionString": "PASTE_YOUR_STRING_HERE"
  }
  ```
- [ ] Replace the connection string
- [ ] Save the file
- [ ] Example result:
  ```json
  "MongoDB": {
    "DatabaseName": "QuizGameDB",
    "ConnectionString": "mongodb+srv://quizmaster:Quiz123@cluster0.w1p82.mongodb.net/?retryWrites=true&w=majority&appName=QuizGame"
  }
  ```

**Status: [ ] MongoDB setup complete with connection string**

---

## PHASE 3: Backend Setup

### Navigate to Backend
- [ ] Open terminal/PowerShell
- [ ] Run: `cd backend/QuizGame.API`
- [ ] Verify you're in the right folder (should see `Program.cs`)

### Build Backend
- [ ] Run: `dotnet build`
- [ ] Watch for output: **"Build succeeded"**
- [ ] Should take about 10-15 seconds
- [ ] **Do NOT proceed if build fails**

### Start Backend API
- [ ] Run: `dotnet run`
- [ ] Wait for it to fully start (5-10 seconds)
- [ ] You should see:
  ```
  info: Microsoft.Hosting.Lifetime[14]
        Now listening on: http://localhost:5196
  ```
- [ ] Keep this terminal/window **OPEN AND RUNNING**

### Verify Backend is Working
- [ ] Open browser
- [ ] Visit: http://localhost:5196/api/health
- [ ] You should see:
  ```json
  {
    "status": "ok",
    "message": "API is running!"
  }
  ```
- [ ] Visit: http://localhost:5196/api/questions
- [ ] You should see a JSON array of questions (proves MongoDB connected!)

**Status: [ ] Backend running successfully on port 5196**

---

## PHASE 4: Frontend Setup

### Open NEW Terminal (Keep Backend Running!)
- [ ] Open a **NEW terminal window/tab**
- [ ] **Do NOT close the first terminal with backend!**

### Navigate to Frontend
- [ ] Run: `cd frontend/quiz-game`
- [ ] Verify: `ls` or `dir` shows `package.json`

### Install Dependencies (First Time Only)
- [ ] Run: `npm install`
- [ ] Wait 2-3 minutes for installation
- [ ] Should complete with: **"added X packages"**
- [ ] Ignore any warnings about peer dependencies

### Start Frontend
- [ ] Run: `npm start`
- [ ] Wait 30 seconds for webpack to compile
- [ ] Browser should **automatically open** to `http://localhost:4200`
- [ ] If not, manually visit: http://localhost:4200
- [ ] Keep this terminal **OPEN AND RUNNING**

### Verify Frontend is Working
- [ ] Page should load without errors
- [ ] No red error messages in browser console
- [ ] You should see the application interface

**Status: [ ] Frontend running successfully on port 4200**

---

## PHASE 5: Test the Application

### Test API Connection
- [ ] In browser console (F12 → Console tab)
- [ ] Paste and run:
  ```javascript
  fetch('http://localhost:5196/api/questions')
    .then(r => r.json())
    .then(data => console.log('Questions loaded:', data.length))
  ```
- [ ] Should show: **"Questions loaded: 20"**

### Test Complete Flow
- [ ] In frontend app, try to:
  - [ ] Load quiz questions
  - [ ] Select answers
  - [ ] Submit answers
  - [ ] View score/results

### Test API Directly (Optional)
- [ ] Open new browser tab
- [ ] Test endpoint: http://localhost:5196/api/questions
- [ ] Should show JSON of questions

**Status: [ ] Application fully tested and working**

---

## PHASE 6: Explore & Customize

### Review Documentation
- [ ] Read: `SETUP_GUIDE.md` - Full setup reference
- [ ] Read: `API_DOCUMENTATION.md` - All API endpoints
- [ ] Read: `IMPLEMENTATION_SUMMARY.md` - What was built

### Test Different API Endpoints
- [ ] Try: `/api/questions/random?count=5&category=Science`
- [ ] Try: `/api/results/leaderboard`
- [ ] Try: `/api/users` (should show 3 sample users)

### Add Questions (Optional)
Use this cURL command:
```bash
curl -X POST http://localhost:5196/api/questions \
  -H "Content-Type: application/json" \
  -d '{
    "text": "Your question here",
    "optionA": "Option A",
    "optionB": "Option B",  
    "optionC": "Option C",
    "optionD": "Option D",
    "correctAnswer": "A",
    "category": "MyCategory",
    "difficultyLevel": 2
  }'
```

**Status: [ ] Explored and tested customizations**

---

## 🔍 Troubleshooting Guide

### Backend Won't Start
```
Error: MongoDB connection failed
Fix: 
  1. Check connection string in appsettings.json
  2. Verify username/password are correct
  3. Check IP whitelist includes 0.0.0.0/0
```

### Frontend Shows CORS Error
```
Not expected - CORS already configured
If you see it:
  1. Check backend is running on 5196
  2. Check browser console for exact error
  3. Restart frontend (npm start)
```

### Can't Install npm Packages
```
Fix:
  1. Delete node_modules: rm -r node_modules
  2. Delete package-lock.json
  3. Run: npm install again
```

### Port Already in Use
```
Backend (5196):
  Windows: netstat -ano | findstr :5196
  Mac/Linux: lsof -i :5196
  Then kill the process

Frontend (4200):
  Windows: netstat -ano | findstr :4200
  Mac/Linux: lsof -i :4200
  Then kill the process
```

---

## 📊 Verification Checklist

### Backend Health Check
- [ ] Backend running on http://localhost:5196
- [ ] Health endpoint works: /api/health
- [ ] Questions API works: /api/questions
- [ ] Shows 20 questions in response
- [ ] Console shows "Now listening on: http://localhost:5196"

### Frontend Health Check
- [ ] Frontend running on http://localhost:4200
- [ ] Page loads without errors
- [ ] Browser console shows no red errors
- [ ] Can see application interface
- [ ] Can execute API calls from console

### Database Health Check
- [ ] MongoDB Atlas account logged in
- [ ] Can see cluster is "Active"
- [ ] Can see 4 collections in database:
  -[ ] questions (20 documents)
  - [ ] users (3 documents)
  - [ ] quiz_results (empty initially)
  - [ ] user_performances (empty initially)

---

## 🎯 Success Criteria

Your setup is complete when:

1. ✅ Backend running on http://localhost:5196
2. ✅ Frontend running on http://localhost:4200
3. ✅ MongoDB connected and seeded
4. ✅ API endpoints responding with data
5. ✅ Frontend can call backend APIs
6. ✅ No errors in browser console
7. ✅ No errors in backend terminal
8. ✅ Quiz questions load in frontend

---

## 📞 If You Get Stuck

1. **Check the docs:**
   - SETUP_GUIDE.md - Full setup reference
   - API_DOCUMENTATION.md - Endpoint details
   - IMPLEMENTATION_SUMMARY.md - What was built

2. **Check the logs:**
   - Backend terminal - Shows errors and MongoDB connection status
   - Browser console (F12) - Shows frontend and API errors
   - MongoDB Atlas dashboard - Verify cluster is running

3. **Common fixes:**
   - Restart backend: Stop (Ctrl+C) then run `dotnet run` again
   - Restart frontend: Stop (Ctrl+C) then run `npm start` again
   - Clear browser cache: Ctrl+Shift+Delete or Cmd+Shift+Delete
   - Verify MongoDB connection string in appsettings.json

---

## 🚀 You're Ready!

Follow this checklist in order and you'll have a fully working QuizGame application in about 30 minutes.

**Total Time Estimate:**
- Phase 1 (Prerequisites): 5 mins
- Phase 2 (MongoDB): 10 mins  
- Phase 3 (Backend): 5 mins
- Phase 4 (Frontend): 5 mins
- Phase 5 (Testing): 5 mins
- **Total: ~30 minutes**

---

## 📝 Notes

- **Keep both terminals open** - You need both backend and frontend running
- **Connection string is critical** - Triple check spelling and special characters
- **First npm install takes longer** - Be patient, it's downloading 100+ packages
- **Sample data included** - 20 questions already seeded, ready to use
- **Everything is tested** - All endpoints verified working

---

**Good luck! You've got this! 🎉**

Remember: If something doesn't work on your first try, take a step back and follow the troubleshooting section above. Most issues are simple to fix!
