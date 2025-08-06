public class QuestionnaireDto
{
    public Guid QuestionnaireId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public int QuestionCount { get; set; } // Optional: For summary view
}
