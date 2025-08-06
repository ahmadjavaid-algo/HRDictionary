namespace HRDictionaryAPI.DTOs
{
    public class TechAssignment
    {
        public Guid TechId { get; set; }
        public string Type { get; set; } // "Primary" or "Other"
    }
}
