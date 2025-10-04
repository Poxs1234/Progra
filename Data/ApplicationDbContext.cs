using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Parcial.Models;

namespace Parcial.Data
{
    // Usar IdentityDbContext sin tipo específico
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuración para Curso
            builder.Entity<Curso>(entity =>
            {
                entity.HasIndex(c => c.Codigo).IsUnique();
                entity.Property(c => c.Creditos).HasDefaultValue(1);
                entity.Property(c => c.CupoMaximo).HasDefaultValue(20);
                entity.Property(c => c.Activo).HasDefaultValue(true);
            });

            // Configuración para Matricula
            builder.Entity<Matricula>(entity =>
            {
                // Restricción: Un usuario no puede estar matriculado más de una vez en el mismo curso
                entity.HasIndex(m => new { m.CursoId, m.UsuarioId }).IsUnique();
                
                // Para SQLite usar CURRENT_TIMESTAMP en lugar de GETDATE()
                entity.Property(m => m.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(m => m.Estado).HasDefaultValue(EstadoMatricula.Pendiente);
            });
        }
    }
}