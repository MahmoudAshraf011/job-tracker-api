using System.Security.Claims;
using JobTracker.Api.Data;
using JobTracker.Api.Dtos;
using JobTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTracker.Api.Controllers;

/// <summary>
/// CRUD over the signed-in user's job applications. Every query is filtered by
/// the user id inside the token, so one account never sees another's rows.
/// </summary>
[ApiController]
[Authorize]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    private readonly AppDbContext _db;

    public JobsController(AppDbContext db)
    {
        _db = db;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>All applications of the signed-in user, newest application date first.</summary>
    [HttpGet]
    public async Task<ActionResult<List<JobResponse>>> GetAll([FromQuery] string? status, [FromQuery] string? search)
    {
        var query = _db.JobApplications
            .Where(j => j.UserId == CurrentUserId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(j => j.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(j =>
                EF.Functions.Like(j.Company, $"%{search}%") ||
                EF.Functions.Like(j.Position, $"%{search}%"));
        }

        var jobs = await query
            .OrderByDescending(j => j.AppliedOn)
            .ThenByDescending(j => j.Id)
            .ToListAsync();

        return Ok(jobs.Select(JobResponse.From).ToList());
    }

    /// <summary>One application by id. 404 when it does not exist or belongs to another user.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<JobResponse>> GetById(int id)
    {
        var job = await _db.JobApplications
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == CurrentUserId);

        if (job is null)
        {
            return NotFound(new { message = $"No job application with id {id}." });
        }

        return Ok(JobResponse.From(job));
    }

    /// <summary>Adds an application.</summary>
    [HttpPost]
    public async Task<ActionResult<JobResponse>> Create(JobRequest request)
    {
        if (!JobStatuses.IsValid(request.Status))
        {
            return BadRequest(new { message = $"Status must be one of: {string.Join(", ", JobStatuses.All)}." });
        }

        var job = new JobApplication
        {
            UserId = CurrentUserId,
            Company = request.Company.Trim(),
            Position = request.Position.Trim(),
            Status = request.Status,
            AppliedOn = request.AppliedOn == default ? DateOnly.FromDateTime(DateTime.UtcNow) : request.AppliedOn,
            Notes = request.Notes
        };

        _db.JobApplications.Add(job);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = job.Id }, JobResponse.From(job));
    }

    /// <summary>Replaces an application.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, JobRequest request)
    {
        if (!JobStatuses.IsValid(request.Status))
        {
            return BadRequest(new { message = $"Status must be one of: {string.Join(", ", JobStatuses.All)}." });
        }

        var job = await _db.JobApplications
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == CurrentUserId);

        if (job is null)
        {
            return NotFound(new { message = $"No job application with id {id}." });
        }

        job.Company = request.Company.Trim();
        job.Position = request.Position.Trim();
        job.Status = request.Status;
        job.AppliedOn = request.AppliedOn == default ? job.AppliedOn : request.AppliedOn;
        job.Notes = request.Notes;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Deletes an application.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var job = await _db.JobApplications
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == CurrentUserId);

        if (job is null)
        {
            return NotFound(new { message = $"No job application with id {id}." });
        }

        _db.JobApplications.Remove(job);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
