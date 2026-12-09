using Microsoft.EntityFrameworkCore;
using ViamaticaApp.Api.Application.Interfaces;
using ViamaticaApp.Api.Domain.Entities;

namespace ViamaticaApp.Api.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ViamaticaDbContext>();
        var enc = scope.ServiceProvider.GetRequiredService<IEncryptionService>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.MigrateAsync();

        if (await db.Users.IgnoreQueryFilters().AnyAsync(u => u.Username == "admin1234")) return;

        db.Users.Add(new User(
            username: "admin1234",
            passwordHash: hasher.Hash("Admin1234"),
            firstName: "Administrador", lastName: "Sistema",
            emailEncrypted: enc.Encrypt("admin@test.com"), emailHash: enc.Hash("admin@test.com"),
            identificationEncrypted: enc.Encrypt("0999999999"), identificationHash: enc.Hash("0999999999"),
            roleId: 1, createdById: null, requiresApproval: false));

        await db.SaveChangesAsync();
    }
}