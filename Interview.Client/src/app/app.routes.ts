import { Routes } from '@angular/router';
import { ExamComponent } from './features/exam/exam';

export const routes: Routes = [
  { path: '', component: ExamComponent },
  { path: '**', redirectTo: '' },
];
