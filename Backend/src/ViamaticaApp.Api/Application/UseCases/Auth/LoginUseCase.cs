using Microsoft.EntityFrameworkCore;
using ViamaticaApp.Api.Application.Interfaces;
using ViamaticaApp.Api.Controllers.Contracts;
using ViamaticaApp.Api.Domain.Common;

namespace ViamaticaApp.Api.Application.UseCases.Auth;

public class LoginUseCase
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly ILogger<LoginUseCase> _log;

    public LoginUseCase(IApplicationDbContext db, IPasswordHasher hasher,
        ITokenService tokens, ILogger<LoginUseCase> log)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
        _log = log;
    }

    public async Task<LoginResponse?> ExecuteAsync(LoginRequest req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username, ct);

        if (user is null || user.StatusCode != UserStatusCodes.Active)
        {
            _log.LogWarning("Login rechazado: {Username} inexistente o no activo", req.Username);
            return null;
        }

        if (!_hasher.Verify(req.Password, user.PasswordHash))
        {
            user.RegisterLoginFailure();      // al 3er fallo queda bloqueado
            await _db.SaveChangesAsync(ct);
            _log.LogWarning("Login fallido de {Username} (intento {N})", user.Username, user.FailedLoginAttempts);
            return null;
        }

        user.RegisterLoginSuccess();
        await _db.SaveChangesAsync(ct);

        var role = await _db.Roles.FirstAsync(r => r.Id == user.RoleId, ct);
        var (token, expires) = _tokens.CreateToken(user, role.Name);

        _log.LogInformation("Inicio de sesión exitoso: {Username} ({Role})", user.Username, role.Name);
        return new LoginResponse(token, user.Username, role.Name, expires);
    }
}