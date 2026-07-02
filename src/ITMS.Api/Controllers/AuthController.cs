// ITMS.Api/Controllers/AuthController.cs
using ITMS.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ITMS.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController(TokenService tokens) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        // TEMPORARY: replace with AD validation in Phase 3.
        if (req is { Username: "admin", Password: "admin" })
            return Ok(new { token = tokens.CreateToken("1", "admin", ["Admin"]) });
        return Unauthorized();
    }

    [HttpGet("me")]
    [Authorize(Policy = "Technician")]
    public IActionResult Me() => Ok(new { user = User.Identity?.Name });
}

public record LoginRequest(string Username, string Password);