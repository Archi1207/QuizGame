import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { QuizComponent } from './components/quiz/quiz.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { LoginComponent } from './components/login/login.component';
import { PerformanceService } from './services/performance.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, LoginComponent, QuizComponent, DashboardComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected readonly title = 'Quiz Game';
  isLoggedIn: boolean = false;
  currentUserName: string = '';
  activeView: 'quiz' | 'dashboard' = 'quiz';

  constructor(private performanceService: PerformanceService) {}

  ngOnInit(): void {
    // Check if user is already logged in
    const storedUserId = localStorage.getItem('userId');
    const storedUserName = localStorage.getItem('userName');
    if (storedUserId && storedUserName) {
      this.isLoggedIn = true;
      this.currentUserName = storedUserName;
      this.performanceService.setUserId(storedUserId);
    }
  }

  handleLogin(userId: string): void {
    const userName = localStorage.getItem('userName') || 'User';
    this.currentUserName = userName;
    this.isLoggedIn = true;
    this.performanceService.setUserId(userId);
  }

  logout(): void {
    localStorage.removeItem('userId');
    localStorage.removeItem('userName');
    localStorage.removeItem('userEmail');
    this.isLoggedIn = false;
    this.currentUserName = '';
    this.activeView = 'quiz';
  }

  switchView(view: 'quiz' | 'dashboard'): void {
    this.activeView = view;
  }
}
