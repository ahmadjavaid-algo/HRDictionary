using Microsoft.AspNetCore.Http;

namespace HRDictionaryAPI.DTOs
{
    public class ResourceCreateRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public decimal ExperienceYears { get; set; }

        // Bind this from a JSON string passed in multipart form
        public List<TechAssignment> Technologies { get; set; } = new();

        // NEW: For multipart form upload
        public IFormFile? ResumeFile { get; set; }

        // Populated internally after saving file
        public string? ResumePath { get; set; }
        public List<Guid> QuestionnaireIds { get; set; } = new();
    }
}
