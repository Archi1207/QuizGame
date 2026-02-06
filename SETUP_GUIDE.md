# QuizGame - Complete Setup Guide

## 🎉 Project Overview

This is a full-stack Quiz Game application with:
- **Backend**: ASP.NET Core API with MongoDB
- **Frontend**: Angular with TypeScript
- **Database**: MongoDB Atlas (free tier)
- **Architecture**: RESTful API with separated concerns

---

## 📋 Prerequisites

1. **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download)
2. **Node.js & npm** - [Download](https://nodejs.org/)
3. **Visual Studio Code** - [Download](https://code.visualstudio.com/)
4. **MongoDB Atlas Account** - [Free Account](https://www.mongodb.com/cloud/atlas)

---

## 🔧 MongoDB Setup (IMPORTANT!)

### Step 1: Create MongoDB Atlas Account
1. Go to [MongoDB Atlas](https://www.mongodb.com/cloud/atlas)
2. Create a free account
3. Create a new organization and project

### Step 2: Create a Cluster
1. Click "Build a Database"
2. Select **M0 FREE** tier
3. Choose your preferred cloud provider (AWS/Azure/GCP)
4. Select a region closest to you

### Step 3: Create Database User
1. Go to "Database Access"
2. Click "Add New Database User"
3. Username: `quizmaster`
4. Password: `Quiz123` (or create your own)
5. Click "Add User"

### Step 4: Add IP Address
1. Go to "Network Access"
2. Click "Add IP Address"
3. Select "Allow access from anywhere" (for development)
4. Confirm

### Step 5: Get Connection String
1. Go to "Databases"
2. Click "Connect"
3. Select "Drivers"
4. Choose "Node.js" (or your driver)
5. Copy the connection string

### Step 6: Update appsettings.json
Replace the MongoDB connection string in:
```
backend/QuizGame.API/appsettings.json
```

```json
{
  "MongoDB": {
    "DatabaseName": "QuizGameDB",
    "ConnectionString": "mongodb+srv://quizmaster:Quiz123@cluster0.xxxxx.mongodb.net/?retryWrites=true&w=majority&appName=QuizGame"
  }
}
```

---

## 🚀 Backend Setup

### Step 1: Navigate to Backend Directory
```bash
cd backend/QuizGame.API
```

### Step 2: Restore NuGet Packages
```bash
dotnet restore
```

### Step 3: Run the Backend API
```bash
dotnet run
```

**Expected Output:**
```
✅ MongoDB connected successfully
✅ MongoDB seeded with initial data
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5196
```

---

## 🎨 Frontend Setup

### Step 1: Navigate to Frontend Directory
```bash
cd frontend/quiz-game
```

### Step 2: Install Dependencies
```bash
npm install
```

### Step 3: Start Development Server
```bash
npm start
```

**Expected Output:**
```
✅ Application bundle generation complete
Local: http://localhost:4200/
```

---

## 📡 API Endpoints

### Questions Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/questions` | Get all questions |
| GET | `/api/questions/category/{category}` | Get questions by category |
| GET | `/api/questions/difficulty/{difficulty}` | Get questions by difficulty (1-5) |
| GET | `/api/questions/random` | Get random questions |
| GET | `/api/questions/{id}` | Get specific question |
| POST | `/api/questions` | Add new question |

**Example: Get Random Questions**
```
GET http://localhost:5196/api/questions/random?count=10&category=Science&difficulty=2
```

### Results Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/results` | Save quiz result |
| GET | `/api/results/leaderboard` | Get leaderboard |
| GET | `/api/results/player/{playerName}` | Get player result |

**Example: Save Quiz Result**
```json
POST http://localhost:5196/api/results

{
  "playerName": "John Doe",
  "score": 8,
  "totalQuestions": 10,
  "category": "Science"
}
```

### Performance Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/performance/record` | Record performance |
| GET | `/api/performance/user/{userId}` | Get user performance |
| GET | `/api/performance/user/{userId}/recent` | Get recent performance |
| GET | `/api/performance/user/{userId}/best` | Get best performance |
| GET | `/api/performance/user/{userId}/average` | Get average score |

### Users Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/users/register` | Register user |
| GET | `/api/users/{userId}` | Get user details |
| GET | `/api/users` | Get all users |

---

## 🧪 Testing the API

### Using REST Client Extension
1. Install "REST Client" extension in VS Code
2. Open `API_ENDPOINTS.http` file
3. Click "Send Request" above each endpoint

### Using Postman
1. Download [Postman](https://www.postman.com/)
2. Create a new request
3. Select GET/POST method
4. Enter endpoint URL
5. Send request

### Test Example: Get Random Questions
```
GET http://localhost:5196/api/questions/random?count=5&category=Science
```

---

## 🗂️ Project Structure

### Backend
```
backend/
├── QuizGame.API/
│   ├── Controllers/
│   │   ├── QuestionsController.cs
│   │   ├── ResultsController.cs
│   │   ├── PerformanceController.cs
│   │   └── UsersController.cs
│   ├── Models/
│   │   ├── Question.cs
│   │   ├── QuizResult.cs
│   │   ├── UserPerformance.cs
│   │   ├── User.cs
│   │   └── ApiResponse.cs
│   ├── Services/
│   │   ├── QuizService.cs
│   │   ├── PerformanceService.cs
│   │   ├── UserService.cs
│   │   └── DbSeeder.cs
│   ├── Data/
│   │   └── MongoDbContext.cs
│   ├── Program.cs
│   └── appsettings.json
```

### Frontend
```
frontend/
├── quiz-game/
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── dashboard/
│   │   │   │   ├── login/
│   │   │   │   └── quiz/
│   │   │   ├── services/
│   │   │   │   ├── quiz.service.ts
│   │   │   │   └── performance.service.ts
│   │   │   ├── app.config.ts
│   │   │   └── app.ts
│   │   ├── index.html
│   │   └── main.ts
│   ├── package.json
│   └── angular.json
```

---

## 📊 Database Schema

### Questions Collection
```json
{
  "_id": ObjectId,
  "text": "Question text",
  "optionA": "Option A",
  "optionB": "Option B",
  "optionC": "Option C",
  "optionD": "Option D",
  "correctAnswer": "B",
  "category": "Science",
  "difficultyLevel": 2,
  "createdAt": ISODate
}
```

### Users Collection
```json
{
  "_id": ObjectId,
  "userId": "user_001",
  "userName": "John Doe",
  "email": "john@example.com",
  "createdAt": ISODate,
  "lastActivityAt": ISODate,
  "isActive": true
}
```

### Quiz Results Collection
```json
{
  "_id": ObjectId,
  "playerName": "John Doe",
  "score": 8,
  "totalQuestions": 10,
  "completedAt": ISODate,
  "category": "Science"
}
```

### User Performance Collection
```json
{
  "_id": ObjectId,
  "userId": "user_001",
  "category": "Science",
  "difficultyLevel": 2,
  "totalQuestions": 10,
  "correctAnswers": 8,
  "score": 80.0,
  "completedAt": ISODate,
  "duration": "5m 30s"
}
```

---

## 🔐 Environment Configuration

### Backend (appsettings.json)
```json
{
  "MongoDB": {
    "DatabaseName": "QuizGameDB",
    "ConnectionString": "YOUR_MONGODB_ATLAS_CONNECTION_STRING"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

### Frontend (quiz.service.ts)
```typescript
private apiUrl = 'http://localhost:5196/api';
```

---

## ⚠️ Troubleshooting

### Issue: MongoDB Connection Failed
**Solution:**
1. Verify connection string in `appsettings.json`
2. Check MongoDB Atlas IP whitelist
3. Ensure database user credentials are correct
4. Check internet connection

### Issue: CORS Error
**Solution:**
Already configured in `Program.cs` for `http://localhost:4200`

### Issue: Angular Service Can't Connect to API
**Solution:**
1. Ensure backend is running on `http://localhost:5196`
2. Check network tab in browser DevTools
3. Verify API endpoints match service URLs

### Issue: Questions Not Loading
**Solution:**
1. Check if DB is seeded (check backend logs)
2. Verify MongoDB connection
3. Check browser console for errors

---

## 🚢 Deployment

### Backend Deployment (Azure, AWS, etc.)
```bash
dotnet publish -c Release
```

### Frontend Deployment (Netlify, Vercel, etc.)
```bash
npm run build
```

### Update API URL
Before deploying frontend, update `quiz.service.ts`:
```typescript
private apiUrl = 'https://your-api-url.com/api';
```

---

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Angular Documentation](https://angular.io/docs)
- [MongoDB Official Documentation](https://docs.mongodb.com)
- [REST API Best Practices](https://restfulapi.net/)

---

## 🤝 Support

For issues or questions:
1. Check the troubleshooting section
2. Review API endpoints
3. Check MongoDB Atlas setup
4. Verify CORS configuration

---

## ✅ Quick Checklist

- [ ] MongoDB Atlas account created
- [ ] Connection string copied to `appsettings.json`
- [ ] Database user created with credentials
- [ ] IP address whitelisted in MongoDB Atlas
- [ ] Backend running on `http://localhost:5196`
- [ ] Frontend running on `http://localhost:4200`
- [ ] Sample data seeded in MongoDB
- [ ] API endpoints tested
- [ ] Frontend connecting to backend successfully
