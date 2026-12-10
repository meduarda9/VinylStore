using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using VinylStore.Infrastructure.Data;

#nullable disable

namespace VinylStore.Infrastructure.Migrations;

[DbContext(typeof(VinylStoreDbContext))]
partial class VinylStoreDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("VinylStore.Domain.Entities.GeneroMusical", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
            b.Property<DateTime>("DataCadastro").HasColumnType("timestamp with time zone");
            b.Property<string>("Descricao").IsRequired().HasMaxLength(250).HasColumnType("character varying(250)");
            b.Property<string>("Nome").IsRequired().HasMaxLength(80).HasColumnType("character varying(80)");
            b.HasKey("Id");
            b.ToTable("GenerosMusicais");
        });

        modelBuilder.Entity("VinylStore.Domain.Entities.Disco", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd()
                .HasColumnType("integer")
                .HasAnnotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
            b.Property<string>("Artista").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.Property<int>("GeneroMusicalId").HasColumnType("integer");
            b.Property<decimal>("Preco").HasPrecision(10, 2).HasColumnType("numeric(10,2)");
            b.Property<int>("QuantidadeEstoque").HasColumnType("integer");
            b.Property<string>("Titulo").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
            b.HasKey("Id");
            b.HasIndex("GeneroMusicalId");
            b.ToTable("Discos");
        });

        modelBuilder.Entity("VinylStore.Domain.Entities.Disco", b =>
        {
            b.HasOne("VinylStore.Domain.Entities.GeneroMusical", "GeneroMusical")
                .WithMany("Discos").HasForeignKey("GeneroMusicalId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("GeneroMusical");
        });

        modelBuilder.Entity("VinylStore.Domain.Entities.GeneroMusical", b =>
        {
            b.Navigation("Discos");
        });
    }
}
