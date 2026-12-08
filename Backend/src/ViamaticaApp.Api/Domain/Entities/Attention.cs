using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Exceptions;

namespace ViamaticaApp.Api.Domain.Entities;

public class Attention : BaseEntity
{
    public int TurnId { get; private set; }
    public int? ClientId { get; private set; }
    public int StatusId { get; private set; } = AttentionStatusIds.Pending;
    public int CashierId { get; private set; }
    public DateTime? AttendedAt { get; private set; }

    private Attention() { }

    public Attention(int turnId, int cashierId) {
        TurnId = turnId;
        CashierId = cashierId;
    }

    public void AssignClient(int clientId) {
        ClientId = clientId;
        Touch();
    }

    public void MarkAttended()
    {
        if (StatusId == AttentionStatusIds.Attended){
            throw new DomainException("El turno ya fue atendido.");
        }
        StatusId = AttentionStatusIds.Attended;
        AttendedAt = DateTime.UtcNow;
        Touch();
    }
}