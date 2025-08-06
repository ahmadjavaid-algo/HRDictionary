namespace HRDictionaryAPI.DTOs
{
    public class InterviewDto
    {
        public Guid InterviewId { get; set; }
        public Guid ResourceId { get; set; }
        public DateTime ScheduledOn { get; set; }
        public Guid ScheduledById { get; set; }
        public string ScheduledByName { get; set; } = string.Empty; // populated from JOIN
        public string? Interviewers { get; set; }
        public string? Feedback { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
