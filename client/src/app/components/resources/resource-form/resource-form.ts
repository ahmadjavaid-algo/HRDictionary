import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatCard } from '@angular/material/card';

import { ResourceService } from '../../../services/resource';
import { TechStackService } from '../../../services/techstack';
import { QuestionnaireService } from '../../../services/questionnaire'; // ✅ NEW
import { TechnologyStackDto } from '../../../models/techstack';
import { QuestionnaireDto } from '../../../models/questionnaire'; // ✅ You should define this

@Component({
  selector: 'app-resource-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatCard
  ],
  templateUrl: './resource-form.html'
})
export class ResourceFormComponent implements OnInit {
  form!: FormGroup;
  techStacks: TechnologyStackDto[] = [];
  questionnaires: QuestionnaireDto[] = []; // ✅ List of available questionnaires
  resumeFile: File | null = null;
  selectedFileName = '';

  constructor(
    private fb: FormBuilder,
    private resourceService: ResourceService,
    private techService: TechStackService,
    private questionnaireService: QuestionnaireService, // ✅ Inject service
    private dialogRef: MatDialogRef<ResourceFormComponent>,
    private snackBar: MatSnackBar,
    @Inject(MAT_DIALOG_DATA) public data: any
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      fullName: [this.data?.fullName || '', Validators.required],
      email: [this.data?.email || '', [Validators.required, Validators.email]],
      age: [this.data?.age || '', [Validators.required, Validators.min(18)]],
      experienceYears: [this.data?.experienceYears || '', Validators.required],
      primaryTechs: [this.data?.primaryTechs || []],
      otherTechs: [this.data?.otherTechs || []],
      questionnaireIds: [this.data?.questionnaireIds || []] // ✅ New control
    });

    this.techService.getForDropdown().subscribe(stacks => {
      this.techStacks = stacks;
    });

    this.questionnaireService.getAll().subscribe(qs => {
      this.questionnaires = qs;
    });

    if (this.data?.resumePath) {
      this.selectedFileName = this.data.resumePath.split('/').pop() || '';
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input?.files?.[0];

    if (file) {
      const allowedTypes = [
        'application/pdf',
        'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
      ];
      const allowedExtensions = ['.pdf', '.docx'];

      const fileTypeValid = allowedTypes.includes(file.type);
      const fileNameValid = allowedExtensions.some(ext => file.name.toLowerCase().endsWith(ext));

      if (!fileTypeValid && !fileNameValid) {
        this.snackBar.open('Only PDF or DOCX files are allowed', 'Close', { duration: 3000 });
        input.value = '';
        this.resumeFile = null;
        this.selectedFileName = '';
        return;
      }

      this.resumeFile = file;
      this.selectedFileName = file.name;
    }
  }

  save(): void {
    if (this.form.invalid) return;

    const formValues = this.form.value;

    const technologies = [
      ...formValues.primaryTechs.map((techId: string) => ({ TechId: techId, Type: 'Primary' })),
      ...formValues.otherTechs.map((techId: string) => ({ TechId: techId, Type: 'Other' }))
    ];

    const formData = new FormData();
    formData.append('fullName', formValues.fullName);
    formData.append('email', formValues.email);
    formData.append('age', String(formValues.age));
    formData.append('experienceYears', String(formValues.experienceYears));
    formData.append('technologies', JSON.stringify(technologies));

    // ✅ Add questionnaireIds
    const questionnaireIds: string[] = formValues.questionnaireIds || [];
    formData.append('questionnaireIds', JSON.stringify(questionnaireIds));

    if (this.resumeFile) {
      formData.append('resumeFile', this.resumeFile);
    } else if (this.data?.resumePath) {
      formData.append('resumePath', this.data.resumePath);
    }

    const request$ = this.data?.id
      ? this.resourceService.updateResourceWithFile(this.data.id, formData)
      : this.resourceService.createResourceWithFile(formData);

    request$.subscribe({
      next: () => {
        const action = this.data?.id ? 'Edited' : 'Added';
        this.snackBar.open(`${action}: ${formValues.fullName} (${formValues.email})`, 'Close', {
          duration: 4000
        });
        this.dialogRef.close(true);
      },
      error: err => {
        const action = this.data?.id ? 'edit' : 'add';
        const message =
          err.status === 403
            ? `Unauthorized: You cannot ${action} ${formValues.fullName}`
            : `Failed to ${action} resource`;
        this.snackBar.open(message, 'Close', { duration: 4000 });
        console.error(`${action} failed:`, err);
      }
    });
  }

  cancel(): void {
    this.dialogRef.close();
  }
}
