import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  statusCode: number;
}

export interface AnswerResponse {
  id: number;
  answerText: string;
  answerOrder: number;
}

export interface QuestionResponse {
  id: number;
  questionText: string;
  answers: AnswerResponse[];
}

export interface ExamAnswer {
  questionId: number;
  selectedAnswerId: number;
}

export interface SubmitExamRequest {
  userName: string;
  answers: ExamAnswer[];
}

export interface ExamResultResponse {
  id: number;
  userName: string;
  score: number;
  totalQuestions: number;
}

@Injectable({ providedIn: 'root' })
export class ExamService {
  private readonly httpClient = inject(HttpClient);
  private readonly examApiBaseUrl = 'https://localhost:7058/api/v1/exam';

  getExamQuestions(): Observable<QuestionResponse[]> {
    return this.httpClient
      .get<ApiResponse<QuestionResponse[]>>(`${this.examApiBaseUrl}/questions`)
      .pipe(map(response => response.data));
  }

  submitExam(request: SubmitExamRequest): Observable<ExamResultResponse> {
    return this.httpClient
      .post<ApiResponse<ExamResultResponse>>(`${this.examApiBaseUrl}/submit`, request)
      .pipe(map(response => response.data));
  }
}
