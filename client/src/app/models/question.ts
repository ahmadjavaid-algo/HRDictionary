import { QuestionOptionDto } from './questionoption';

// DTO used for full detail view or API response
export interface QuestionDto {
  questionId: string;
  questionnaireId: string;
  text: string;
  type: string; // e.g., 'Boolean', 'Checkbox', 'FormInput'
  order: number;
  createdAt: string;
  updatedAt?: string | null;
  options: QuestionOptionDto[]; // populated for Checkbox/MCQ type
}

// For creating a new question
export interface QuestionCreateRequest {
  questionnaireId: string;
  text: string;
  type: string;
  order: number;
}

// For updating an existing question
export interface QuestionUpdateRequest {
  text: string;
  type: string;
  order: number;
}
