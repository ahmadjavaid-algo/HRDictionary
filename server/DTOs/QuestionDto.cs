public class QuestionDto
{
    public Guid QuestionId { get; set; }
    public Guid QuestionnaireId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Boolean, Checkbox, FormInput
    public int Order { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public List<QuestionOptionDto> Options { get; set; } = new(); // Optional, based on type
}
