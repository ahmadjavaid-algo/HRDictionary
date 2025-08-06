
import { ResourceResponseViewDto, ResourceResponseSubmissionDto, QuestionResponseDto } from '../../models/resource-response';
import { FormsModule } from '@angular/forms';
import { Component, Input, OnInit, Output, EventEmitter, inject } from '@angular/core'; 
import { CommonModule, DatePipe } from '@angular/common';
import { QuestionnaireService } from '../../services/questionnaire';
import { QuestionnaireDetailDto } from '../../models/questionnaire';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { QuestionFormComponent } from '../question-form/question-form';
import { QuestionService } from '../../services/question';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { NgFor, NgIf } from '@angular/common';
import { ConfirmDialogComponent } from '../shared/confirm-dialog';
import { QuestionDto } from '../../models/question';
import { ResourceResponseService } from '../../services/resource-response';
import { MatCheckboxModule } from "@angular/material/checkbox";
import { MatRadioModule } from '@angular/material/radio';

@Component({
  selector: 'app-question-list',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule,
    MatDialogModule,
    MatSnackBarModule,
    NgFor,
    MatRadioModule,
    NgIf,
    DatePipe,
    FormsModule,
    ConfirmDialogComponent,
    MatCheckboxModule
],
  templateUrl: './question-list.html',
  styleUrls: ['./question-list.scss']
})
export class QuestionListComponent implements OnInit {

  @Input() questionnaireId!: string;
  @Input() resourceId?: string;
  @Input() respondedBy?: string;

  @Output() questionsChanged = new EventEmitter<void>();

  questions: QuestionDto[] = [];
  responses: Record<string, ResourceResponseViewDto> = {};

  private questionnaireService = inject(QuestionnaireService);
  private questionService = inject(QuestionService);
  private responseService = inject(ResourceResponseService);
  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);

  ngOnInit(): void {
    this.loadQuestions();
  }

  
onCheckboxChange(questionId: string, optionId: string, checked: boolean): void {
  const response = this.responses[questionId] || {
    answerText: '',
    selectedOptionIds: []
  };

  if (!response.selectedOptionIds) {
    response.selectedOptionIds = [];
  }

  if (checked) {
    if (!response.selectedOptionIds.includes(optionId)) {
      response.selectedOptionIds.push(optionId);
    }
  } else {
    response.selectedOptionIds = response.selectedOptionIds.filter(id => id !== optionId);
  }

  this.responses[questionId] = response;
}
onBooleanResponseChange(questionId: string, value: 'true' | 'false'): void {
  this.responses[questionId] = {
    ...this.responses[questionId],
    questionId,
    answerText: value,
    responseId: this.responses[questionId]?.responseId || '',
    selectedOptionIds: []
  };
}

loadQuestions(): void {
  this.questionnaireService.getById(this.questionnaireId).subscribe({
    next: (data) => {
      console.log('🧠 Loaded questions:', data.questions);
      this.questions = data.questions;

      if (this.resourceId && this.respondedBy) {
        this.loadResponses();
      }
    },
    error: () => {
      this.snackBar.open('Failed to load questions', 'Close', { duration: 3000 });
    }
  });
}

loadResponses(): void {
  for (const question of this.questions) {
    console.log(`🔍 Fetching response for question: ${question.questionId}`);
    this.responseService
      .getResponse(
        this.questionnaireId,
        question.questionId,
        this.resourceId!,
        this.respondedBy!
      )
      .subscribe({
        next: (res) => {
          console.log(`✅ Loaded response for ${question.questionId}`, res);
          this.responses[question.questionId] = res;
        },
        error: () => {
          console.warn(`⚠️ No existing response for ${question.questionId}`);
        }
      });
  }
}


  openEditForm(question: QuestionDto): void {
    const dialogRef = this.dialog.open(QuestionFormComponent, {
      width: '550px',
      data: {
        questionnaireId: this.questionnaireId,
        mode: 'edit',
        initialData: question
      },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((updated: boolean) => {
      if (updated) {
        this.loadQuestions();
        this.questionsChanged.emit();
      }
    });
  }

  deleteQuestion(id: string): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '350px',
      data: {
        title: 'Delete Question',
        message: 'Are you sure you want to delete this question?'
      },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.questionService.delete(id).subscribe({
          next: () => {
            this.snackBar.open('✅ Question deleted', 'Close', { duration: 3000 });
            this.loadQuestions();
            this.questionsChanged.emit();
          },
          error: () => {
            this.snackBar.open('❌ Failed to delete question', 'Close', { duration: 3000 });
          }
        });
      }
    });
  }

  onTextResponseChange(questionId: string, value: string): void {
    this.responses[questionId] = {
      ...this.responses[questionId],
      questionId,
      answerText: value,
      responseId: this.responses[questionId]?.responseId || '',
      selectedOptionIds: []
    };
  }

submitAll(): void {
  if (!this.resourceId || !this.respondedBy) {
    console.error('🚫 Submission blocked: Missing resourceId or respondedBy');
    return;
  }

const payload: ResourceResponseSubmissionDto = {
  resourceId: this.resourceId,
  questionnaireId: this.questionnaireId,
  respondedBy: this.respondedBy,
  responses: this.questions.map(q => {
    const r = this.responses[q.questionId];
    const baseResponse = {
      questionId: q.questionId,
      answerText: r?.answerText || '',
      selectedOptionIds: r?.selectedOptionIds || []
    };

    // Only include responseId if it exists
    return r?.responseId ? { ...baseResponse, responseId: r.responseId } : baseResponse;
  })
};

  console.log('📤 Submitting payload:', JSON.stringify(payload, null, 2));

  const isUpdate = payload.responses.some(r => r.responseId); // if any response has ID, call update()

  const request$ = isUpdate
    ? this.responseService.update(payload)
    : this.responseService.submit(payload);

  request$.subscribe({
    next: () => {
      console.log(isUpdate ? '♻️ Updated responses' : '✅ Submitted new responses');
      this.snackBar.open(
        isUpdate ? '♻️ Responses updated successfully' : '✅ Responses submitted',
        'Close',
        { duration: 3000 }
      );
    },
    error: (error) => {
      console.error('❌ Submission failed:', error);
      this.snackBar.open('❌ Failed to submit responses', 'Close', { duration: 3000 });
    }
  });
}


}
