namespace JobTracker.Api.Models;

/// <summary>
/// One account. The password is never stored as text, only as a hash.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<JobApplication> JobApplications { get; set; } = new();
}
