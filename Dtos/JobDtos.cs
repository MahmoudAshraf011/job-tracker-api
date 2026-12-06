using System.ComponentModel.DataAnnotations;
using JobTracker.Api.Models;

namespace JobTracker.Api.Dtos;

/// <summary>What the client sends to create or update an application.</summary>
public class JobRequest
{
    [Required, MaxLength(120)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string Position { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Status { get; set; } = JobStatuses.Applied;

    public DateOnly AppliedOn { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }
}

/// <summary>What the API returns for one application.</summary>
public class JobResponse
{
    public int Id { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly AppliedOn { get; set; }
    public string? Notes { get; set; }

    public static JobResponse From(JobApplication job) => new()
    {
        Id = job.Id,
        Company = job.Company,
        Position = job.Position,
        Status = job.Status,
        AppliedOn = job.AppliedOn,
        Notes = job.Notes
    };
}
