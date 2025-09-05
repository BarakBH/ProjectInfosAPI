using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectInfos.Api.Data;
using ProjectInfos.Api.Dtos;

namespace ProjectInfos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProjectsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectDto>>> GetMyProjects()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

        var userId = int.Parse(userIdStr);

        var list = await _db.Projects
            .Where(p => p.UserId == userId)
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Score = p.Score,
                DurationInDays = p.DurationInDays,
                BugsCount = p.BugsCount,
                MadeDadeline = p.MadeDadeline
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("/info")]  // absolute path to match the mock
    public async Task<ActionResult<IEnumerable<ProjectDto>>> Info()
    {

        var list = await _db.Projects
            .Where(p => p.UserId == 1) // mock returned a single user’s projects
            .Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Score = p.Score,
                DurationInDays = p.DurationInDays,
                BugsCount = p.BugsCount,
                MadeDadeline = p.MadeDadeline
            })
            .ToListAsync();

        return Ok(list);
    }

}
