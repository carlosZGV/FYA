using Microsoft.EntityFrameworkCore;
using IE_FYA_Blackboard.Models;

namespace IE_FYA_Blackboard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Grado> Grados { get; set; } = null!;
        public DbSet<Seccion> Secciones { get; set; } = null!;
        public DbSet<Aula> Aulas { get; set; } = null!;
        public DbSet<Curso> Cursos { get; set; } = null!;
        public DbSet<Docente> Docentes { get; set; } = null!;
        public DbSet<Alumno> Alumnos { get; set; } = null!;
        public DbSet<AsignacionDocente> AsignacionesDocente { get; set; } = null!;
        public DbSet<Horario> Horarios { get; set; } = null!;
        public DbSet<Evaluacion> Evaluaciones { get; set; }
        public DbSet<Notas> Notas { get; set; } = null!;
        public DbSet<Asistencia> Asistencias { get; set; } = null!;
        public DbSet<AnotacionConducta> AnotacionesConducta { get; set; }
        public DbSet<TurnoLimpieza> TurnosLimpieza { get; set; }
        public DbSet<TurnoLimpiezaDetalle> TurnosLimpiezaDetalle { get; set; }
        public DbSet<Comunicado> Comunicados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
