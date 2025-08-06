import { Component, inject, OnInit } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { QuestionnaireService } from '../../services/questionnaire';
import { AuthService } from '../../services/auth';
import { ConfirmDialogComponent } from '../shared/confirm-dialog';

import { QuestionnaireDto } from '../../models/questionnaire';
import { QuestionnaireFormComponent } from '../questionnaireform/questionnaire-form';
import { MatTableModule } from '@angular/material/table';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { QuestionFormComponent } from '../question-form/question-form';
import { QuestionListComponent } from '../question-list/question-list';

@Component({
  selector: 'app-questionnaire',
  standalone: true,
  imports: [
    CommonModule,
    DatePipe,
    FormsModule,
    HttpClientModule,
    MatDialogModule,
    MatSnackBarModule,
    MatTableModule,
    MatInputModule,
    MatPaginatorModule,
    MatIconModule,
    MatButtonModule,
    MatFormFieldModule,
    QuestionListComponent // 👈 include this to render expanded questions
  ],
  templateUrl: './questionnaire.html',
  styleUrls: ['./questionnaire.scss'],
})
export class QuestionnaireComponent implements OnInit {
  questionnaires: QuestionnaireDto[] = [];
  displayedColumns: string[] = ['expand', 'title', 'experienceYears', 'createdAt', 'questionCount', 'actions'];
  fullColumns: string[] = [...this.displayedColumns]; // required for template
  searchTerm = '';
  pageSize = 10;
  totalItems = 0;
  pageIndex = 0;
  expandedId: string | null = null;

  private questionnaireService = inject(QuestionnaireService);
  private authService = inject(AuthService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  ngOnInit(): void {
    this.loadQuestionnaires();
  }

  loadQuestionnaires(): void {
    this.questionnaireService.getPaged(this.pageIndex + 1, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        this.questionnaires = res.items;
        this.totalItems = res.totalCount;
      },
      error: () => this.snackBar.open('❌ Failed to load questionnaires', 'Close', { duration: 3000 })
    });
  }

  onSearch(): void {
    this.pageIndex = 0;
    this.loadQuestionnaires();
  }

  onPageChange(event: any): void {
    this.pageSize = event.pageSize;
    this.pageIndex = event.pageIndex;
    this.loadQuestionnaires();
  }

  openCreate(): void {
    const dialogRef = this.dialog.open(QuestionnaireFormComponent, {
      width: '450px',
      data: { mode: 'create', initialData: {} },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((formData: any) => {
      if (formData) {
        this.questionnaireService.create(formData).subscribe({
          next: () => {
            this.snackBar.open('✅ Questionnaire created', 'Close', { duration: 3000 });
            this.loadQuestionnaires();
          },
          error: () =>
            this.snackBar.open('❌ Failed to create questionnaire', 'Close', { duration: 3000 })
        });
      }
    });
  }

openQuestionForm(questionnaireId: string): void {
  const dialogRef = this.dialog.open(QuestionFormComponent, {
    width: '550px',
    data: { questionnaireId },
    disableClose: false,
    autoFocus: false
  });

  dialogRef.afterClosed().subscribe((added: boolean) => {
    if (added) {
      this.loadQuestionnaires(); // ✅ refresh the question count
      this.expandedId = questionnaireId; // ✅ re-expand if needed
    }
  });
}




  editQuestionnaire(item: QuestionnaireDto): void {
    const dialogRef = this.dialog.open(QuestionnaireFormComponent, {
      width: '450px',
      data: { mode: 'edit', initialData: item },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((updatedData: any) => {
      if (updatedData) {
        this.questionnaireService.update(item.questionnaireId, updatedData).subscribe({
          next: () => {
            this.snackBar.open('✅ Questionnaire updated', 'Close', { duration: 3000 });
            this.loadQuestionnaires();
          },
          error: () =>
            this.snackBar.open('❌ Failed to update questionnaire', 'Close', { duration: 3000 })
        });
      }
    });
  }

  deleteQuestionnaire(id: string): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '350px',
      data: {
        title: 'Delete Questionnaire',
        message: 'Are you sure you want to delete this questionnaire?'
      },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.questionnaireService.delete(id).subscribe({
          next: () => {
            this.snackBar.open('✅ Questionnaire deleted', 'Close', { duration: 3000 });
            this.loadQuestionnaires();
          },
          error: () =>
            this.snackBar.open('❌ Failed to delete questionnaire', 'Close', { duration: 3000 })
        });
      }
    });
  }

  toggleExpand(id: string): void {
    this.expandedId = this.expandedId === id ? null : id;
  }
}
