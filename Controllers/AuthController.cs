using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectInfos.Api.Data;
using ProjectInfos.Api.Dtos;
using ProjectInfos.Api.Services;

namespace ProjectInfos.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, JwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    // --- helpers (kept local for simplicity) ---
    private static string TrimOrEmpty(string? s) => (s ?? string.Empty).Trim();
    private static bool IsAscii(string s) => s.All(c => c <= 127);
    private static string NormalizeEmail(string s) => TrimOrEmpty(s).ToLowerInvariant();
    private static string NormalizePassword(string s) => TrimOrEmpty(s);

    // Clean object response
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
    {
        // 1) Normalize
        req.Email = NormalizeEmail(req.Email);
        req.Password = NormalizePassword(req.Password);

        // 2) Extra ASCII-only rule (same idea as your client)
        if (!IsAscii(req.Email) || !IsAscii(req.Password))
        {
            ModelState.AddModelError("nonAscii", "Use English characters only.");
            return ValidationProblem(ModelState); // 400 with details
        }

        // 3) DataAnnotations (email format, min length, etc.)
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // 4) Lookup (plain text for exam simplicity)
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == req.Email && u.Password == req.Password);

        if (user == null) return Unauthorized("Invalid credentials."); // 401

        // 5) Build response
        var token = _jwt.CreateToken(user);

        var response = new LoginResponse
        {
            Token = token,
            PersonalDetails = new PersonalDetails
            {
                Name = user.Name,
                Team = user.Team,
                JoinedAt = user.JoinedAt,
                Avatar = user.Avatar
            }
        };

        return Ok(response);
    }

    // Mock-compatible array response at exact route /authenticate
    [HttpPost("/authenticate")]
    public async Task<ActionResult<IEnumerable<LoginResponse>>> Authenticate([FromBody] LoginRequest req)
    {
        // 1) Normalize
        req.Email = NormalizeEmail(req.Email);
        req.Password = NormalizePassword(req.Password);

        // 2) ASCII-only
        if (!IsAscii(req.Email) || !IsAscii(req.Password))
        {
            ModelState.AddModelError("nonAscii", "Use English characters only.");
            return ValidationProblem(ModelState);
        }

        // 3) DataAnnotations
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // 4) Lookup
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email == req.Email && u.Password == req.Password);

        if (user == null) return Unauthorized("Invalid credentials.");

        // 5) Response (array with one item)
        var token = _jwt.CreateToken(user);
        var response = new LoginResponse
        {
            Token = token,
            PersonalDetails = new PersonalDetails
            {
                Name = user.Name,
                Team = user.Team,
                JoinedAt = user.JoinedAt,
                Avatar = user.Avatar
            }
        };

        return Ok(new[] { response });
    }
}
