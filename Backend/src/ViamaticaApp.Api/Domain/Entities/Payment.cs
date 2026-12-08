

using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Exceptions;

namespace ViamaticaApp.Api.Domain.Entities;

public class Payment : BaseEntity
{
    public int ContractId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime PaymentDate { get; private set; } = DateTime.UtcNow;
    public int CashierId { get; private set; }

    private Payment() { }

    public Payment(int contractId, decimal amount, int cashierId)
    {
        if (amount <= 0) {
            throw new DomainException("El monto debe ser mayor a cero.");
        }
        ContractId = contractId;
        Amount = amount;
        CashierId = cashierId;
    }
}