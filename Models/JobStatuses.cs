namespace JobTracker.Api.Models;

/// <summary>
/// The four statuses an application can have. Kept as plain strings so the
/// database column stays readable.
/// </summary>
public static class JobStatuses
{
    public const string Applied = "Applied";
    public const string Interview = "Interview";
    public const string Offer = "Offer";
    public const string Rejected = "Rejected";

    public static readonly string[] All = { Applied, Interview, Offer, Rejected };

    public static bool IsValid(string? status) =>
        !string.IsNullOrWhiteSpace(status) && All.Contains(status);
}
