using ViamaticaApp.Api.Domain.Common;

namespace ViamaticaApp.Api.Domain.Entities;

public class Cash : BaseEntity
{
    public string Description { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}