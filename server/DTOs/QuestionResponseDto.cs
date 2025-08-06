
    public class QuestionResponseDto
    {
        public Guid ResponseId { get; set; }
        public Guid QuestionId { get; set; }
        public string? AnswerText { get; set; } // For text/boolean/number responses
        public List<Guid>? SelectedOptionIds { get; set; } // For MCQs (checkbox/multi-select)
    }

