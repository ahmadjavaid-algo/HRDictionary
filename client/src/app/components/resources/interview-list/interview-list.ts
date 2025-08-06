import { Component, Input, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InterviewDto } from '../../../models/resource';
import { ResourceService } from '../../../services/resource';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDividerModule } from '@angular/material/divider';
import { MatDialog } from '@angular/material/dialog';
import { InterviewFormComponent } from '../interview-form/interview-form'; // adjust path if needed
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

@Component({
  selector: 'app-interview-list',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatButtonModule,
    MatCardModule,
    MatDividerModule,
    MatSnackBarModule
  ],
  templateUrl: './interview-list.html',
  styleUrls: ['./interview-list.scss']
})
export class InterviewListComponent implements OnInit {
  @Input() resourceId!: string;
  interviews: InterviewDto[] = [];
  isLoading = false;

  constructor(
    private resourceService: ResourceService,
    private dialog: MatDialog,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.fetchInterviews();
  }

  fetchInterviews(): void {
    this.isLoading = true;
    this.resourceService.getInterviewsByResourceId(this.resourceId).subscribe({
      next: data => {
        this.interviews = data;
        this.isLoading = false;
      },
      error: () => {
        this.snackBar.open('Failed to load interviews', 'Close', { duration: 3000 });
        this.isLoading = false;
      }
    });
  }

  openEdit(interview: InterviewDto): void {
    const dialogRef = this.dialog.open(InterviewFormComponent, {
      width: '600px',
      data: {
        interview,
        resourceId: this.resourceId
      }
    });

    dialogRef.afterClosed().subscribe(res => {
      if (res) {
        this.fetchInterviews();
      }
    });
  }

  deleteInterview(interviewId: string): void {
    this.resourceService.deleteInterview(interviewId).subscribe({
      next: () => {
        this.snackBar.open('Interview deleted successfully', 'Close', { duration: 3000 });
        this.fetchInterviews();
      },
      error: () => {
        this.snackBar.open('Failed to delete interview', 'Close', { duration: 3000 });
      }
    });
  }
}
