
    public class ResourceResponseSubmissionDto
    {
        public Guid ResourceId { get; set; }
        public Guid QuestionnaireId { get; set; }
        public Guid RespondedBy { get; set; }
        public List<QuestionResponseDto> Responses { get; set; } = new();
    }

