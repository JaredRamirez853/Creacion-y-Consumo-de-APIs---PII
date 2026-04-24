using Microsoft.AspNetCore.Mvc;
using MiPrimerAPI.DTOs;
using MiPrimerAPI.Services;

namespace MiPrimerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExternalController : ControllerBase
{
    private readonly ExternalApiService _apiService;

    public ExternalController(ExternalApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<ExternalUserDto>>> GetUsers([FromQuery] int page = 1, CancellationToken cancellationToken = default)
    {
        var users = await _apiService.GetUsersAsync(page, cancellationToken);
        return Ok(users);
    }
}

