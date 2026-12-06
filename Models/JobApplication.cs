namespace JobTracker.Api.Models;

/// <summary>
/// One job application the user is tracking. Every row belongs to one user.
/// </summary>
public class JobApplication
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Status { get; set; } = JobStatuses.Applied;
    public DateOnly AppliedOn { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
