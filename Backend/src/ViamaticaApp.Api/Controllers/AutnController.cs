// Controllers/AuthController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViamaticaApp.Api.Application.UseCases.Auth;
using ViamaticaApp.Api.Controllers.Contracts;

namespace ViamaticaApp.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly LoginUseCase _login;
    public AuthController(LoginUseCase login) => _login = login;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await _login.ExecuteAsync(request, ct);
        return result is null
            ? Unauthorized(new { error = "Credenciales inválidas o usuario no activo" })
            : Ok(result);
    }
}