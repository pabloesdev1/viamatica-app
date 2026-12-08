using ViamaticaApp.Api.Domain.Common;

namespace ViamaticaApp.Api.Domain.Entities;


public class Device : BaseEntity
{
    public string Name { get; set; } = default!;
    public int ServiceId { get; set; }
}