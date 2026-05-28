import { Component, inject, signal, OnInit, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ExamService, QuestionResponse, ExamResultResponse } from './exam.service';

type ViewMode = 'taking' | 'result';

@Component({
  selector: 'app-exam',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './exam.html',
  styleUrl: './exam.scss',
})
export class ExamComponent implements OnInit {
  private readonly examService = inject(ExamService);

  currentView = signal<ViewMode>('taking');
  examQuestions = signal<QuestionResponse[]>([]);
  candidateName = signal('');
  selectedAnswerByQuestionId = signal<Map<number, number>>(new Map());
  validationMessage = signal('');
  submittedExamResult = signal<ExamResultResponse | null>(null);

  panelLabel = computed(() => this.currentView() === 'taking' ? 'IT 10-1' : 'IT 10-2');

  ngOnInit(): void {
    this.loadExamQuestions();
  }

  loadExamQuestions(): void {
    this.examService.getExamQuestions().subscribe({
      next: (questions) => this.examQuestions.set(questions),
      error: (err) => console.error('Load failed', err),
    });
  }

  selectAnswer(questionId: number, answerId: number): void {
    if (this.currentView() === 'result') {
      return;
    }

    const selectedMap = new Map(this.selectedAnswerByQuestionId());
    selectedMap.set(questionId, answerId);
    this.selectedAnswerByQuestionId.set(selectedMap);
  }

  isSelected(questionId: number, answerId: number): boolean {
    return this.selectedAnswerByQuestionId().get(questionId) === answerId;
  }

  submitExam(): void {
    const candidateFullName = this.candidateName().trim();

    if (!candidateFullName) {
      this.validationMessage.set('กรุณากรอกชื่อ-สกุล');
      return;
    }

    if (this.selectedAnswerByQuestionId().size !== this.examQuestions().length) {
      this.validationMessage.set('กรุณาเลือกคำตอบให้ครบทุกข้อ');
      return;
    }

    this.validationMessage.set('');
    const selectedAnswers = Array.from(this.selectedAnswerByQuestionId().entries())
      .map(([questionId, selectedAnswerId]) => ({ questionId, selectedAnswerId }));

    this.examService.submitExam({ userName: candidateFullName, answers: selectedAnswers }).subscribe({
      next: (examResult) => {
        this.submittedExamResult.set(examResult);
        this.currentView.set('result');
      },
      error: (err) => {
        console.error('Submit failed', err);
        this.validationMessage.set('ส่งข้อสอบไม่สำเร็จ');
      },
    });
  }

  restartExam(): void {
    this.candidateName.set('');
    this.selectedAnswerByQuestionId.set(new Map());
    this.submittedExamResult.set(null);
    this.validationMessage.set('');
    this.currentView.set('taking');
  }
}
