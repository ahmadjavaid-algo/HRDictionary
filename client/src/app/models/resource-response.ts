export interface QuestionResponseDto {
  responseId?: string;            // Corresponds to Guid in C#
  questionId: string;
  answerText?: string | null;    // Optional field for text/boolean/number
  selectedOptionIds?: string[];  // Optional for checkboxes (multi-select)
}

export interface ResourceResponseSubmissionDto {
  resourceId: string;
  questionnaireId: string;
  respondedBy: string;
  responses: QuestionResponseDto[];
}

export interface ResourceResponseViewDto {
  responseId: string;
  questionId: string;
  answerText?: string | null;
  selectedOptionIds: string[];
}
