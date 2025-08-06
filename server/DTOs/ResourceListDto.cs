namespace HRDictionaryAPI.DTOs
{
    public class ResourceListDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal ExperienceYears { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Resume file path
        public string? ResumePath { get; set; }

        public int InterviewCount { get; set; } // ✅ Newly added
        public List<Guid> QuestionnaireIds { get; set; } = new(); // ✅ Add this

        public List<TechnologyDto> TechnologyStacks { get; set; } = new();
    }
}
