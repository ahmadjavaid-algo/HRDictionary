import { QuestionDto } from './question'; // Ensure you have this model defined

// ✅ Basic summary view (e.g., list page)
export interface QuestionnaireDto {
  questionnaireId: string;
  title: string;
  experienceYears: number;
  createdAt: string;
  updatedAt?: string | null;
  questionCount: number;
}

// ✅ Full details including all questions
export interface QuestionnaireDetailDto {
  questionnaireId: string;
  title: string;
  experienceYears: number;
  createdAt: string;
  updatedAt?: string | null;
  questions: QuestionDto[];
}

// ✅ Used when creating a new questionnaire
export interface QuestionnaireCreateDto {
  title: string;
  experienceYears: number;
}

// ✅ Used when updating a questionnaire
export interface QuestionnaireUpdateDto {
  title: string;
  experienceYears: number;
}
