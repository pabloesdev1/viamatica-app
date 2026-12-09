using Microsoft.EntityFrameworkCore;
using ViamaticaApp.Api.Domain.Entities;

namespace ViamaticaApp.Api.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Role> Roles { get; }
    DbSet<UserStatus> UserStatuses { get; }
    DbSet<User> Users { get; }
    DbSet<Menu> Menus { get; }
    DbSet<RoleMenu> RoleMenus { get; }
    DbSet<Cash> Cashes { get; }
    DbSet<UserCash> UserCashes { get; }
    DbSet<CashSession> CashSessions { get; }
    DbSet<AttentionType> AttentionTypes { get; }
    DbSet<AttentionStatus> AttentionStatuses { get; }
    DbSet<Turn> Turns { get; }
    DbSet<Attention> Attentions { get; }
    DbSet<Client> Clients { get; }
    DbSet<Service> Services { get; }
    DbSet<Device> Devices { get; }
    DbSet<ContractStatus> ContractStatuses { get; }
    DbSet<PaymentMethod> PaymentMethods { get; }
    DbSet<Contract> Contracts { get; }
    DbSet<Payment> Payments { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
