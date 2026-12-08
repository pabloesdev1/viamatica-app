using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Exceptions;

namespace ViamaticaApp.Api.Domain.Entities;

public class Turn : BaseEntity
{
    public string Code { get; private set; } = default!;
    public int Sequence { get; private set; }
    public DateOnly Date { get; private set; }
    public string AttentionTypeCode { get; private set; } = default!;
    public int CashId { get; private set; }
    public int AssignedById { get; private set; }

    private Turn() { }

    public Turn(DateOnly date, string attentionTypeCode, int sequence, int cashId, int assignedById)
    {
        if (attentionTypeCode is not { Length: 2 } || !attentionTypeCode.All(c => c is >= 'A' and <= 'Z'))
            throw new DomainException("El tipo de atención debe ser de 2 letras mayúsculas.");
        
        if (sequence is < 1 or > 9999)
            throw new DomainException("La secuencia debe estar entre 1 y 9999.");

        Date = date; AttentionTypeCode = attentionTypeCode;
        Sequence = sequence;
        CashId = cashId;
        AssignedById = assignedById;
        Code = $"{attentionTypeCode}{sequence:D4}";    // AC0001
    }
}