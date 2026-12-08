using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Exceptions;

namespace ViamaticaApp.Api.Domain.Entities;

public class CashSession : BaseEntity
{
    public int CashId { get; private set; }
    public int UserId { get; private set; }
    public DateTime OpenedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; private set; }

    private CashSession() { }
    public CashSession(int cashId, int userId) { CashId = cashId; UserId = userId; }

    public void Close()
    {
        if (ClosedAt is not null) {
            throw new DomainException("La sesión ya está cerrada.");
        }
        ClosedAt = DateTime.UtcNow;
        Touch();
    }
}