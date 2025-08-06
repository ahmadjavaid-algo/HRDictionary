import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatCard } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { MatSnackBar } from '@angular/material/snack-bar';

import { TechStackService } from '../../services/techstack';
import { OpenPositionService } from '../../services/open-position';
import { TechnologyStackDto } from '../../models/techstack';
import { OpenPositionCreateRequest, OpenPositionUpdateRequest } from '../../models/open-position';
import { AuthService } from '../../services/auth';
import { UserService } from '../../services/user';
import { UserListDto } from '../../models/user';
import { UserDropdownDto } from '../../models/user';

@Component({
  selector: 'app-open-position-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCard,
    MatIconModule
  ],
  templateUrl: './open-position-form.html'
})
export class OpenPositionFormComponent implements OnInit {
  form!: FormGroup;
  techStacks: TechnologyStackDto[] = [];
  assignedUsers: UserDropdownDto[] = [];


  constructor(
    private fb: FormBuilder,
    private techService: TechStackService,
    private positionService: OpenPositionService,
    private dialogRef: MatDialogRef<OpenPositionFormComponent>,
    private snackBar: MatSnackBar,
    private authService: AuthService,
    private userService: UserService,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      experienceRequired: [this.data?.experienceRequired || '', Validators.required],
      team: [this.data?.team || '', Validators.required],
      jobDescription: [this.data?.jobDescription || '', Validators.required],
      priority: [this.data?.priority || '', Validators.required],
      status: [this.data?.status || '', Validators.required],
      assignedTo: [this.data?.assignedTo || '', Validators.required],
      techIds: [[]]
    });

    this.techService.getForDropdown().subscribe(stacks => {
      this.techStacks = stacks;
      if (this.data?.techIds) {
        this.form.patchValue({ techIds: this.data.techIds });
      }
    });

    this.userService.getUsersForDropdown().subscribe(users => {
      this.assignedUsers = users;
      if (this.data?.assignedTo) {
        this.form.patchValue({ assignedTo: this.data.assignedTo });
      }
    });
  }

  save(): void {
    if (this.form.invalid) {
      console.warn('❌ Form is invalid. Please check the fields.');
      return;
    }

    const values = this.form.value;
    const userId = this.authService.getUserId();

    const request: OpenPositionCreateRequest | OpenPositionUpdateRequest = {
      experienceRequired: values.experienceRequired,
      team: values.team,
      jobDescription: values.jobDescription,
      priority: values.priority,
      status: values.status,
      techIds: values.techIds,
      assignedTo: values.assignedTo,
      createdBy: userId
    };

    const request$ = this.data?.positionId
      ? this.positionService.updateOpenPosition(this.data.positionId, request)
      : this.positionService.createOpenPosition(request);

    request$.subscribe({
      next: () => {
        const action = this.data?.positionId ? 'Updated' : 'Created';
        this.snackBar.open(`${action} position successfully`, 'Close', { duration: 4000 });
        this.dialogRef.close(true);
      },
      error: err => {
        console.error('❌ Error saving position:', err);
        this.snackBar.open('Error occurred while saving position', 'Close', { duration: 4000 });
      }
    });
  }

  cancel(): void {
    this.dialogRef.close();
  }
}
