using Microsoft.EntityFrameworkCore;
using PortalNoticias.Models;
using PortalNoticias.Services;

namespace PortalNoticias.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Usuarios.AnyAsync())
        {
            db.Usuarios.Add(new Usuario
            {
                Nome = "Usuario Padrao",
                Email = "usuario@exemplo.com",
                Senha = PasswordHasher.Hash("123456")
            });

            await db.SaveChangesAsync();
        }
    }
}
