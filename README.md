# 🎯 Quiz Game - Angular & ASP.NET Core Web API

A modern, full-stack web application for playing interactive quizzes with a beautiful UI. Built with Angular 21+ and ASP.NET Core Web API.

## 📋 Project Overview

This project demonstrates a complete full-stack application with:

- **Backend**: ASP.NET Core Web API (.NET 10.0)
- **Frontend**: Angular 21+ with standalone components
- **Features**: 
  - Multiple quiz categories (Geography, Science, History, Literature, Art, Mathematics)
  - Real-time score calculation
  - Leaderboard system
  - Responsive design
  - Beautiful gradient UI

## 🏗️ Project Structure

```
LearnAngularDotNet/
├── backend/
│   └── QuizGame.API/
│       ├── Controllers/
│       │   ├── QuestionsController.cs
│       │   └── ResultsController.cs
│       ├── Models/
│       │   ├── Question.cs
│       │   ├── QuizResult.cs
│       │   └── QuizResponse.cs
│       ├── Services/
│       │   └── QuizService.cs
│       ├── Program.cs
│       └── QuizGame.API.csproj
│
└── frontend/
    └── quiz-game/
        ├── src/
        │   ├── app/
        │   │   ├── components/
        │   │   │   └── quiz/
        │   │   │       ├── quiz.component.ts
        │   │   │       ├── quiz.component.html
        │   │   │       └── quiz.component.css
        │   │   ├── services/
        │   │   │   └── quiz.service.ts
        │   │   ├── app.ts
        │   │   ├── app.config.ts
        │   │   ├── app.html
        │   │   └── app.css
        │   ├── main.ts
        │   ├── styles.css
        │   └── index.html
        ├── package.json
        └── angular.json
```

## 🚀 Getting Started

### Prerequisites

- **.NET 10.0 SDK** - [Download](https://dotnet.microsoft.com/download)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **npm or yarn** - Comes with Node.js

### Backend Setup (ASP.NET Core)

1. **Navigate to the backend directory:**
   ```bash
   cd backend/QuizGame.API
   ```

2. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

3. **Run the API:**
   ```bash
   dotnet run
   ```

   The API will start on `https://localhost:5001` (default ASP.NET Core HTTPS port)

   **Note:** You may see an HTTPS certificate warning. For development, you can trust the development certificate:
   ```bash
   dotnet dev-certs https --trust
   ```

### Frontend Setup (Angular)

1. **Navigate to the frontend directory:**
   ```bash
   cd frontend/quiz-game
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Start the development server:**
   ```bash
   npm start
   ```

   The Angular app will be available at `http://localhost:4200`

## 📝 API Endpoints

### Questions

- **GET** `/api/questions` - Get all questions
- **GET** `/api/questions/category/{category}` - Get questions by category
- **GET** `/api/questions/{id}` - Get a specific question
- **POST** `/api/questions` - Add a new question

### Results

- **POST** `/api/results` - Save quiz result
- **GET** `/api/results/leaderboard` - Get leaderboard (optional category filter)
- **GET** `/api/results/player/{playerName}` - Get player's specific result

## 🎮 How to Use the Application

1. **Start the Application:**
   - Ensure the backend API is running
   - Ensure the Angular frontend is running

2. **Take a Quiz:**
   - Enter your name on the welcome screen
   - Select a category (All, Geography, Science, etc.)
   - Answer each question by clicking on an option
   - Navigate between questions using Previous/Next buttons
   - View your score and detailed results after completion

3. **Score Calculation:**
   - Your score is displayed as a percentage
   - Each correct answer = 1 point
   - Results are saved to the backend

## 🎨 Features

### UI/UX Features
- ✅ **Responsive Design** - Works on desktop, tablet, and mobile
- ✅ **Beautiful Gradient Background** - Modern purple gradient theme
- ✅ **Progress Bar** - Visual feedback on quiz progress
- ✅ **Difficulty Levels** - Questions marked with difficulty (1-5)
- ✅ **Score Circle** - Large, easy-to-read score display
- ✅ **Answer Review** - See all answers with correct/incorrect indicators

### Functional Features
- ✅ **Multiple Categories** - Geography, Science, History, Literature, Art, Mathematics
- ✅ **Question Validation** - Input validation on forms
- ✅ **Score Calculation** - Automatic score computation
- ✅ **Result Storage** - Save results to backend
- ✅ **Leaderboard** - View top performers (ready to extend)

## 📊 Sample Questions

The application comes with 8 sample questions across different categories:

1. Geography - What is the capital of France?
2. Literature - Who wrote Romeo and Juliet?
3. Science - What is the largest planet in our solar system?
4. History - In what year did World War II end?
5. Science - What is the chemical symbol for Gold?
6. Geography - Which country is home to the Great Wall?
7. Mathematics - What is the smallest prime number?
8. Art - Who painted the Mona Lisa?

## 🔧 Customization

### Adding More Questions

Edit `backend/QuizGame.API/Services/QuizService.cs` and add to the `questions` list:

```csharp
new Question
{
    Id = 9,
    Text = "Your question here?",
    OptionA = "Option A",
    OptionB = "Option B",
    OptionC = "Option C",
    OptionD = "Option D",
    CorrectAnswer = "C",
    Category = "YourCategory",
    DifficultyLevel = 3
}
```

### Changing Colors

Edit `frontend/quiz-game/src/app/components/quiz/quiz.component.css` and modify the gradient colors:

```css
background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
```

## 🐛 Troubleshooting

### Backend Issues

**Port Already in Use:**
```bash
# Use a different port
dotnet run --urls="https://localhost:5002"
```

**CORS Errors:**
The backend already has CORS enabled for `http://localhost:4200`. Ensure the frontend is running on this exact address.

### Frontend Issues

**Port 4200 Already in Use:**
```bash
ng serve --port 4300
```

**Dependencies Not Installed:**
```bash
npm install
npm install --legacy-peer-deps  # if you encounter peer dependency issues
```

## 📦 Technologies Used

### Backend
- **Framework**: ASP.NET Core 10.0
- **Language**: C# 13
- **Architecture**: RESTful API with Controllers

### Frontend
- **Framework**: Angular 21.1
- **Language**: TypeScript 5.9
- **Styling**: CSS3 with responsive design
- **HTTP Client**: Angular HttpClient
- **Components**: Standalone Components (Angular 14+)

## 🚢 Deployment

### Backend Deployment
1. Build the project:
   ```bash
   dotnet publish -c Release
   ```
2. Deploy to Azure, AWS, or your preferred hosting platform

### Frontend Deployment
1. Build for production:
   ```bash
   ng build --configuration production
   ```
2. Deploy the `dist/quiz-game` folder to:
   - Azure Static Web Apps
   - AWS S3 + CloudFront
   - Netlify
   - Vercel
   - Any static hosting service

## 📚 Learning Resources

- [Angular Documentation](https://angular.dev)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/dotnet/core/)
- [RESTful API Best Practices](https://restfulapi.net/)
- [TypeScript Handbook](https://www.typescriptlang.org/docs/)

## 🤝 Contributing

Feel free to extend this project with:
- Database integration (Entity Framework Core)
- User authentication
- Real leaderboard functionality
- Timer for each question
- Different question types (multiple choice, true/false, etc.)
- Admin panel for question management

## 📄 License

This project is provided as-is for educational purposes.

## 💡 Future Enhancements

- [ ] User authentication and registration
- [ ] Database persistence (SQL Server, PostgreSQL)
- [ ] Timed quizzes
- [ ] Multiplayer quizzes
- [ ] Question difficulty filtering
- [ ] User statistics and progress tracking
- [ ] Admin panel for question management
- [ ] PWA (Progressive Web App) support

---

**Happy Quizzing!** 🎉
