namespace HRDictionaryAPI.DTOs
{
    public class OpenPositionDto
    {
        public Guid PositionId { get; set; }
        public string ExperienceRequired { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<string> Technologies { get; set; } = new();
        public List<Guid> TechIds { get; set; } = new();

        public Guid? AssignedTo { get; set; }            // ✅ Added
        public string? AssignedToName { get; set; }      // ✅ Optional display
    }

    public class OpenPositionCreateRequest
    {
        public string ExperienceRequired { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<Guid> TechIds { get; set; } = new();
        public Guid CreatedBy { get; set; }

        public Guid? AssignedTo { get; set; }             // ✅ Added
    }

    public class OpenPositionUpdateRequest : OpenPositionCreateRequest
    {
    }

}
