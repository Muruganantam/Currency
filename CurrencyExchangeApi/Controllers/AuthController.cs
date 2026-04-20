using Microsoft.AspNetCore.Mvc;
using CurrencyExchangeApi.Services;

namespace CurrencyExchangeApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // handle bad body
        if (request == null)
            return BadRequest("Invalid body");

        var username = request.Username?.Trim();
        var password = request.Password?.Trim();

        if (username == "admin" && password == "1234")
        {
            var token = _tokenService.GenerateToken(username);
            return Ok(new { token });
        }

        return Unauthorized("Invalid username or password");
    }
}