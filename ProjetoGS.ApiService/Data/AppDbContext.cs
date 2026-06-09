using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Models;

namespace ProjetoGS.ApiService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tecnologia> Tecnologias => Set<Tecnologia>();
    public DbSet<CategoriaImpacto> Categorias => Set<CategoriaImpacto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Tecnologia>()
            .HasOne(t => t.CategoriaImpacto)
            .WithMany(c => c.Tecnologias)
            .HasForeignKey(t => t.CategoriaImpactoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
