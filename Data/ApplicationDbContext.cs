using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CineMVC.Models;
using CineMVC.Models.Enums;

namespace CineMVC.Data
{
    // Heredamos de IdentityDbContext<ApplicationUser> para integrar nuestras tablas de negocio
    // junto con las tablas de usuarios, roles y permisos de ASP.NET Identity
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // Constructor que recibe las opciones de configuración (como la cadena de conexión) y las pasa a la clase base
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Definimos los DbSet, que representan cada una de nuestras tablas en la base de datos SQL Server
        public DbSet<Persona> Personas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Pelicula> Peliculas { get; set; }
        public DbSet<Sala> Salas { get; set; }
        public DbSet<Funcion> Funciones { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Entrada> Entradas { get; set; }

        // Configuramos las reglas del modelo, tipos de datos, relaciones e índices mediante Fluent API
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Llamamos al método base primero para que Identity configure sus propias tablas y llaves
            base.OnModelCreating(builder);

            // Precisión decimal
            // Definimos 18 dígitos en total y 2 decimales para los campos monetarios, evitando problemas de redondeo
            builder.Entity<Venta>()
                .Property(v => v.MontoTotal)
                .HasColumnType("decimal(18,2)");

            // Guardamos el enum Estado como texto (string) en lugar de número entero para mayor legibilidad en la BD
            builder.Entity<Venta>()
                .Property(v => v.Estado)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Entity<Entrada>()
                .Property(e => e.Precio)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Funcion>()
                .Property(f => f.PrecioBase)
                .HasColumnType("decimal(18,2)");

            // Relaciones uno a muchos
            // Una Venta tiene muchas Entradas: si se elimina la venta, se borran sus entradas asociadas (Cascade)
            builder.Entity<Entrada>()
                .HasOne(e => e.Venta)
                .WithMany(v => v.Entradas)
                .HasForeignKey(e => e.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Una Función tiene muchas Entradas: usamos Restrict para evitar borrar una función que ya tiene entradas vendidas
            builder.Entity<Entrada>()
                .HasOne(e => e.Funcion)
                .WithMany(f => f.Entradas)
                .HasForeignKey(e => e.FuncionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Un Cliente tiene muchas Ventas: usamos Restrict para proteger el historial de ventas si intentan borrar un cliente
            builder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Un Empleado registra muchas Ventas: usamos Restrict para no perder el registro de quién hizo la venta
            builder.Entity<Venta>()
                .HasOne(v => v.Empleado)
                .WithMany(e => e.VentasRegistradas)
                .HasForeignKey(v => v.EmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Una Película tiene muchas Funciones: Restrict impide eliminar una película si tiene funciones programadas o históricas
            builder.Entity<Funcion>()
                .HasOne(f => f.Pelicula)
                .WithMany(p => p.Funciones)
                .HasForeignKey(f => f.PeliculaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Una Sala tiene muchas Funciones: Restrict protege la integridad referencial evitando borrar salas en uso
            builder.Entity<Funcion>()
                .HasOne(f => f.Sala)
                .WithMany(s => s.Funciones)
                .HasForeignKey(f => f.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relaciones uno a uno
            // Vinculamos Cliente con los datos base de Persona sin borrado en cascada
            builder.Entity<Cliente>()
                .HasOne(c => c.Persona)
                .WithOne()
                .HasForeignKey<Cliente>(c => c.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Vinculamos Empleado con los datos base de Persona sin borrado en cascada
            builder.Entity<Empleado>()
                .HasOne(e => e.Persona)
                .WithOne()
                .HasForeignKey<Empleado>(e => e.PersonaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Empleado -> ApplicationUser
            builder.Entity<Empleado>()
                .HasOne(e => e.ApplicationUser)
                .WithOne()
                .HasForeignKey<Empleado>(e => e.ApplicationUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Índices únicos
            builder.Entity<Venta>()
                .HasIndex(v => v.CodigoConfirmacion)
                .IsUnique();

            // Índice Único Compuesto: garantiza a nivel de base de datos que no se pueda vender el mismo asiento
            // dos veces para la misma función, evitando sobreventa y condiciones de carrera entre usuarios simultáneos
            builder.Entity<Entrada>()
                .HasIndex(e => new { e.FuncionId, e.Asiento })
                .IsUnique();
        }
    }
}
