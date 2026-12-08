namespace ViamaticaApp.Api.Domain.Entities;

public class UserCash
{
    public int UserId { get; set; }
    public int CashId { get; set; }
    public int AssignedById { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}