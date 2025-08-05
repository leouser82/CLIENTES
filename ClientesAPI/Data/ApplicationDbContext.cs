using Microsoft.EntityFrameworkCore;
using ClientesAPI.Models;

namespace ClientesAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración adicional para Cliente
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasIndex(e => e.DNI).IsUnique();
                entity.Property(e => e.FechaCreacion).HasDefaultValueSql("GETDATE()");
            });

            // Datos de prueba (seed data) - usar fechas estáticas
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente 
                { 
                    Id = 1, 
                    Nombre = "Juan", 
                    Apellido = "Pérez", 
                    DNI = "12345678", 
                    Email = "juan.perez@email.com",
                    Telefono = "1123456789",
                    Direccion = "Av. Corrientes 1234, CABA",
                    FechaCreacion = new DateTime(2025, 1, 1, 9, 0, 0),
                    Activo = true
                },
                new Cliente 
                { 
                    Id = 2, 
                    Nombre = "María", 
                    Apellido = "González", 
                    DNI = "87654321", 
                    Email = "maria.gonzalez@email.com",
                    Telefono = "1187654321",
                    Direccion = "Av. Santa Fe 5678, CABA",
                    FechaCreacion = new DateTime(2025, 1, 1, 9, 30, 0),
                    Activo = true
                }
            );
        }
    }
} 