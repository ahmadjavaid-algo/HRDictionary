import { Component, Inject, OnInit } from '@angular/core';
import {
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import {
  MatDialogRef,
  MAT_DIALOG_DATA,
  MatDialogModule
} from '@angular/material/dialog';
import {
  MatSnackBar,
  MatSnackBarModule
} from '@angular/material/snack-bar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';

import { QuestionService } from '../../services/question';
import { QuestionOptionService } from '../../services/question-option';
import {
  QuestionCreateRequest,
  QuestionUpdateRequest
} from '../../models/question';
import {
  QuestionOptionCreateRequest,
  QuestionOptionDto
} from '../../models/questionoption';

@Component({
  selector: 'app-question-form',
  standalone: true,
  templateUrl: './question-form.html',
  styleUrls: ['./question-form.scss'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCheckboxModule,
    MatIconModule,
    MatButtonModule,
    MatDialogModule,
    MatSnackBarModule,
    MatCardModule
  ]
})
export class QuestionFormComponent implements OnInit {
  form!: FormGroup;
  questionnaireId!: string;
  isSubmitting = false;
  isEditMode = false;
  questionId: string | null = null;

  get options(): FormArray {
    return this.form.get('options') as FormArray;
  }

  constructor(
    private fb: FormBuilder,
    private questionService: QuestionService,
    private optionService: QuestionOptionService,
    private snackBar: MatSnackBar,
    private dialogRef: MatDialogRef<QuestionFormComponent>,
    @Inject(MAT_DIALOG_DATA)
    public data: {
      questionnaireId: string;
      mode?: 'create' | 'edit';
      initialData?: any;
    }
  ) {
    this.questionnaireId = data.questionnaireId;
    this.isEditMode = data?.mode === 'edit';
  }

  ngOnInit(): void {
    this.form = this.fb.group({
      text: ['', Validators.required],
      type: ['FormInput', Validators.required],
      order: [1, [Validators.required, Validators.min(1)]],
      options: this.fb.array([])
    });

    // Watch for type changes
    this.form.get('type')?.valueChanges.subscribe((val) => {
      if (val === 'Checkbox' && this.options.length === 0) {
        this.addOption();
      } else if (val !== 'Checkbox') {
        this.options.clear();
      }
    });

    // If editing, patch form
    if (this.isEditMode && this.data.initialData) {
      const q = this.data.initialData;
      this.questionId = q.questionId;

      this.form.patchValue({
        text: q.text,
        type: q.type,
        order: q.order
      });

      if (q.type === 'Checkbox' && q.options) {
        q.options.forEach((opt: QuestionOptionDto) => {
          this.options.push(
            this.fb.group({
              optionId: [opt.optionId],
              text: [opt.text, Validators.required],
              isCorrect: [opt.isCorrect]
            })
          );
        });
      }
    }
  }

  addOption(): void {
    this.options.push(
      this.fb.group({
        text: ['', Validators.required],
        isCorrect: [false]
      })
    );
  }

  removeOption(index: number): void {
    this.options.removeAt(index);
  }

  submit(): void {
  if (this.form.invalid) return;

  this.isSubmitting = true;
  const { text, type, order, options } = this.form.value;

  if (this.isEditMode && this.questionId) {
    const updateDto: QuestionUpdateRequest = { text, type, order };
    this.questionService.update(this.questionId, updateDto).subscribe({
      next: async () => {
        try {
          // Process options if type is Checkbox
          if (type === 'Checkbox') {
            const originalOptions = this.data.initialData.options as QuestionOptionDto[];
            const updatedOptions = options as any[];

            const originalIds = new Set(originalOptions.map(o => o.optionId));

            // 1. Update or Add options
            for (const opt of updatedOptions) {
              if (opt.optionId) {
                // Existing -> update
                await this.optionService
                  .updateOption(opt.optionId, { text: opt.text, isCorrect: opt.isCorrect })
                  .toPromise();
                originalIds.delete(opt.optionId); // Mark as handled
              } else {
                // New -> add
                await this.optionService
                  .addOption(this.questionId!, { text: opt.text, isCorrect: opt.isCorrect })
                  .toPromise();
              }
            }

            // 2. Delete any original options that were removed
            for (const deletedId of originalIds) {
              await this.optionService.deleteOption(deletedId).toPromise();
            }
          }

          this.snackBar.open('✅ Question updated', 'Close', { duration: 3000 });
          this.dialogRef.close(true);
        } catch (error) {
          this.snackBar.open('❌ Failed to update options', 'Close', { duration: 3000 });
          this.isSubmitting = false;
        }
      },
      error: () => {
        this.snackBar.open('❌ Failed to update question', 'Close', { duration: 3000 });
        this.isSubmitting = false;
      }
    });
  } else {
    // ✅ Already works for create
    const createDto: QuestionCreateRequest = {
      questionnaireId: this.questionnaireId,
      text,
      type,
      order
    };

   this.questionService.create(createDto).subscribe({
  next: async ({ id: questionId }) => {
    try {
      if (type === 'Checkbox' && options.length > 0) {
        const addOptions = options.map((opt: QuestionOptionCreateRequest) =>
          this.optionService.addOption(questionId, opt).toPromise()
        );
        await Promise.all(addOptions);
        this.snackBar.open('✅ Question with options created', 'Close', { duration: 3000 });
      } else {
        this.snackBar.open('✅ Question created successfully', 'Close', { duration: 3000 });
      }

      this.dialogRef.close(true); // 👈 always close once success is done
    } catch (err) {
      this.snackBar.open('❌ Failed to add options', 'Close', { duration: 3000 });
      this.isSubmitting = false;
    }
  },
  error: () => {
    this.snackBar.open('❌ Failed to create question', 'Close', { duration: 3000 });
    this.isSubmitting = false;
  }
});

  }
}


  cancel(): void {
    this.dialogRef.close();
  }
}
