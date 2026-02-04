# 🏛️ Architecture Overview

## System Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    User Browser                              │
│              (http://localhost:4200)                         │
└─────────────────────────────────────────────────────────────┘
                          ↑ ↓ HTTP
┌─────────────────────────────────────────────────────────────┐
│                Angular Frontend                              │
│  - Quiz Component                                            │
│  - Quiz Service (HttpClient)                                │
│  - Responsive CSS                                            │
│  - Standalone Components                                    │
└─────────────────────────────────────────────────────────────┘
                          ↑ ↓ REST API (CORS)
┌─────────────────────────────────────────────────────────────┐
│              ASP.NET Core Web API                            │
│         (https://localhost:5001)                            │
│  ┌─────────────────────────────────────────────────────┐  │
│  │ Controllers                                          │  │
│  │  - QuestionsController                              │  │
│  │  - ResultsController                                │  │
│  └─────────────────────────────────────────────────────┘  │
│  ┌─────────────────────────────────────────────────────┐  │
│  │ Services                                             │  │
│  │  - QuizService (Business Logic)                      │  │
│  └─────────────────────────────────────────────────────┘  │
│  ┌─────────────────────────────────────────────────────┐  │
│  │ Models                                               │  │
│  │  - Question                                          │  │
│  │  - QuizResult                                        │  │
│  │  - QuizResponse                                      │  │
│  └─────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                          ↑ ↓ In-Memory
┌─────────────────────────────────────────────────────────────┐
│                 In-Memory Data Storage                       │
│  - List<Question> questions                                 │
│  - List<QuizResult> results                                 │
└─────────────────────────────────────────────────────────────┘
```

## Component Architecture (Frontend)

### App Component
```
app/
├── App (root component)
│   └── QuizComponent (main quiz logic)
│       ├── Welcome Screen
│       ├── Quiz Screen
│       └── Results Screen
│   └── QuizService (API communication)
```

## Service Architecture (Backend)

### Request Flow
```
HTTP Request
    ↓
Controller (Route handling)
    ↓
Service (Business logic)
    ↓
In-Memory List (Data storage)
    ↓
Service (Response preparation)
    ↓
Controller (Return JSON)
    ↓
HTTP Response
```

## Data Models

### Question
```csharp
{
  id: number;
  text: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctAnswer: string;      // "A", "B", "C", "D"
  category: string;
  difficultyLevel: number;    // 1-5
}
```

### QuizResult
```csharp
{
  id: number;
  playerName: string;
  score: number;              // Number of correct answers
  totalQuestions: number;
  completedAt: DateTime;
  category: string;
}
```

## API Contract

### Endpoints

#### Questions
- `GET /api/questions` → List<Question>
- `GET /api/questions/category/{category}` → List<Question>
- `GET /api/questions/{id}` → Question
- `POST /api/questions` → Question (request body)

#### Results
- `POST /api/results` → QuizResult (request body)
- `GET /api/results/leaderboard` → List<QuizResult>
- `GET /api/results/leaderboard?category={category}` → List<QuizResult>
- `GET /api/results/player/{playerName}?category={category}` → QuizResult

## UI State Management (Frontend)

### Quiz Component State
```typescript
{
  questions: Question[];           // All quiz questions
  selectedCategory: string;        // Currently selected category
  currentQuestionIndex: number;    // Current question position
  playerName: string;              // Player's name
  score: number;                   // Current score
  quizStarted: boolean;            // Quiz state flag
  quizCompleted: boolean;          // Completion state flag
  playerAnswers: {                 // User's answers
    [questionId]: answerLetter
  };
  loading: boolean;                // Loading state
}
```

## Authentication & Security

Currently: **No authentication** (in-memory storage)

### Future Enhancements:
- JWT authentication
- SQL database integration
- User login system
- Role-based access control

## Error Handling

### Frontend
- Form validation (player name required)
- HTTP error handling via RxJS
- User-friendly error messages

### Backend
- Controller validation
- HTTP status codes (400, 404, 500)
- Service-level error handling

## Performance Considerations

### Current Implementation
- **Memory Storage**: All data stored in-memory (resets on app restart)
- **Response Time**: O(1) lookups for single questions, O(n) for filtering
- **Scalability**: Limited to available RAM

### For Production
- Implement database (SQL Server, PostgreSQL)
- Add caching (Redis)
- Implement pagination
- Add rate limiting
- Monitor API performance

## Technologies Stack Details

### Frontend Stack
```
Angular 21.1
├── Core (DI, Components, Services)
├── Common (NgIf, NgFor, etc.)
├── Forms (Reactive & Template)
├── HttpClient (API calls)
└── Routing
```

### Backend Stack
```
ASP.NET Core 10.0
├── Controllers (API endpoints)
├── Dependency Injection
├── CORS Middleware
├── HttpClient
└── Logging
```

## Future Architecture Improvements

1. **Database Layer**
   - Entity Framework Core
   - SQL migrations
   - Connection pooling

2. **Authentication**
   - JWT tokens
   - Identity management
   - Refresh token rotation

3. **Advanced Features**
   - WebSocket for real-time updates
   - SignalR for live leaderboard
   - Background jobs
   - Caching layer

4. **DevOps**
   - Docker containerization
   - Kubernetes orchestration
   - CI/CD pipeline
   - Automated testing

## Deployment Architecture (Planned)

```
┌──────────────────┐
│   Azure/AWS      │
│  Cloud Platform  │
│                  │
│  ┌────────────┐  │
│  │  App       │  │
│  │  Service   │  │
│  │  (Backend) │  │
│  └────────────┘  │
│                  │
│  ┌────────────┐  │
│  │  Static    │  │
│  │  Storage   │  │
│  │  (Frontend)│  │
│  └────────────┘  │
│                  │
│  ┌────────────┐  │
│  │  SQL DB    │  │
│  │  (Data)    │  │
│  └────────────┘  │
└──────────────────┘
```

---

This architecture is designed to be:
- ✅ **Simple** - Easy to understand and maintain
- ✅ **Scalable** - Can be extended with more features
- ✅ **Educational** - Great for learning Angular & ASP.NET Core
- ✅ **Production-Ready** - Foundation for real applications



Data Flow
Login Page → User Authentication → Quiz/Dashboard Navigation
                ↓
         Quiz Page (Candidate takes quiz)
                ↓
         PerformanceService Records:
         - Category, Difficulty, Duration
         - Correct Answers, Percentage Score
         - Timestamp & User ID
                ↓
         Dashboard Updates (auto-refreshes)
         - Shows all quiz history
         - Displays performance metrics