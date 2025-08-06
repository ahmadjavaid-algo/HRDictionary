import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { CommonModule } from '@angular/common';
import { ResourceService } from '../../../services/resource';
import { MatCard } from "@angular/material/card";
import { UserService } from '../../../services/user';
import { UserListDto } from '../../../models/user';
import { FormsModule } from '@angular/forms';
import { InterviewDto } from '../../../models/resource';

@Component({
  selector: 'app-interview-form',
  templateUrl: './interview-form.html',
  styleUrls: ['./interview-form.scss'],
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    FormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSnackBarModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
    MatCard
  ]
})
export class InterviewFormComponent implements OnInit {
  interviewForm: FormGroup;
  users: UserListDto[] = [];
  isEditMode = false;
compareById(a: any, b: any): boolean {
  const result = a === b;
  console.log('compareById', a, b, '->', result);
  return result;
}


  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<InterviewFormComponent>,
    @Inject(MAT_DIALOG_DATA)
    public data: { resourceId: string; interview?: InterviewDto },
    private resourceService: ResourceService,
    private userService: UserService,
    private snackBar: MatSnackBar
  ) {
    this.interviewForm = this.fb.group({
      scheduledOn: ['', Validators.required],
      scheduledById: ['', Validators.required],
      interviewers: [''],
      feedback: [''],
      status: ['', Validators.required]
    });

    this.isEditMode = !!data.interview;

  }

ngOnInit(): void {
  this.userService.getUsers(1, 1000).subscribe({
    next: res => {
      this.users = res.items;
      console.log('Users fetched:', this.users);

      if (this.isEditMode && this.data.interview) {
        const interview = this.data.interview;

        console.log('Interview (edit mode):', interview);
        console.log('scheduledById from interview:', interview.scheduledById);

        const matchedUser = this.users.find(u => u.userId === interview.scheduledById);
        console.log('Matched user in list:', matchedUser);

        if (!matchedUser) {
          console.warn('⚠️ scheduledById not found in users list!');
        }

        this.interviewForm.patchValue({
          scheduledOn: interview.scheduledOn,
          scheduledById: interview.scheduledById,
          interviewers: interview.interviewers,
          feedback: interview.feedback,
          status: interview.status
        });

        console.log('Form value after patch:', this.interviewForm.value);
      }
    },
    error: err => {
      console.error('Failed to fetch users', err);
      this.snackBar.open('Failed to load users', 'Close', { duration: 3000 });
    }
  });
}


  onSubmit(): void {
    if (this.interviewForm.invalid) {
      this.snackBar.open('Please fill all required fields', 'Close', { duration: 3000 });
      return;
    }

    const formValue = this.interviewForm.value;

    if (this.isEditMode && this.data.interview?.interviewId) {
      this.resourceService.updateInterview(this.data.interview.interviewId, formValue).subscribe({
        next: () => {
          this.snackBar.open('Interview updated successfully!', 'Close', { duration: 3000 });
          this.dialogRef.close(true);
        },
        error: err => {
          console.error('Failed to update interview', err);
          this.snackBar.open('Failed to update interview', 'Close', { duration: 4000 });
        }
      });
    } else {
      this.resourceService.addInterview(this.data.resourceId, formValue).subscribe({
        next: () => {
          this.snackBar.open('Interview added successfully!', 'Close', { duration: 3000 });
          this.dialogRef.close(true);
        },
        error: err => {
          console.error('Failed to add interview', err);
          this.snackBar.open('Failed to add interview', 'Close', { duration: 4000 });
        }
      });
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
