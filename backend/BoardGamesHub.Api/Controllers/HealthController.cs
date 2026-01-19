using Microsoft.AspNetCore.Mvc;

namespace BoardGamesHub.Api.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("OK");
}

