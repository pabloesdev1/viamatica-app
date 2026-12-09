using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ViamaticaApp.Api.Domain.Common;
using ViamaticaApp.Api.Domain.Entities;
using ViamaticaApp.Api.Application.Interfaces;

namespace ViamaticaApp.Api.Infrastructure.Data;

public class ViamaticaDbContext : DbContext, IApplicationDbContext
{
    private const string NotDeleted = "[IsDeleted] = 0";

    public ViamaticaDbContext(DbContextOptions<ViamaticaDbContext> options) : base(options) { }

    // Seguridad
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserStatus> UserStatuses => Set<UserStatus>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<RoleMenu> RoleMenus => Set<RoleMenu>();

    // Cajas y turnos
    public DbSet<Cash> Cashes => Set<Cash>();
    public DbSet<UserCash> UserCashes => Set<UserCash>();
    public DbSet<CashSession> CashSessions => Set<CashSession>();
    public DbSet<AttentionType> AttentionTypes => Set<AttentionType>();
    public DbSet<AttentionStatus> AttentionStatuses => Set<AttentionStatus>();
    public DbSet<Turn> Turns => Set<Turn>();
    public DbSet<Attention> Attentions => Set<Attention>();

    // Negocio
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<ContractStatus> ContractStatuses => Set<ContractStatus>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // ---------- Catálogos ----------
        b.Entity<Role>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        b.Entity<UserStatus>(e =>
        {
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasMaxLength(3);
            e.Property(x => x.Description).HasMaxLength(50).IsRequired();
        });

        b.Entity<ContractStatus>(e =>
        {
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasMaxLength(3);
            e.Property(x => x.Description).HasMaxLength(50).IsRequired();
        });

        b.Entity<AttentionType>(e =>
        {
            e.HasKey(x => x.Code);
            e.Property(x => x.Code).HasMaxLength(2);       // prefijo del turno: AC, PS
            e.Property(x => x.Description).HasMaxLength(100).IsRequired();
        });

        b.Entity<AttentionStatus>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Description).HasMaxLength(30).IsRequired();
        });

        b.Entity<PaymentMethod>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Description).HasMaxLength(50).IsRequired();
        });

        // ---------- Usuarios ----------
        b.Entity<User>(e =>
        {
            e.Property(x => x.Username).HasMaxLength(20).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(100).IsRequired();
            e.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            e.Property(x => x.EmailEncrypted).HasMaxLength(500).IsRequired();
            e.Property(x => x.EmailHash).HasMaxLength(64).IsRequired();
            e.Property(x => x.IdentificationEncrypted).HasMaxLength(500).IsRequired();
            e.Property(x => x.IdentificationHash).HasMaxLength(64).IsRequired();
            e.Property(x => x.StatusCode).HasMaxLength(3).IsRequired();

            // Unicidad (solo entre registros no eliminados)
            e.HasIndex(x => x.Username).IsUnique().HasFilter(NotDeleted);
            e.HasIndex(x => x.EmailHash).IsUnique().HasFilter(NotDeleted);
            e.HasIndex(x => x.IdentificationHash).IsUnique().HasFilter(NotDeleted);

            e.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId);
            e.HasOne<UserStatus>().WithMany().HasForeignKey(x => x.StatusCode);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedById);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.ApprovedById);
        });

        b.Entity<Menu>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.Property(x => x.Route).HasMaxLength(100).IsRequired();
            e.Property(x => x.Icon).HasMaxLength(50);
        });

        b.Entity<RoleMenu>(e =>
        {
            e.HasKey(x => new { x.RoleId, x.MenuId });
            e.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId);
            e.HasOne<Menu>().WithMany().HasForeignKey(x => x.MenuId);
        });

        // ---------- Cajas y turnos ----------
        b.Entity<Cash>(e =>
        {
            e.Property(x => x.Description).HasMaxLength(50).IsRequired();
        });

        b.Entity<UserCash>(e =>
        {
            e.HasKey(x => new { x.UserId, x.CashId });
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
            e.HasOne<Cash>().WithMany().HasForeignKey(x => x.CashId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.AssignedById);
        });

        b.Entity<CashSession>(e =>
        {
            // Solo una sesión abierta por caja: dos cajeros no operan a la vez
            e.HasIndex(x => x.CashId).IsUnique().HasFilter("[ClosedAt] IS NULL");
            e.HasOne<Cash>().WithMany().HasForeignKey(x => x.CashId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        });

        b.Entity<Turn>(e =>
        {
            e.Property(x => x.Code).HasMaxLength(6).IsRequired();
            e.Property(x => x.AttentionTypeCode).HasMaxLength(2).IsRequired();

            // Un código no se repite el mismo día (AC0001 solo una vez por día)
            e.HasIndex(x => new { x.Date, x.Code }).IsUnique().HasFilter(NotDeleted);

            e.HasOne<AttentionType>().WithMany().HasForeignKey(x => x.AttentionTypeCode);
            e.HasOne<Cash>().WithMany().HasForeignKey(x => x.CashId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.AssignedById);
        });

        b.Entity<Attention>(e =>
        {
            // Un turno tiene una sola atención
            e.HasIndex(x => x.TurnId).IsUnique().HasFilter(NotDeleted);

            e.HasOne<Turn>().WithMany().HasForeignKey(x => x.TurnId);
            e.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId);
            e.HasOne<AttentionStatus>().WithMany().HasForeignKey(x => x.StatusId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CashierId);
        });

        // ---------- Clientes y contratos ----------
        b.Entity<Client>(e =>
        {
            e.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            e.Property(x => x.Identification).HasMaxLength(13).IsRequired();
            e.Property(x => x.Email).HasMaxLength(120).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(13).IsRequired();
            e.Property(x => x.Address).HasMaxLength(100).IsRequired();
            e.Property(x => x.AddressReference).HasMaxLength(100).IsRequired();

            e.HasIndex(x => x.Identification).IsUnique().HasFilter(NotDeleted);
        });

        b.Entity<Service>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(150).IsRequired();
            e.Property(x => x.Price).HasPrecision(10, 2);
        });

        b.Entity<Device>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasOne<Service>().WithMany().HasForeignKey(x => x.ServiceId);
        });

        b.Entity<Contract>(e =>
        {
            e.Property(x => x.StatusCode).HasMaxLength(3).IsRequired();
            e.HasIndex(x => x.ClientId);

            e.HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId);
            e.HasOne<Service>().WithMany().HasForeignKey(x => x.ServiceId);
            e.HasOne<ContractStatus>().WithMany().HasForeignKey(x => x.StatusCode);
            e.HasOne<PaymentMethod>().WithMany().HasForeignKey(x => x.PaymentMethodId);
            e.HasOne<Contract>().WithMany().HasForeignKey(x => x.PreviousContractId);
        });

        b.Entity<Payment>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.HasOne<Contract>().WithMany().HasForeignKey(x => x.ContractId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CashierId);
        });

        Seed(b);

        // ---------- Reglas globales (al final, cuando ya están todas las entidades) ----------

        // Borrado lógico: las consultas normales ocultan los registros con IsDeleted = true
        foreach (var entityType in b.Model.GetEntityTypes()
                     .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType)))
        {
            var p = Expression.Parameter(entityType.ClrType, "e");
            var isDeleted = Expression.Property(p, nameof(BaseEntity.IsDeleted));
            entityType.SetQueryFilter(
                Expression.Lambda(Expression.Equal(isDeleted, Expression.Constant(false)), p));
        }

        foreach (var fk in b.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }

    private static void Seed(ModelBuilder b)
    {
        b.Entity<Role>().HasData(
            new Role { Id = 1, Name = RoleNames.Admin },
            new Role { Id = 2, Name = RoleNames.Manager },
            new Role { Id = 3, Name = RoleNames.Cashier });

        b.Entity<UserStatus>().HasData(
            new UserStatus { Code = UserStatusCodes.Active, Description = "Activo" },
            new UserStatus { Code = UserStatusCodes.Pending, Description = "Pendiente de aprobación" },
            new UserStatus { Code = UserStatusCodes.Blocked, Description = "Bloqueado" },
            new UserStatus { Code = UserStatusCodes.Inactive, Description = "Inactivo" });

        b.Entity<ContractStatus>().HasData(
            new ContractStatus { Code = ContractStatusCodes.Active, Description = "Contrato vigente" },
            new ContractStatus { Code = ContractStatusCodes.Replaced, Description = "Contrato sustituido" },
            new ContractStatus { Code = ContractStatusCodes.Renewal, Description = "Contrato en renovación" },
            new ContractStatus { Code = ContractStatusCodes.Cancelled, Description = "Contrato cancelado" });

        b.Entity<AttentionType>().HasData(
            new AttentionType { Code = "AC", Description = "Atención al cliente" },
            new AttentionType { Code = "PS", Description = "Pago de servicio" });

        b.Entity<AttentionStatus>().HasData(
            new AttentionStatus { Id = AttentionStatusIds.Pending, Description = "Pendiente" },
            new AttentionStatus { Id = AttentionStatusIds.Attended, Description = "Atendido" });

        b.Entity<PaymentMethod>().HasData(
            new PaymentMethod { Id = 1, Description = "Efectivo" },
            new PaymentMethod { Id = 2, Description = "Tarjeta" },
            new PaymentMethod { Id = 3, Description = "Transferencia" });
    }
}