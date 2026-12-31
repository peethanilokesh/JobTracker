namespace JobTracker.Api.Domain;

public enum JobStatus { Applied, Interviewing, Offered, Rejected, Withdrawn }

public class JobApplication
{
    public int Id { get; set; }
    public required string Company { get; set; }
    public required string Position { get; set; }
    public DateOnly AppliedOn { get; set; }
    public JobStatus Status { get; set; }
}

