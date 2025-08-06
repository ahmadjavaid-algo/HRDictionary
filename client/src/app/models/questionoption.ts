export interface QuestionOptionCreateRequest {
  text: string;
  isCorrect: boolean;
}

export interface QuestionOptionUpdateRequest {
  text: string;
  isCorrect: boolean;
}

// ✅ Full DTO returned by GET (used in getById or similar responses)
export interface QuestionOptionDto {
  optionId: string;
  questionId: string;
  text: string;
  isCorrect: boolean;
  createdAt: string;
  updatedAt?: string | null;
}
