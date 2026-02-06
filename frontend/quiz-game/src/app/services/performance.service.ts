import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';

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

export interface PerformanceStats {
  totalQuizzes: number;
  averageScore: number;
  bestScore: number;
  recentPerformances: UserPerformance[];
}

@Injectable({
  providedIn: 'root'
})
export class PerformanceService {
  private apiUrl = 'http://localhost:5196/api/performance';
  private userIdSubject = new BehaviorSubject<string>(this.getUserIdFromStorage());
  public userId$ = this.userIdSubject.asObservable();
  
  private performanceUpdatedSubject = new BehaviorSubject<boolean>(false);
  public performanceUpdated$ = this.performanceUpdatedSubject.asObservable();

  constructor(private http: HttpClient) {}

  private getUserIdFromStorage(): string {
    return localStorage.getItem('userId') || 'default_user';
  }

  setUserId(userId: string): void {
    localStorage.setItem('userId', userId);
    this.userIdSubject.next(userId);
  }

  getCurrentUserId(): string {
    return this.userIdSubject.value;
  }

  recordPerformance(performance: UserPerformance): Observable<UserPerformance> {
    const performanceWithUserId = {
      ...performance,
      userId: this.getCurrentUserId()
    };
    
    // Try to save to backend API
    return new Observable(observer => {
      this.http.post<UserPerformance>(`${this.apiUrl}/record`, performanceWithUserId)
        .subscribe({
          next: (data) => {
            console.log('✅ Saved to backend API');
            this.saveToLocalStorage(performanceWithUserId);
            this.notifyPerformanceUpdated();
            observer.next(data);
            observer.complete();
          },
          error: (err) => {
            console.warn('⚠️ Backend API failed, saving to localStorage', err);
            // If API fails, save to localStorage as fallback
            this.saveToLocalStorage(performanceWithUserId);
            this.notifyPerformanceUpdated();
            observer.next(performanceWithUserId);
            observer.complete();
          }
        });
    });
  }

  private saveToLocalStorage(performance: any): void {
    try {
      const existingData = localStorage.getItem('userPerformances') || '[]';
      const performances = JSON.parse(existingData);
      performances.push({
        ...performance,
        id: performance.id || `local_${performances.length + 1}`,
        savedLocally: true
      });
      localStorage.setItem('userPerformances', JSON.stringify(performances));
      console.log('✅ Saved to localStorage');
    } catch (e) {
      console.error('Error saving to localStorage:', e);
    }
  }

  notifyPerformanceUpdated(): void {
    this.performanceUpdatedSubject.next(true);
  }

  getUserPerformance(): Observable<UserPerformance[]> {
    return new Observable(observer => {
      this.http.get<UserPerformance[]>(`${this.apiUrl}/user/${this.getCurrentUserId()}`)
        .subscribe({
          next: (data) => {
            console.log('✅ Loaded from backend API');
            observer.next(data);
            observer.complete();
          },
          error: (err) => {
            console.warn('⚠️ Backend API failed, loading from localStorage', err);
            // If API fails, load from localStorage
            const data = this.loadFromLocalStorage();
            observer.next(data);
            observer.complete();
          }
        });
    });
  }

  private loadFromLocalStorage(): UserPerformance[] {
    try {
      const existingData = localStorage.getItem('userPerformances') || '[]';
      const performances = JSON.parse(existingData);
      // Filter by current user
      return performances.filter((p: any) => p.userId === this.getCurrentUserId());
    } catch (e) {
      console.error('Error loading from localStorage:', e);
      return [];
    }
  }

  getRecentPerformance(days: number = 30): Observable<UserPerformance[]> {
    return new Observable(observer => {
      this.http.get<UserPerformance[]>(
        `${this.apiUrl}/user/${this.getCurrentUserId()}/recent?days=${days}`
      ).subscribe({
        next: (data) => {
          observer.next(data);
          observer.complete();
        },
        error: (err) => {
          console.warn('⚠️ Could not load recent performance');
          const data = this.loadFromLocalStorage();
          observer.next(data);
          observer.complete();
        }
      });
    });
  }

  getBestPerformance(): Observable<UserPerformance> {
    return new Observable(observer => {
      this.http.get<UserPerformance>(
        `${this.apiUrl}/user/${this.getCurrentUserId()}/best`
      ).subscribe({
        next: (data) => {
          observer.next(data);
          observer.complete();
        },
        error: () => {
          const performances = this.loadFromLocalStorage();
          if (performances.length > 0) {
            // Find best score
            const best = performances.reduce((max, p) => p.score > max.score ? p : max);
            observer.next(best);
          }
          observer.complete();
        }
      });
    });
  }

  getAverageScore(): Observable<{ userId: string; averageScore: number }> {
    return new Observable(observer => {
      this.http.get<{ userId: string; averageScore: number }>(
        `${this.apiUrl}/user/${this.getCurrentUserId()}/average`
      ).subscribe({
        next: (data) => {
          observer.next(data);
          observer.complete();
        },
        error: () => {
          const performances = this.loadFromLocalStorage();
          const avg = performances.length > 0 
            ? performances.reduce((sum, p) => sum + p.score, 0) / performances.length 
            : 0;
          observer.next({ userId: this.getCurrentUserId(), averageScore: avg });
          observer.complete();
        }
      });
    });
  }

  getDifficultyLabel(level: number): string {
    const labels: { [key: number]: string } = {
      1: 'Easy',
      2: 'Medium',
      3: 'Hard'
    };
    return labels[level] || 'Unknown';
  }

  getPercentage(performance: UserPerformance): number {
    if (performance.totalQuestions === 0) return 0;
    return (performance.correctAnswers * 100) / performance.totalQuestions;
  }
}
