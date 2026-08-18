using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class NotaRepository : INotaRepository
    {
        private readonly AppDbContext _context;

        public NotaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RegistroNotasViewDto?> ObtenerRegistroNotas(
            int docenteId,
            int evaluacionId)
        {
            var evaluacion = await _context.Evaluaciones
                .Where(e =>
                    e.EvaluacionID == evaluacionId &&
                    e.AsignacionDocente != null &&
                    e.AsignacionDocente.DocenteID == docenteId)
                .Select(e => new
                {
                    e.EvaluacionID,
                    e.AsignacionID,
                    EvaluacionNombre = e.Nombre,
                    TipoEvaluacion = e.Tipo,
                    e.Bimestre,
                    e.Peso,

                    CursoNombre = e.AsignacionDocente!.Curso!.Nombre,

                    SeccionID = e.AsignacionDocente.SeccionID,

                    SeccionNombre =
                        e.AsignacionDocente.Seccion!.Nombre,

                    GradoNombre =
                        e.AsignacionDocente.Seccion.Grado!.Nombre
                })
                .FirstOrDefaultAsync();

            if (evaluacion == null)
            {
                return null;
            }

            var notasExistentes = await _context.Notas
                .Where(n => n.EvaluacionID == evaluacionId)
                .ToDictionaryAsync(n => n.AlumnoID);

            var alumnos = await _context.Alumnos
                .Where(a => a.SeccionID == evaluacion.SeccionID)
                .OrderBy(a => a.Usuario!.Apellidos)
                .ThenBy(a => a.Usuario!.Nombres)
                .Select(a => new
                {
                    a.AlumnoID,

                    NombreCompleto =
                        a.Usuario!.Apellidos + ", " +
                        a.Usuario.Nombres
                })
                .ToListAsync();

            var alumnosConNotas = alumnos
                .Select(alumno =>
                {
                    notasExistentes.TryGetValue(
                        alumno.AlumnoID,
                        out var nota);

                    return new NotaAlumnoDto
                    {
                        AlumnoID = alumno.AlumnoID,
                        NombreCompleto = alumno.NombreCompleto,
                        NotaEvaluacion = nota?.NotaEvaluacion,
                        Observacion = nota?.Observacion
                    };
                })
                .ToList();

            return new RegistroNotasViewDto
            {
                EvaluacionID = evaluacion.EvaluacionID,
                AsignacionID = evaluacion.AsignacionID,
                CursoNombre = evaluacion.CursoNombre,

                GradoSeccion =
                    evaluacion.GradoNombre + " - " +
                    evaluacion.SeccionNombre,

                EvaluacionNombre = evaluacion.EvaluacionNombre,
                TipoEvaluacion = evaluacion.TipoEvaluacion,
                Bimestre = evaluacion.Bimestre,
                Peso = evaluacion.Peso,
                Alumnos = alumnosConNotas
            };
        }

        public async Task GuardarNotas(
            int evaluacionId,
            List<NotaAlumnoDto> alumnos)
        {
            var alumnoIds = alumnos
                .Select(a => a.AlumnoID)
                .ToList();

            var notasExistentes = await _context.Notas
                .Where(n =>
                    n.EvaluacionID == evaluacionId &&
                    alumnoIds.Contains(n.AlumnoID))
                .ToDictionaryAsync(n => n.AlumnoID);

            foreach (var alumno in alumnos)
            {
                if (!alumno.NotaEvaluacion.HasValue)
                {
                    continue;
                }

                if (notasExistentes.TryGetValue(
                    alumno.AlumnoID,
                    out var notaExistente))
                {
                    notaExistente.NotaEvaluacion =
                        alumno.NotaEvaluacion.Value;

                    notaExistente.Observacion =
                        alumno.Observacion?.Trim();
                }
                else
                {
                    var nuevaNota = new Notas
                    {
                        AlumnoID = alumno.AlumnoID,
                        EvaluacionID = evaluacionId,
                        NotaEvaluacion = alumno.NotaEvaluacion.Value,
                        Observacion = alumno.Observacion?.Trim()
                    };

                    _context.Notas.Add(nuevaNota);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}