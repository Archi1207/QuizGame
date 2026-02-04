import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Question {
  id: number;
  text: string;
  optionA: string;
  optionB: string;
  optionC: string;
  optionD: string;
  correctAnswer: string;
  category: string;
  difficultyLevel: number;
}

export interface QuizResult {
  id: number;
  playerName: string;
  score: number;
  totalQuestions: number;
  completedAt: Date;
  category: string;
}

@Injectable({
  providedIn: 'root'
})
export class QuizService {
  private apiUrl = 'http://localhost:5196/api';

  constructor(private http: HttpClient) {}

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
}
