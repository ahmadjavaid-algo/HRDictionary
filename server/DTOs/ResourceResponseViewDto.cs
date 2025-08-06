public class ResourceResponseViewDto
{
    public Guid ResponseId { get; set; }
    public Guid QuestionId { get; set; }
    public string? AnswerText { get; set; }
    public List<Guid> SelectedOptionIds { get; set; } = new();
}
