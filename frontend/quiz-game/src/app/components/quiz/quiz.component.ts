import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { QuizService, Question, QuizResult } from '../../services/quiz.service';
import { PerformanceService, UserPerformance } from '../../services/performance.service';

@Component({
  selector: 'app-quiz',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './quiz.component.html',
  styleUrl: './quiz.component.css',
  providers: [QuizService]
})
export class QuizComponent implements OnInit {
  questions: Question[] = [];
  selectedCategory: string = '';
  selectedDifficulty: number = 0; // 0 means all difficulties
  selectedQuestionCount: number = 10;
  categories: string[] = ['All', 'Geography', 'Science', 'History', 'Literature', 'Art', 'Mathematics'];
  difficulties: { label: string; value: number }[] = [
    { label: 'All Levels', value: 0 },
    { label: 'Easy (1)', value: 1 },
    { label: 'Medium (2)', value: 2 },
    { label: 'Hard (3)', value: 3 }
  ];
  questionCounts: number[] = [5, 10, 15, 20];
  currentQuestionIndex: number = 0;
  playerName: string = '';
  score: number = 0;
  quizStarted: boolean = false;
  quizCompleted: boolean = false;
  playerAnswers: { [key: string]: string } = {};
  loading: boolean = false;
  startTime: number = 0;
  quizCompletedOnce: boolean = false; // Flag to prevent duplicate saves

  constructor(
    private quizService: QuizService, 
    private performanceService: PerformanceService,
    private cdr: ChangeDetectorRef
  ) {
    this.playerName = localStorage.getItem('userName') || 'User';
  }

  ngOnInit() {}

  startQuiz(category: string) {
    this.selectedCategory = category;
    this.loading = true;
    this.startTime = Date.now(); // Record start time

    console.log('🚀 Starting quiz:', { category, difficulty: this.selectedDifficulty, questionCount: this.selectedQuestionCount });

    let request: any;

    if (category === 'All') {
      if (this.selectedDifficulty === 0) {
        request = this.quizService.getAllQuestions();
      } else {
        request = this.quizService.getQuestionsByDifficulty(this.selectedDifficulty);
      }
    } else {
      if (this.selectedDifficulty === 0) {
        request = this.quizService.getQuestionsByCategory(category);
      } else {
        request = this.quizService.getQuestionsByCategoryAndDifficulty(category, this.selectedDifficulty);
      }
    }

    request.subscribe({
      next: (data: any) => {
        console.log('📦 API Response:', data);
        
        if (Array.isArray(data) && data.length > 0) {
          // Shuffle and select the requested number of questions
          const shuffled = this.shuffleArray([...data]);
          this.questions = shuffled.slice(0, this.selectedQuestionCount);
          
          if (this.questions.length < this.selectedQuestionCount) {
            console.warn('⚠️ Only', this.questions.length, 'questions available, requested', this.selectedQuestionCount);
          }
          
          this.quizStarted = true;
          this.loading = false;
          this.cdr.detectChanges();
          console.log('✅ Quiz loaded with', this.questions.length, 'questions');
        } else {
          this.loading = false;
          console.warn('⚠️ No questions found');
          alert('❌ No questions found. Please try another category or difficulty level.');
        }
      },
      error: (err: any) => {
        console.error('❌ API Error:', err);
        this.loading = false;
        const errorMsg = err?.error?.message || err?.message || err?.status || 'Unknown error';
        alert('Error loading questions:\n' + errorMsg);
      }
    });
  }

  shuffleArray<T>(array: T[]): T[] {
    const shuffled = [...array];
    for (let i = shuffled.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [shuffled[i], shuffled[j]] = [shuffled[j], shuffled[i]];
    }
    return shuffled;
  }

  getDifficultyLabel(): string {
    const diff = this.difficulties.find(d => d.value === this.selectedDifficulty);
    return diff ? diff.label : 'All Levels';
  }

  getCategoryIcon(category: string): string {
    const icons: { [key: string]: string } = {
      'All': '🌍',
      'Geography': '🗺️',
      'Science': '🔬',
      'History': '📚',
      'Literature': '📖',
      'Art': '🎨',
      'Mathematics': '🔢'
    };
    return icons[category] || '📋';
  }

  selectAnswer(answer: string) {
    const currentQuestion = this.questions[this.currentQuestionIndex];
    if (currentQuestion.id) {
      this.playerAnswers[currentQuestion.id] = answer;
    }
  }

  getAnswer(questionId: string | undefined): string {
    if (!questionId) return '';
    return this.playerAnswers[questionId] || '';
  }

  nextQuestion() {
    if (this.currentQuestionIndex < this.questions.length - 1) {
      this.currentQuestionIndex++;
    } else {
      this.completeQuiz();
    }
  }

  previousQuestion() {
    if (this.currentQuestionIndex > 0) {
      this.currentQuestionIndex--;
    }
  }

  completeQuiz() {
    // Prevent duplicate saves
    if (this.quizCompletedOnce) {
      console.log('⚠️ Quiz: Already completed once, ignoring duplicate call');
      return;
    }
    this.quizCompletedOnce = true;

    // Calculate score
    this.score = 0;
    this.questions.forEach((question) => {
      if (question.id && this.playerAnswers[question.id] === question.correctAnswer) {
        this.score++;
      }
    });

    // Calculate duration
    const duration = Math.floor((Date.now() - this.startTime) / 1000);
    
    // Generate unique ID using timestamp
    const uniqueId = Date.now().toString();
    
    // Save to performance service for dashboard
    const performance: UserPerformance = {
      id: uniqueId,
      userId: this.performanceService.getCurrentUserId(),
      category: this.selectedCategory || 'All',
      difficultyLevel: this.selectedDifficulty || 0,
      totalQuestions: this.questions.length,
      correctAnswers: this.score,
      score: (this.score / this.questions.length) * 100,
      completedAt: new Date().toISOString(),
      duration: `${duration}s`
    };

    console.log('📝 Quiz: Saving performance...', performance);

    // Save directly to localStorage first
    this.saveToLocalStorage(performance);
    console.log('✅ Quiz: Saved to localStorage (ID: ' + uniqueId + ')');

    // Then try to notify backend (optional)
    this.performanceService.recordPerformance(performance).subscribe({
      next: () => {
        console.log('✅ Quiz: Performance recorded in service');
        
        // Also try to save to backend results (optional, won't block)
        const result: QuizResult = {
          id: undefined,
          playerName: this.playerName,
          score: this.score,
          totalQuestions: this.questions.length,
          completedAt: new Date().toISOString(),
          category: this.selectedCategory
        };

        this.quizService.saveResult(result).subscribe({
          next: () => console.log('✅ Quiz: Result saved to backend'),
          error: (err) => console.warn('⚠️ Quiz: Could not save result to backend (non-critical):', err)
        });

        // Notify dashboard to refresh
        this.performanceService.notifyPerformanceUpdated();
        this.quizCompleted = true;
      },
      error: (err) => {
        console.error('❌ Quiz: Error recording performance:', err);
        // Still complete quiz and notify dashboard even if service fails
        this.performanceService.notifyPerformanceUpdated();
        this.quizCompleted = true;
      }
    });
  }

  saveToLocalStorage(performance: UserPerformance): void {
    try {
      const existingData = localStorage.getItem('userPerformances') || '[]';
      const performances = JSON.parse(existingData);
      
      performances.push({
        ...performance,
        id: performances.length + 1,
        savedAt: new Date().toISOString()
      });
      
      localStorage.setItem('userPerformances', JSON.stringify(performances));
      console.log('✅ Quiz: Data persisted to localStorage');
      console.log('📊 Quiz: Current localStorage:', localStorage.getItem('userPerformances'));
    } catch (error) {
      console.error('❌ Quiz: Error saving to localStorage:', error);
    }
  }

  resetQuiz() {
    this.quizStarted = false;
    this.quizCompleted = false;
    this.quizCompletedOnce = false; // Reset the duplicate prevention flag
    this.currentQuestionIndex = 0;
    this.playerName = '';
    this.score = 0;
    this.selectedCategory = '';
    this.playerAnswers = {};
  }

  get currentQuestion(): Question {
    return this.questions[this.currentQuestionIndex];
  }

  get progress(): number {
    return ((this.currentQuestionIndex + 1) / this.questions.length) * 100;
  }
}
