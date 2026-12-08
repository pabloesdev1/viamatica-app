using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Exceptions;

namespace ViamaticaApp.Api.Domain.Entities;

public class Contract : BaseEntity
{
    public int ClientId { get; private set; }
    public int ServiceId { get; private set; }
    public int PaymentMethodId { get; private set; }
    public string StatusCode { get; private set; } = ContractStatusCodes.Active;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int? PreviousContractId { get; private set; }

    private Contract() { }

    public Contract(int clientId, int serviceId, int paymentMethodId, DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate) {
            throw new DomainException("La fecha fin debe ser posterior al inicio.");
        }
        ClientId = clientId;
        ServiceId = serviceId;
        PaymentMethodId = paymentMethodId;
        StartDate = startDate;
        EndDate = endDate;
    }

    private bool IsOperative => StatusCode is ContractStatusCodes.Active or ContractStatusCodes.Renewal;

    // Cambio de servicio: este contrato pasa a SUS y se crea uno nuevo (REN) con la misma fecha fin
    public Contract ReplaceService(int newServiceId)
    {
        EnsureOperative();

        if (newServiceId == ServiceId) {
            throw new DomainException("El nuevo servicio es el mismo que el actual.");
        }

        StatusCode = ContractStatusCodes.Replaced;
        Touch();

        return new Contract(ClientId, newServiceId, PaymentMethodId, DateTime.UtcNow, EndDate)
        {
            StatusCode = ContractStatusCodes.Renewal,
            PreviousContractId = Id
        };
    }

    public void Cancel()
    {
        EnsureOperative();
        StatusCode = ContractStatusCodes.Cancelled;
        EndDate = DateTime.UtcNow;
        Touch();
    }

    public void ChangePaymentMethod(int paymentMethodId)
    {
        EnsureOperative();
        PaymentMethodId = paymentMethodId;
        Touch();
    }

    private void EnsureOperative()
    {
        if (!IsOperative){
            throw new DomainException("El contrato no está vigente.");
        }
    }
}
