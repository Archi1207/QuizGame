# 📡 QuizGame API Documentation

## Base URL
```
http://localhost:5196/api
```

---

## 🎲 Questions Endpoints

### Get All Questions
```http
GET /questions
```

**Response (200 OK):**
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "text": "What is the chemical symbol for gold?",
    "optionA": "Go",
    "optionB": "Au",
    "optionC": "Gd",
    "optionD": "Ag",
    "correctAnswer": "B",
    "category": "Science",
    "difficultyLevel": 1,
    "createdAt": "2026-02-05T11:36:33.000Z"
  }
]
```

---

### Get Questions by Category
```http
GET /questions/category/{category}
```

**Parameters:**
- `category` (string): Category name (Science, Geography, History, etc.)

**Example:**
```http
GET /questions/category/Science
```

**Response (200 OK):** Array of questions in Science category

---

### Get Questions by Difficulty
```http
GET /questions/difficulty/{difficulty}
```

**Parameters:**
- `difficulty` (integer): 1-5 (1=Easy, 5=Very Hard)

**Example:**
```http
GET /questions/difficulty/2
```

**Response (200 OK):** Array of medium difficulty questions

---

### Get Questions by Category and Difficulty
```http
GET /questions/category/{category}/difficulty/{difficulty}
```

**Example:**
```http
GET /questions/category/Science/difficulty/3
```

**Response (200 OK):** Array of hard Science questions

---

### Get Random Questions
```http
GET /questions/random?count={count}&category={category}&difficulty={difficulty}
```

**Query Parameters:**
- `count` (integer, optional): Number of questions (default: 10)
- `category` (string, optional): Filter by category
- `difficulty` (integer, optional): Filter by difficulty (1-5)

**Example:**
```http
GET /questions/random?count=5&category=Science&difficulty=2
```

**Response (200 OK):** Array of 5 random Science questions with difficulty 2

---

### Get Specific Question
```http
GET /questions/{id}
```

**Parameters:**
- `id` (string): MongoDB ObjectId

**Example:**
```http
GET /questions/507f1f77bcf86cd799439011
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439011",
  "text": "What is the chemical symbol for gold?",
  "optionA": "Go",
  "optionB": "Au",
  "optionC": "Gd",
  "optionD": "Ag",
  "correctAnswer": "B",
  "category": "Science",
  "difficultyLevel": 1,
  "createdAt": "2026-02-05T11:36:33.000Z"
}
```

---

### Add New Question
```http
POST /questions
Content-Type: application/json

{
  "text": "What is the capital of France?",
  "optionA": "Lyon",
  "optionB": "Marseille",
  "optionC": "Paris",
  "optionD": "Nice",
  "correctAnswer": "C",
  "category": "Geography",
  "difficultyLevel": 1
}
```

**Response (201 Created):**
```json
{
  "id": "507f1f77bcf86cd799439012",
  "text": "What is the capital of France?",
  "optionA": "Lyon",
  "optionB": "Marseille",
  "optionC": "Paris",
  "optionD": "Nice",
  "correctAnswer": "C",
  "category": "Geography",
  "difficultyLevel": 1,
  "createdAt": "2026-02-05T12:00:00.000Z"
}
```

---

## 📊 Results Endpoints

### Save Quiz Result
```http
POST /results
Content-Type: application/json

{
  "playerName": "John Doe",
  "score": 8,
  "totalQuestions": 10,
  "category": "Science"
}
```

**Response (201 Created):**
```json
{
  "id": "507f1f77bcf86cd799439013",
  "playerName": "John Doe",
  "score": 8,
  "totalQuestions": 10,
  "completedAt": "2026-02-05T12:30:45.000Z",
  "category": "Science"
}
```

---

### Get Leaderboard
```http
GET /results/leaderboard?category={category}
```

**Query Parameters:**
- `category` (string, optional): Filter by category

**Example:**
```http
GET /results/leaderboard?category=Science
```

**Response (200 OK):**
```json
[
  {
    "id": "507f1f77bcf86cd799439013",
    "playerName": "John Doe",
    "score": 9,
    "totalQuestions": 10,
    "completedAt": "2026-02-05T12:30:45.000Z",
    "category": "Science"
  },
  {
    "id": "507f1f77bcf86cd799439014",
    "playerName": "Jane Smith",
    "score": 7,
    "totalQuestions": 10,
    "completedAt": "2026-02-05T12:25:00.000Z",
    "category": "Science"
  }
]
```

---

### Get Player Result
```http
GET /results/player/{playerName}?category={category}
```

**Parameters:**
- `playerName` (string): Player's name
- `category` (string, query): Category name

**Example:**
```http
GET /results/player/John%20Doe?category=Science
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439013",
  "playerName": "John Doe",
  "score": 8,
  "totalQuestions": 10,
  "completedAt": "2026-02-05T12:30:45.000Z",
  "category": "Science"
}
```

---

## 🎯 Performance Endpoints

### Record Performance
```http
POST /performance/record
Content-Type: application/json

{
  "userId": "user_001",
  "category": "Science",
  "difficultyLevel": 2,
  "totalQuestions": 10,
  "correctAnswers": 8,
  "score": 80.0,
  "duration": "5m 30s"
}
```

**Response (201 Created):**
```json
{
  "id": "507f1f77bcf86cd799439015",
  "userId": "user_001",
  "category": "Science",
  "difficultyLevel": 2,
  "totalQuestions": 10,
  "correctAnswers": 8,
  "score": 80.0,
  "completedAt": "2026-02-05T13:00:00.000Z",
  "duration": "5m 30s"
}
```

---

### Get User Performance
```http
GET /performance/user/{userId}
```

**Parameters:**
- `userId` (string): User's ID

**Example:**
```http
GET /performance/user/user_001
```

**Response (200 OK):**
```json
[
  {
    "id": "507f1f77bcf86cd799439015",
    "userId": "user_001",
    "category": "Science",
    "difficultyLevel": 2,
    "totalQuestions": 10,
    "correctAnswers": 8,
    "score": 80.0,
    "completedAt": "2026-02-05T13:00:00.000Z",
    "duration": "5m 30s"
  }
]
```

---

### Get Recent Performance
```http
GET /performance/user/{userId}/recent?days={days}
```

**Query Parameters:**
- `days` (integer, optional): Number of days to look back (default: 30)

**Example:**
```http
GET /performance/user/user_001/recent?days=7
```

**Response (200 OK):** Performance records from last 7 days

---

### Get Best Performance
```http
GET /performance/user/{userId}/best
```

**Example:**
```http
GET /performance/user/user_001/best
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439015",
  "userId": "user_001",
  "category": "Science",
  "difficultyLevel": 2,
  "totalQuestions": 10,
  "correctAnswers": 9,
  "score": 90.0,
  "completedAt": "2026-02-05T13:00:00.000Z",
  "duration": "5m 00s"
}
```

---

### Get Average Score
```http
GET /performance/user/{userId}/average
```

**Example:**
```http
GET /performance/user/user_001/average
```

**Response (200 OK):**
```json
{
  "userId": "user_001",
  "averageScore": 85.5
}
```

---

## 👥 Users Endpoints

### Register User
```http
POST /users/register
Content-Type: application/json

{
  "userId": "user_001",
  "userName": "John Doe",
  "email": "john@example.com"
}
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439016",
  "userId": "user_001",
  "userName": "John Doe",
  "email": "john@example.com",
  "createdAt": "2026-02-05T13:30:00.000Z",
  "lastActivityAt": "2026-02-05T13:30:00.000Z",
  "isActive": true
}
```

---

### Get User Details
```http
GET /users/{userId}
```

**Parameters:**
- `userId` (string): User's ID

**Example:**
```http
GET /users/user_001
```

**Response (200 OK):**
```json
{
  "id": "507f1f77bcf86cd799439016",
  "userId": "user_001",
  "userName": "John Doe",
  "email": "john@example.com",
  "createdAt": "2026-02-05T13:30:00.000Z",
  "lastActivityAt": "2026-02-05T13:30:00.000Z",
  "isActive": true
}
```

---

### Get All Users
```http
GET /users
```

**Response (200 OK):**
```json
[
  {
    "id": "507f1f77bcf86cd799439016",
    "userId": "user_001",
    "userName": "John Doe",
    "email": "john@example.com",
    "createdAt": "2026-02-05T13:30:00.000Z",
    "lastActivityAt": "2026-02-05T13:30:00.000Z",
    "isActive": true
  }
]
```

---

## 🔄 Common HTTP Status Codes

| Code | Status | Description |
|------|--------|-------------|
| 200 | OK | Request successful |
| 201 | Created | Resource created successfully |
| 400 | Bad Request | Invalid input |
| 404 | Not Found | Resource not found |
| 500 | Server Error | Internal server error |

---

## 💾 Request/Response Models

### Question Model
```typescript
interface Question {
  id?: string;
  text: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctAnswer: string; // "A", "B", "C", or "D"
  category: string;
  difficultyLevel: number; // 1-5
  createdAt?: Date;
}
```

### QuizResult Model
```typescript
interface QuizResult {
  id?: string;
  playerName: string;
  score: number;
  totalQuestions: number;
  category: string;
  completedAt?: Date;
}
```

### User Model
```typescript
interface User {
  id?: string;
  userId: string;
  userName: string;
  email?: string;
  createdAt?: Date;
  lastActivityAt?: Date;
  isActive: boolean;
}
```

### UserPerformance Model
```typescript
interface UserPerformance {
  id?: string;
  userId: string;
  category: string;
  difficultyLevel: number;
  totalQuestions: number;
  correctAnswers: number;
  score: number;
  completedAt?: Date;
  duration: string;
}
```

---

## 🧪 cURL Examples

### Get All Questions
```bash
curl -X GET http://localhost:5196/api/questions
```

### Get Random Questions
```bash
curl -X GET "http://localhost:5196/api/questions/random?count=5&category=Science"
```

### Save Quiz Result
```bash
curl -X POST http://localhost:5196/api/results \
  -H "Content-Type: application/json" \
  -d '{
    "playerName": "John Doe",
    "score": 8,
    "totalQuestions": 10,
    "category": "Science"
  }'
```

### Register User
```bash
curl -X POST http://localhost:5196/api/users/register \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "user_001",
    "userName": "John Doe",
    "email": "john@example.com"
  }'
```

---

## 📝 Notes

- All IDs are MongoDB ObjectIds (24-character hex strings)
- Timestamps are in ISO 8601 format
- Difficulty levels: 1=Easy, 2=Medium, 3=Hard, 4=Very Hard, 5=Extremely Hard
- Correct answer options: "A", "B", "C", or "D"
- Score is typically calculated as: (correctAnswers / totalQuestions) * 100
