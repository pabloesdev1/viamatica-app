using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Exceptions;

namespace ViamaticaApp.Api.Domain.Entities;

public class User : BaseEntity
{
    public const int MaxFailedAttempts = 3;

    public string Username { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string EmailEncrypted { get; private set; } = default!;
    public string EmailHash { get; private set; } = default!;
    public string IdentificationEncrypted { get; private set; } = default!;
    public string IdentificationHash { get; private set; } = default!;
    public int RoleId { get; private set; }
    public string StatusCode { get; private set; } = default!;
    public int? CreatedById { get; private set; }
    public int? ApprovedById { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public bool IsLoggedIn { get; private set; }

    private User() { }

    public User(string username, string passwordHash, string firstName, string lastName,
        string emailEncrypted, string emailHash, string identificationEncrypted,
        string identificationHash, int roleId, int? createdById, bool requiresApproval)
    {
        Username = username;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        EmailEncrypted = emailEncrypted;
        EmailHash = emailHash;
        IdentificationEncrypted = identificationEncrypted;
        IdentificationHash = identificationHash;
        RoleId = roleId;
        CreatedById = createdById;
        StatusCode = requiresApproval ? UserStatusCodes.Pending : UserStatusCodes.Active;
    }

    public void Approve(int adminId)
    {
        if (StatusCode != UserStatusCodes.Pending)
            throw new DomainException("El usuario no está pendiente de aprobación.");
        StatusCode = UserStatusCodes.Active;
        ApprovedById = adminId; ApprovedAt = DateTime.UtcNow; Touch();
    }

    public void RegisterLoginSuccess()
    {
        if (StatusCode != UserStatusCodes.Active)
            throw new DomainException("El usuario no está activo.");
        FailedLoginAttempts = 0; LastLoginAt = DateTime.UtcNow; IsLoggedIn = true; Touch();
    }

    public void RegisterLoginFailure()
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= MaxFailedAttempts) StatusCode = UserStatusCodes.Blocked;
        Touch();
    }

    public void Logout() { IsLoggedIn = false; Touch(); }
}