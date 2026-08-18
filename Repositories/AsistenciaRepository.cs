using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class AsistenciaRepository : IAsistenciaRepository
    {
        private readonly AppDbContext _context;

        public AsistenciaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RegistrarAsistenciaDto?> ObtenerListaClase(
            int asignacionId,
            int docenteId,
            DateOnly fecha)
        {
            var asignacion = await _context.AsignacionesDocente
                .Where(a =>
                    a.AsignacionID == asignacionId &&
                    a.DocenteID == docenteId)
                .Select(a => new
                {
                    a.AsignacionID,
                    CursoNombre = a.Curso!.Nombre,
                    SeccionID = a.SeccionID,
                    SeccionNombre = a.Seccion!.Nombre,
                    GradoNombre = a.Seccion.Grado!.Nombre
                })
                .FirstOrDefaultAsync();

            if (asignacion == null)
            {
                return null;
            }

            var asistenciasExistentes = await _context.Asistencias
                .Where(a =>
                    a.AsignacionID == asignacionId &&
                    a.Fecha == fecha)
                .ToDictionaryAsync(a => a.AlumnoID);

            var alumnos = await _context.Alumnos
                .Where(a => a.SeccionID == asignacion.SeccionID)
                .OrderBy(a => a.Usuario!.Apellidos)
                .ThenBy(a => a.Usuario!.Nombres)
                .Select(a => new
                {
                    a.AlumnoID,
                    NombreCompleto =
                        a.Usuario!.Apellidos + ", " + a.Usuario.Nombres
                })
                .ToListAsync();

            return new RegistrarAsistenciaDto
            {
                AsignacionID = asignacion.AsignacionID,
                Fecha = fecha,
                CursoNombre = asignacion.CursoNombre,
                GradoSeccion = asignacion.GradoNombre + " - " + asignacion.SeccionNombre,

                TieneRegistroPrevio = asistenciasExistentes.Any(),

                Alumnos = alumnos.Select(a =>
                {
                    asistenciasExistentes.TryGetValue(
                        a.AlumnoID,
                        out var asistencia);

                    return new AsistenciaAlumnoDto
                    {
                        AlumnoID = a.AlumnoID,
                        NombreCompleto = a.NombreCompleto,
                        Estado = asistencia?.Estado ?? "Presente",
                        Observacion = asistencia?.Observacion
                    };
                }).ToList()
            };
        }

        public async Task GuardarAsistencias(int asignacionId, DateOnly fecha, List<AsistenciaAlumnoDto> alumnos)
        {
            foreach (var alumno in alumnos)
            {
                var asistencia = await _context.Asistencias
                    .FirstOrDefaultAsync(a =>
                        a.AlumnoID == alumno.AlumnoID &&
                        a.AsignacionID == asignacionId &&
                        a.Fecha == fecha);

                if (asistencia == null)
                {
                    asistencia = new Asistencia
                    {
                        AlumnoID = alumno.AlumnoID,
                        AsignacionID = asignacionId,
                        Fecha = fecha,
                        Estado = alumno.Estado,
                        Observacion = alumno.Observacion
                    };

                    _context.Asistencias.Add(asistencia);
                }
                else
                {
                    asistencia.Estado = alumno.Estado;
                    asistencia.Observacion = alumno.Observacion;
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
