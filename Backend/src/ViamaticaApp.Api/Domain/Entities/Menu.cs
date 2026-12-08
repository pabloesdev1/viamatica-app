using ViamaticaApp.Api.Domain.Common;

namespace ViamaticaApp.Api.Domain.Entities;



public class Menu : BaseEntity
{
    public string Name { get; set; } = default!;
    public string Route { get; set; } = default!;
    public string? Icon { get; set; }
    public int Order { get; set; }
}