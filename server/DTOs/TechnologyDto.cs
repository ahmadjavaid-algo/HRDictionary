namespace HRDictionaryAPI.DTOs
{
    public class TechnologyDto
    {
        public Guid TechId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; } // "Primary" or "Other"
    }
}
