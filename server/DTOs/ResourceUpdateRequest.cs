using Microsoft.AspNetCore.Http;

namespace HRDictionaryAPI.DTOs
{
    public class ResourceUpdateRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal ExperienceYears { get; set; }

        // JSON string converted to list in controller
        public List<TechAssignment> Technologies { get; set; } = new();
        public List<Guid> QuestionnaireIds { get; set; } = new();
        public IFormFile? ResumeFile { get; set; } // NEW: for file uploads
        public string? ResumePath { get; set; }     // Optional updated path
    }
}
