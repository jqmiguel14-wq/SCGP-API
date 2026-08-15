
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SCGP.Domain.Entities;

namespace SCGP.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario, IdentityRole<int>, int>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) {}
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<TipoPago> TiposPago { get; set; }
        public DbSet<OrigenIngreso> OrigenesIngreso { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Usuario>(static entity =>
            {
                entity.Property(e => e.FechaRegistro)
                .IsRequired()
                .HasColumnType("date")
                .HasDefaultValueSql("CURRENT_DATE");
            });

            builder.Entity<Categoria>(static entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id) 
                .ValueGeneratedOnAdd();

                entity.Property(e => e.NombreCategoria)
                .IsRequired()
                .HasMaxLength(50);

                entity.Property(e => e.Descripcion)
                .HasMaxLength(300);

                entity.HasIndex(e => e.NombreCategoria).IsUnique();
            });

            builder.Entity<Gasto>(static entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id) 
                .ValueGeneratedOnAdd();

                entity.Property(e => e.Descripcion)
                .HasMaxLength(200);

                entity.Property(e => e.Monto)
                .IsRequired()
                .HasPrecision(18, 2);

                entity.Property(e => e.Fecha)
                .IsRequired()
                .HasColumnType("date");


                // Configuración de las relaciones (1 Usuario : N Gastos)
                entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Gastos)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

                // Configuración de las relaciones (1 Categoria : N Gastos)
                entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Gastos)
                .HasForeignKey(e => e.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

                entity.HasOne(e => e.TipoPago)
                .WithMany(t => t.Gastos)
                .HasForeignKey(e => e.TipoPagoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            });

            builder.Entity<Ingreso>(static entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

                entity.Property(e => e.Descripcion)
                .HasMaxLength(200);

                entity.Property(e => e.Monto)
                .IsRequired()
                .HasPrecision(18, 2);

                entity.Property(e => e.Fecha)
                .IsRequired()
                .HasColumnType("date");

                // Relación 1 Usuario : N Ingresos
                entity.HasOne(e => e.Usuario)
                 .WithMany(u => u.Ingresos)
                 .HasForeignKey(e => e.UsuarioId)
                 .OnDelete(DeleteBehavior.Restrict) // Seguridad financiera
                 .IsRequired();

                entity.HasOne(e => e.OrigenIngreso)
                .WithMany(o => o.Ingresos)
                .HasForeignKey(e => e.OrigenIngresoId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            });
            builder.Entity<TipoPago>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(e => e.Nombre)
                    .IsUnique();

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

            });

            builder.Entity<OrigenIngreso>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(e => e.Nombre)
                    .IsUnique();

                entity.Property(e => e.Activo)
                    .HasDefaultValue(true);

            });

        }

    }
}
