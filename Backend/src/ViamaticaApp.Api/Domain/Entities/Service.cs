using ViamaticaApp.Api.Domain.Common;

namespace ViamaticaApp.Api.Domain.Entities;

public class Service : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int SpeedMbps { get; set; }
    public decimal Price { get; set; }
}