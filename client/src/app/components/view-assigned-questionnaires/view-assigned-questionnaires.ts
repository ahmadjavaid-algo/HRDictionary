import { Component, Inject, OnInit, inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule, MatDialog } from '@angular/material/dialog';
import { QuestionnaireDto } from '../../models/questionnaire';
import { ResourceService } from '../../services/resource';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { QuestionListComponent } from "../question-list/question-list";
import { ConfirmDialogComponent } from '../shared/confirm-dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../services/auth'; 

@Component({
  selector: 'app-view-assigned-questionnaires',
  standalone: true,
  templateUrl: './view-assigned-questionnaires.html',
  styleUrls: ['./view-assigned-questionnaires.scss'],
  imports: [
    CommonModule,
    MatDialogModule,
    MatButtonModule,
    MatIconModule,
    MatTableModule,
    QuestionListComponent,
    MatSnackBarModule
  ]
})
export class ViewAssignedQuestionnairesComponent implements OnInit {
  questionnaires: QuestionnaireDto[] = [];
  expandedId: string | null = null;
  displayedColumns: string[] = ['expand', 'title', 'actions'];
  respondedBy!: string; 

  private dialog = inject(MatDialog);
  private snackBar = inject(MatSnackBar);
  private authService = inject(AuthService); 

  constructor(
    private resourceService: ResourceService,
    private dialogRef: MatDialogRef<ViewAssignedQuestionnairesComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { resourceId: string }
  ) {}

  ngOnInit(): void {
    this.respondedBy = this.authService.getUserId(); 

    this.resourceService.getAssignedQuestionnaires(this.data.resourceId).subscribe({
      next: q => (this.questionnaires = q),
      error: err => console.error('Error loading questionnaires', err)
    });
  }

  unassignQuestionnaire(questionnaireId: string): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '350px',
      data: {
        title: 'Unassign Questionnaire',
        message: 'Are you sure you want to unassign this questionnaire from the resource?'
      },
      disableClose: false
    });

    dialogRef.afterClosed().subscribe((confirmed: boolean) => {
      if (confirmed) {
        this.resourceService.unassignQuestionnaire(this.data.resourceId, questionnaireId).subscribe({
          next: () => {
            this.snackBar.open('Questionnaire unassigned successfully', 'Close', { duration: 3000 });
            this.questionnaires = this.questionnaires.filter(q => q.questionnaireId !== questionnaireId);
          },
          error: err => {
            console.error('Failed to unassign questionnaire', err);
            this.snackBar.open('Failed to unassign questionnaire', 'Close', { duration: 3000 });
          }
        });
      }
    });
  }

  toggleExpand(id: string): void {
    this.expandedId = this.expandedId === id ? null : id;
  }

  close(): void {
    this.dialogRef.close();
  }
}
