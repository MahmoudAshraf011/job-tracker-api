using JobTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace JobTracker.Api.Controllers;

[ApiController]
[Route("api/jobs")]
public class JobsController : ControllerBase
{
    // Temporary in-memory data. The next step moves this into a real database.
    private static readonly List<JobApplication> Jobs = new()
    {
        new JobApplication
        {
            Id = 1,
            Company = "Nile Software",
            Position = "Junior .NET Developer",
            Status = "Applied",
            AppliedOn = new DateOnly(2026, 12, 2),
            Notes = "Sent CV through the company website."
        },
        new JobApplication
        {
            Id = 2,
            Company = "Delta Systems",
            Position = "Backend Developer (.NET)",
            Status = "Interview",
            AppliedOn = new DateOnly(2026, 11, 28),
            Notes = "Technical interview scheduled."
        },
        new JobApplication
        {
            Id = 3,
            Company = "Cairo Tech",
            Position = "Software Engineer",
            Status = "Rejected",
            AppliedOn = new DateOnly(2026, 11, 20),
            Notes = "Rejected after the screening call."
        }
    };

    /// <summary>Returns every job application.</summary>
    [HttpGet]
    public ActionResult<List<JobApplication>> GetAll()
    {
        return Ok(Jobs);
    }

    /// <summary>Returns one job application by its id.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<JobApplication> GetById(int id)
    {
        var job = Jobs.FirstOrDefault(j => j.Id == id);

        if (job is null)
        {
            return NotFound(new { message = $"No job application with id {id}." });
        }

        return Ok(job);
    }
}
