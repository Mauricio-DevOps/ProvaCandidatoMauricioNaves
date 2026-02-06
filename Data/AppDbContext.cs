using Microsoft.EntityFrameworkCore;
using PortalNoticias.Models;

namespace PortalNoticias.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Noticia> Noticias => Set<Noticia>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<NoticiaTag> NoticiasTags => Set<NoticiaTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure the NoticiaTag join table.
        modelBuilder.Entity<NoticiaTag>()
            .HasOne(nt => nt.Noticia)
            .WithMany(n => n.NoticiasTags)
            .HasForeignKey(nt => nt.NoticiaId);

        modelBuilder.Entity<NoticiaTag>()
            .HasOne(nt => nt.Tag)
            .WithMany(t => t.NoticiasTags)
            .HasForeignKey(nt => nt.TagId);

        // Ensure NoticiaId + TagId pairs remain unique.
        modelBuilder.Entity<NoticiaTag>()
            .HasIndex(nt => new { nt.NoticiaId, nt.TagId })
            .IsUnique();
    }
}
