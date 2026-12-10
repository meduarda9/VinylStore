using Microsoft.EntityFrameworkCore;
using VinylStore.Domain.Entities;

namespace VinylStore.Infrastructure.Data;

public class VinylStoreDbContext(DbContextOptions<VinylStoreDbContext> options) : DbContext(options)
{
    public DbSet<GeneroMusical> GenerosMusicais => Set<GeneroMusical>();
    public DbSet<Disco> Discos => Set<Disco>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GeneroMusical>(entity =>
        {
            entity.ToTable("GenerosMusicais");
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Nome).HasMaxLength(80).IsRequired();
            entity.Property(g => g.Descricao).HasMaxLength(250).IsRequired();
            entity.Property(g => g.DataCadastro).IsRequired();
        });

        modelBuilder.Entity<Disco>(entity =>
        {
            entity.ToTable("Discos");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Titulo).HasMaxLength(120).IsRequired();
            entity.Property(d => d.Artista).HasMaxLength(100).IsRequired();
            entity.Property(d => d.Preco).HasPrecision(10, 2);
            entity.HasOne(d => d.GeneroMusical)
                .WithMany(g => g.Discos)
                .HasForeignKey(d => d.GeneroMusicalId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
