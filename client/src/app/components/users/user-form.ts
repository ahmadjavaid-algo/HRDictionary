import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatSelectModule } from '@angular/material/select';
import { CommonModule } from '@angular/common';
import { MatCard } from '@angular/material/card';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatCard
  ],
  templateUrl: './user-form.html',
  styleUrls: ['./user-form.scss']
})
export class UserFormComponent implements OnInit {
  form!: FormGroup;
  roles = ['Admin', 'HR', 'Developer'];
  mode: 'create' | 'edit';

  constructor(
    private fb: FormBuilder,
    private dialogRef: MatDialogRef<UserFormComponent>,
    @Inject(MAT_DIALOG_DATA) public data: { mode: 'create' | 'edit'; initialData: any; currentUserId: string }
  ) {
    this.mode = data.mode;
  }

resetForm(): void {
  this.form = this.fb.group({
    userId: [''],
    fullName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    role: ['', Validators.required],
    password: ['']
  });
  }
  ngOnInit(): void {
    this.resetForm();

    if (this.mode === 'edit' && this.data.initialData) {
      this.form.patchValue({
        userId: this.data.initialData.userId || '',
        fullName: this.data.initialData.fullName || '',
        email: this.data.initialData.email || '',
        role: this.data.initialData.role || ''
      });
    }

    if (this.mode === 'create') {
      this.form.get('password')?.setValidators([Validators.required, Validators.minLength(6)]);
    }

    this.form.get('password')?.updateValueAndValidity();
  }

  onSubmit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.getRawValue());
    }
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
