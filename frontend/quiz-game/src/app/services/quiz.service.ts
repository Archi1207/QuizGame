import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Question {
  id?: string;
  text: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctAnswer: string;
  category: string;
  difficultyLevel: number;
  createdAt?: string;
}

export interface QuizResult {
  id?: string;
  playerName: string;
  score: number;
  totalQuestions: number;
  completedAt?: string;
  category: string;
}

export interface UserPerformance {
  id?: string;
  userId: string;
  category: string;
  difficultyLevel: number;
  totalQuestions: number;
  correctAnswers: number;
  score: number;
  completedAt?: string;
  duration: string;
}

export interface User {
  id?: string;
  userId: string;
  userName: string;
  email?: string;
  createdAt?: string;
  lastActivityAt?: string;
  isActive: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class QuizService {
  private apiUrl = 'http://localhost:5196/api';

  constructor(private http: HttpClient) {}

  // ============= QUESTIONS ENDPOINTS =============
  getAllQuestions(): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.apiUrl}/questions`);
  }

  getQuestionsByCategory(category: string): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.apiUrl}/questions/category/${category}`);
  }

  getQuestionsByDifficulty(difficulty: number): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.apiUrl}/questions/difficulty/${difficulty}`);
  }

  getQuestionsByCategoryAndDifficulty(category: string, difficulty: number): Observable<Question[]> {
    return this.http.get<Question[]>(`${this.apiUrl}/questions/category/${category}/difficulty/${difficulty}`);
  }

  getRandomQuestions(count: number = 10, category?: string, difficulty?: number): Observable<Question[]> {
    let url = `${this.apiUrl}/questions/random?count=${count}`;
    if (category) {
      url += `&category=${category}`;
    }
    if (difficulty) {
      url += `&difficulty=${difficulty}`;
    }
    return this.http.get<Question[]>(url);
  }

  getQuestionById(id: string): Observable<Question> {
    return this.http.get<Question>(`${this.apiUrl}/questions/${id}`);
  }

  addQuestion(question: Question): Observable<Question> {
    return this.http.post<Question>(`${this.apiUrl}/questions`, question);
  }

  // ============= RESULTS ENDPOINTS =============
  saveResult(result: QuizResult): Observable<QuizResult> {
    return this.http.post<QuizResult>(`${this.apiUrl}/results`, result);
  }

  getLeaderboard(category?: string): Observable<QuizResult[]> {
    let url = `${this.apiUrl}/results/leaderboard`;
    if (category) {
      url += `?category=${category}`;
    }
    return this.http.get<QuizResult[]>(url);
  }

  getPlayerResult(playerName: string, category: string): Observable<QuizResult> {
    return this.http.get<QuizResult>(`${this.apiUrl}/results/player/${playerName}?category=${category}`);
  }

  // ============= PERFORMANCE ENDPOINTS =============
  recordPerformance(performance: UserPerformance): Observable<UserPerformance> {
    return this.http.post<UserPerformance>(`${this.apiUrl}/performance/record`, performance);
  }

  getUserPerformance(userId: string): Observable<UserPerformance[]> {
    return this.http.get<UserPerformance[]>(`${this.apiUrl}/performance/user/${userId}`);
  }

  getRecentPerformance(userId: string, days: number = 30): Observable<UserPerformance[]> {
    return this.http.get<UserPerformance[]>(`${this.apiUrl}/performance/user/${userId}/recent?days=${days}`);
  }

  getBestPerformance(userId: string): Observable<UserPerformance> {
    return this.http.get<UserPerformance>(`${this.apiUrl}/performance/user/${userId}/best`);
  }

  getAverageScore(userId: string): Observable<{ userId: string; averageScore: number }> {
    return this.http.get<{ userId: string; averageScore: number }>(`${this.apiUrl}/performance/user/${userId}/average`);
  }

  // ============= USERS ENDPOINTS =============
  registerUser(userId: string, userName: string, email?: string): Observable<User> {
    const request = { userId, userName, email };
    return this.http.post<User>(`${this.apiUrl}/users/register`, request);
  }

  getUser(userId: string): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/users/${userId}`);
  }

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiUrl}/users`);
  }
}
