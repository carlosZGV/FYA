using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class AlumnoRepository
    {
        private readonly AppDbContext _appDbContext;

        public AlumnoRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<Alumno?> ObtenerPorUsuarioId(int usuarioId)
        {
            return await _appDbContext.Alumnos
                .Include(a => a.Usuario)
                .Include(a => a.Grado)
                .Include(a => a.Seccion)
                .FirstOrDefaultAsync(a => a.UsuarioID == usuarioId);
        }

        public async Task<List<Horario>> ObtenerHorario(int seccionId)
        {
            return await _appDbContext.Horarios
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Curso)
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Docente)
                        .ThenInclude(d => d!.Usuario)
                .Include(h => h.Aula)
                .Where(h => h.Asignacion!.SeccionID == seccionId)
                .OrderBy(h => h.DiaSemana)
                .ThenBy(h => h.HoraInicio)
                .ToListAsync();

        }
        public async Task<List<AsignacionDocente>> ObtenerCursos(int seccionId)
        {
            return await _appDbContext.AsignacionesDocente
                .Include(a => a.Curso)
                .Include(a => a.Docente)
                    .ThenInclude(d => d!.Usuario)
                .Where(a => a.SeccionID == seccionId)
                .ToListAsync();
        }
        public async Task<List<NotaAlumnoDto>> ObtenerNotasAlumno(int alumnoId)
        {
            return await _appDbContext.Notas
                .Where(n => n.AlumnoID == alumnoId)
                .OrderBy(n => n.Evaluacion!.Bimestre)
                .ThenBy(n => n.Evaluacion!.AsignacionDocente!.Curso!.Nombre)
                .Select(n => new NotaAlumnoDto
                {
                    NotaID = n.NotaID,

                    Curso = n.Evaluacion!
                        .AsignacionDocente!
                        .Curso!
                        .Nombre,

                    Bimestre = n.Evaluacion!.Bimestre,

                    NotaEvaluacion = n.NotaEvaluacion,
                    Observacion = n.Observacion
                })
                .ToListAsync();
        }
        public async Task<List<AsistenciaAlumnoDto>> ObtenerAsistencias(int alumnoId)
        {
            return await _appDbContext.Asistencias
      .Where(a => a.AlumnoID == alumnoId)
      .Include(a => a.AsignacionDocente)
          .ThenInclude(ad => ad.Curso)
      .OrderByDescending(a => a.Fecha)
      .Select(a => new AsistenciaAlumnoDto
      {
          Fecha = a.Fecha.ToDateTime(TimeOnly.MinValue),
          Curso = a.AsignacionDocente!.Curso!.Nombre,
          Estado = a.Estado,
          Observacion = a.Observacion
      })
      .ToListAsync();
        }
    }
}
