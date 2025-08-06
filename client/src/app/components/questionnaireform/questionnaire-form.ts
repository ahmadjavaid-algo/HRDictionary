import { Component, Inject, inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from "@angular/material/card";

@Component({
  selector: 'app-questionnaire-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule
],
  templateUrl: './questionnaire-form.html',
  styleUrls: ['./questionnaire-form.scss']
})
export class QuestionnaireFormComponent {
  form: FormGroup;
  isEditMode: boolean;

  private fb = inject(FormBuilder);

  constructor(
    private dialogRef: MatDialogRef<QuestionnaireFormComponent>,
    @Inject(MAT_DIALOG_DATA)
    public data: {
      mode: 'create' | 'edit',
      initialData?: any
    }
  ) {
    this.isEditMode = data.mode === 'edit';

    this.form = this.fb.group({
      title: [data.initialData?.title || '', [Validators.required, Validators.maxLength(200)]],
      experienceYears: [data.initialData?.experienceYears || 0, [Validators.required, Validators.min(0)]]
    });
  }

  submit(): void {
    if (this.form.valid) {
      this.dialogRef.close(this.form.value);
    }
  }

  cancel(): void {
    this.dialogRef.close();
  }
}
