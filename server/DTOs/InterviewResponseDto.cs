public class InterviewResponseDto
{
    public Guid InterviewId { get; set; }
    public string ScheduledOn { get; set; } = string.Empty;
    public string InterviewScheduledByName { get; set; } = string.Empty;
    public string Interviewers { get; set; } = string.Empty;
    public string Feedback { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
