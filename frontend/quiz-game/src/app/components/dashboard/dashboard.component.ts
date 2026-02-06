import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PerformanceService, UserPerformance } from '../../services/performance.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="dashboard-container">
      <div class="dashboard-header">
        <h1>📊 Performance Dashboard</h1>
        <p class="subtitle">Your quiz history and achievements</p>
      </div>

      <div class="stats-section">
        <div class="stat-card overall-stats">
          <h2>Overall Statistics</h2>
          <div class="stats-grid">
            <div class="stat-item">
              <div class="stat-value">{{ totalQuizzes }}</div>
              <div class="stat-label">Quizzes Completed</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ (averageScore | number: '1.1-1') }}%</div>
              <div class="stat-label">Average Score</div>
            </div>
            <div class="stat-item">
              <div class="stat-value">{{ bestScore }}%</div>
              <div class="stat-label">Best Score</div>
            </div>
          </div>
        </div>
      </div>

      <div class="performance-section">
        <h2>📋 Recent Quizzes</h2>
        <div *ngIf="performances.length === 0" class="no-data">
          <p>No quiz history yet. Take a quiz to see your performance!</p>
        </div>
        <div *ngIf="performances.length > 0" class="cards-grid">
          <div *ngFor="let perf of performances" class="performance-card" [ngClass]="getCardClass(perf)">
            <div class="card-header">
              <h3>{{ perf.category }}</h3>
              <span class="difficulty-badge" [ngClass]="'difficulty-' + perf.difficultyLevel">
                {{ getDifficultyLabel(perf.difficultyLevel) }}
              </span>
            </div>
            <div class="card-body">
              <div class="score-display">
                <div class="score-percentage">{{ getPercentage(perf) | number: '1.0-0' }}%</div>
                <div class="score-bar">
                  <div class="score-fill" [style.width.%]="getPercentage(perf)"></div>
                </div>
              </div>
              <div class="card-details">
                <div class="detail-item">
                  <span class="label">Correct Answers:</span>
                  <span class="value">{{ perf.correctAnswers }} / {{ perf.totalQuestions }}</span>
                </div>
                <div class="detail-item">
                  <span class="label">Score Points:</span>
                  <span class="value">{{ perf.score | number: '1.0-2' }}</span>
                </div>
                <div class="detail-item">
                  <span class="label">Completed:</span>
                  <span class="value">{{ perf.completedAt ? formatDate(perf.completedAt) : 'N/A' }}</span>
                </div>
              </div>
            </div>
            <div class="card-footer">
              <span class="result-badge" [ngClass]="getResultClass(perf)">
                {{ getResultText(perf) }}
              </span>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 20px;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      min-height: 100vh;
    }

    .dashboard-header {
      text-align: center;
      color: white;
      margin-bottom: 40px;
      padding: 20px 0;
    }

    .dashboard-header h1 {
      font-size: 2.5em;
      margin: 0;
      text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.3);
    }

    .subtitle {
      font-size: 1.1em;
      opacity: 0.9;
      margin: 10px 0 0 0;
    }

    .stats-section {
      margin-bottom: 40px;
    }

    .stat-card {
      background: white;
      border-radius: 15px;
      padding: 30px;
      box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
      margin-bottom: 20px;
    }

    .stat-card h2 {
      margin: 0 0 20px 0;
      color: #333;
      font-size: 1.5em;
    }

    .stats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 20px;
    }

    .stat-item {
      text-align: center;
      padding: 20px;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      border-radius: 10px;
      color: white;
    }

    .stat-value {
      font-size: 2.5em;
      font-weight: bold;
      margin-bottom: 10px;
    }

    .stat-label {
      font-size: 0.9em;
      opacity: 0.9;
    }

    .performance-section {
      background: white;
      border-radius: 15px;
      padding: 30px;
      box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
    }

    .performance-section h2 {
      margin: 0 0 20px 0;
      color: #333;
      font-size: 1.5em;
    }

    .no-data {
      text-align: center;
      padding: 40px;
      color: #999;
      font-size: 1.1em;
    }

    .cards-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(320px, 1fr));
      gap: 20px;
    }

    .performance-card {
      border-radius: 12px;
      overflow: hidden;
      box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
      transition: transform 0.3s, box-shadow 0.3s;
      background: white;
      border-left: 5px solid #667eea;
    }

    .performance-card:hover {
      transform: translateY(-5px);
      box-shadow: 0 8px 20px rgba(0, 0, 0, 0.15);
    }

    .performance-card.excellent {
      border-left-color: #10b981;
    }

    .performance-card.good {
      border-left-color: #3b82f6;
    }

    .performance-card.average {
      border-left-color: #f59e0b;
    }

    .performance-card.poor {
      border-left-color: #ef4444;
    }

    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      padding: 15px;
      background: #f8f9fa;
      border-bottom: 1px solid #eee;
    }

    .card-header h3 {
      margin: 0;
      color: #333;
      font-size: 1.2em;
    }

    .difficulty-badge {
      padding: 5px 12px;
      border-radius: 20px;
      font-size: 0.85em;
      font-weight: 600;
      color: white;
    }

    .difficulty-1 {
      background: #10b981;
    }

    .difficulty-2 {
      background: #f59e0b;
    }

    .difficulty-3 {
      background: #ef4444;
    }

    .card-body {
      padding: 20px;
    }

    .score-display {
      margin-bottom: 20px;
      text-align: center;
    }

    .score-percentage {
      font-size: 2em;
      font-weight: bold;
      color: #667eea;
      margin-bottom: 10px;
    }

    .score-bar {
      width: 100%;
      height: 10px;
      background: #eee;
      border-radius: 5px;
      overflow: hidden;
    }

    .score-fill {
      height: 100%;
      background: linear-gradient(90deg, #667eea, #764ba2);
      transition: width 0.3s ease;
    }

    .card-details {
      display: flex;
      flex-direction: column;
      gap: 10px;
    }

    .detail-item {
      display: flex;
      justify-content: space-between;
      font-size: 0.95em;
      padding: 8px 0;
      border-bottom: 1px solid #f0f0f0;
    }

    .detail-item .label {
      color: #666;
      font-weight: 500;
    }

    .detail-item .value {
      color: #333;
      font-weight: 600;
    }

    .card-footer {
      padding: 15px;
      background: #f8f9fa;
      border-top: 1px solid #eee;
      text-align: center;
    }

    .result-badge {
      padding: 8px 16px;
      border-radius: 20px;
      font-size: 0.9em;
      font-weight: 600;
      display: inline-block;
    }

    .result-excellent {
      background: #d1fae5;
      color: #065f46;
    }

    .result-good {
      background: #dbeafe;
      color: #0c3c83;
    }

    .result-average {
      background: #fed7aa;
      color: #7c2d12;
    }

    .result-poor {
      background: #fee2e2;
      color: #7f1d1d;
    }

    @media (max-width: 768px) {
      .dashboard-header h1 {
        font-size: 1.8em;
      }

      .cards-grid {
        grid-template-columns: 1fr;
      }

      .stats-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class DashboardComponent implements OnInit {
  performances: UserPerformance[] = [];
  totalQuizzes = 0;
  averageScore = 0;
  bestScore = 0;

  constructor(private performanceService: PerformanceService) {}

  ngOnInit(): void {
    this.loadPerformanceData();
    
    // Subscribe to performance updates from quiz completion
    this.performanceService.performanceUpdated$.subscribe((updated) => {
      if (updated) {
        console.log('📊 Dashboard: Performance updated, reloading data...');
        setTimeout(() => this.loadPerformanceData(), 500); // Small delay to ensure data is saved
      }
    });

    // Also refresh periodically in case of missed notifications
    setInterval(() => {
      this.loadPerformanceData();
    }, 5000);
  }

  loadPerformanceData(): void {
    console.log('📊 Dashboard: Loading performance data...');
    
    // Load directly from localStorage for reliability
    const userPerformances = this.getPerformancesFromLocalStorage();
    
    console.log('📊 Dashboard: Loaded from localStorage:', userPerformances);
    
    if (userPerformances && userPerformances.length > 0) {
      this.performances = userPerformances.sort((a, b) => {
        const timeB = b.completedAt ? new Date(b.completedAt).getTime() : 0;
        const timeA = a.completedAt ? new Date(a.completedAt).getTime() : 0;
        return timeB - timeA;
      });
      this.totalQuizzes = userPerformances.length;
      this.calculateStats();
      console.log('✅ Dashboard: Data loaded successfully. Total quizzes:', this.totalQuizzes);
    } else {
      console.warn('⚠️ Dashboard: No performance data found');
      this.performances = [];
      this.totalQuizzes = 0;
      this.averageScore = 0;
      this.bestScore = 0;
    }
  }

  getPerformancesFromLocalStorage(): UserPerformance[] {
    try {
      const userId = localStorage.getItem('userId');
      console.log('📊 Dashboard: Current user ID:', userId);
      
      const allPerformances = localStorage.getItem('userPerformances');
      console.log('📊 Dashboard: All stored data:', allPerformances);
      
      if (!allPerformances) {
        return [];
      }
      
      const performances = JSON.parse(allPerformances);
      console.log('📊 Dashboard: Parsed performances:', performances);
      
      // Filter by current user ID
      let userPerfs = performances.filter((p: any) => p.userId === userId);
      
      // Remove duplicates - keep only unique combinations of category, difficulty, and score within 10 seconds
      userPerfs = this.deduplicatePerformances(userPerfs);
      
      console.log('📊 Dashboard: Filtered by user, count:', userPerfs.length);
      
      return userPerfs;
    } catch (error) {
      console.error('❌ Error loading from localStorage:', error);
      return [];
    }
  }

  deduplicatePerformances(performances: UserPerformance[]): UserPerformance[] {
    const seen = new Set<string>();
    const deduplicated: UserPerformance[] = [];
    const now = Date.now();
    const TEN_SECONDS_MS = 10000;

    // Iterate from newest to oldest (reverse order)
    for (let i = performances.length - 1; i >= 0; i--) {
      const perf = performances[i];
      const completedTime = perf.completedAt ? new Date(perf.completedAt).getTime() : now;
      
      // Create a signature for this quiz attempt
      const signature = `${perf.category}_${perf.difficultyLevel}_${perf.correctAnswers}`;
      
      // Only keep the first (most recent) instance of each signature
      if (!seen.has(signature)) {
        seen.add(signature);
        deduplicated.unshift(perf); // Add to beginning to maintain reverse order
      } else {
        console.log('⚠️ Dashboard: Removing duplicate quiz:', signature);
      }
    }

    return deduplicated;
  }

  calculateStats(): void {
    if (this.performances.length === 0) {
      this.averageScore = 0;
      this.bestScore = 0;
      return;
    }

    // Calculate average score
    const totalScore = this.performances.reduce((sum, perf) => 
      sum + this.getPercentage(perf), 0
    );
    this.averageScore = totalScore / this.performances.length;

    // Calculate best score
    this.bestScore = Math.max(...this.performances.map(perf => 
      this.getPercentage(perf)
    ));
  }

  getDifficultyLabel(level: number): string {
    return this.performanceService.getDifficultyLabel(level);
  }

  getPercentage(performance: UserPerformance): number {
    return this.performanceService.getPercentage(performance);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', { 
      year: 'numeric', 
      month: 'short', 
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  getCardClass(performance: UserPerformance): string {
    const percentage = this.getPercentage(performance);
    if (percentage >= 80) return 'excellent';
    if (percentage >= 60) return 'good';
    if (percentage >= 40) return 'average';
    return 'poor';
  }

  getResultClass(performance: UserPerformance): string {
    const percentage = this.getPercentage(performance);
    if (percentage >= 80) return 'result-excellent';
    if (percentage >= 60) return 'result-good';
    if (percentage >= 40) return 'result-average';
    return 'result-poor';
  }

  getResultText(performance: UserPerformance): string {
    const percentage = this.getPercentage(performance);
    if (percentage >= 80) return '🎉 Excellent!';
    if (percentage >= 60) return '👍 Good Job!';
    if (percentage >= 40) return '📚 Keep Practicing';
    return '💪 Try Again';
  }
}
