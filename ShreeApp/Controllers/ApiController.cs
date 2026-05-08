using Microsoft.AspNetCore.Mvc;

namespace ShreeApp.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    [HttpGet("message")]
    public IActionResult GetMessage()
    {
        return Ok(new { message = "Hello from .NET API" });
    }

    [HttpGet("time")]
    public IActionResult GetTime()
    {
        return Ok(new { time = DateTimeOffset.Now });
    }

    [HttpGet("health")]
    public IActionResult GetHealth()
    {
        return Ok(new { status = "running" });
    }
}