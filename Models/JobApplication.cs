namespace JobTracker.Api.Models;

/// <summary>
/// One job application the user is tracking.
/// </summary>
public class JobApplication
{
    public int Id { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Status { get; set; } = "Applied";
    public DateOnly AppliedOn { get; set; }
    public string? Notes { get; set; }
}
