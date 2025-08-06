namespace HRDictionaryAPI.DTOs
{
    public class InterviewCreateRequest
    {
        public DateTime ScheduledOn { get; set; }
        public Guid ScheduledById { get; set; } // FK to ApplicationUsers
        public string? Interviewers { get; set; }
        public string? Feedback { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
