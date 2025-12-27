using AppRestFull.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppRestFull.Infrastructure.Data;

public  class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSet para la tabla Person
    public DbSet<Person> Persons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración de la entidad Person
        modelBuilder.Entity<Person>(entity =>
        {
            // Mapear a la tabla existente en SQL Server
            entity.ToTable("Person");

            // Configurar clave primaria
            entity.HasKey(e => e.Id);

            // Configurar Id como identidad autoincremental
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn();

            // Configurar propiedades
            entity.Property(e => e.NombreCompleto)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("NombreCompleto");

            entity.Property(e => e.Direccion)
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnName("Direccion");

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Email");

            entity.Property(e => e.FechaNacimiento)
                .IsRequired()
                .HasColumnType("date")
                .HasColumnName("FechaNacimiento");
        });
    }
}
