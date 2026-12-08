using ViamaticaApp.Api.Domain.Common;

namespace ViamaticaApp.Api.Domain.Entities;

public class Client : BaseEntity
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Identification { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Address { get; set; } = default!;
    public string AddressReference { get; set; } = default!;
}