using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class ConductaRepository : IConductaRepository
    {
        private readonly AppDbContext _context;

        public ConductaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ConductaViewDto?> ObtenerVista(
            int docenteId,
            int asignacionId)
        {
            var asignacion = await _context.AsignacionesDocente
                .Where(a =>
                    a.AsignacionID == asignacionId &&
                    a.DocenteID == docenteId)
                .Select(a => new
                {
                    a.AsignacionID,
                    a.SeccionID,
                    CursoNombre = a.Curso!.Nombre,
                    SeccionNombre = a.Seccion!.Nombre,
                    GradoNombre = a.Seccion.Grado!.Nombre
                })
                .FirstOrDefaultAsync();

            if (asignacion == null)
            {
                return null;
            }

            var alumnos = await _context.Alumnos
                .Where(a => a.SeccionID == asignacion.SeccionID)
                .OrderBy(a => a.Usuario!.Apellidos)
                .ThenBy(a => a.Usuario!.Nombres)
                .Select(a => new AlumnoLimpiezaDto
                {
                    AlumnoID = a.AlumnoID,
                    NombreCompleto =
                        a.Usuario!.Apellidos + ", " +
                        a.Usuario.Nombres
                })
                .ToListAsync();

            var anotaciones = await _context.AnotacionesConducta
                .Where(a =>
                    a.DocenteID == docenteId &&
                    a.AsignacionID == asignacionId)
                .OrderByDescending(a => a.Fecha)
                .ThenByDescending(a => a.AnotacionID)
                .Select(a => new AnotacionDto
                {
                    AnotacionID = a.AnotacionID,
                    Fecha = a.Fecha,
                    Alumno =
                        a.Alumno!.Usuario!.Nombres + " " +
                        a.Alumno.Usuario.Apellidos,
                    Tipo = a.Tipo,
                    Gravedad = a.Gravedad,
                    Descripcion = a.Descripcion,
                    MedidaTomada = a.MedidaTomada
                })
                .ToListAsync();

            return new ConductaViewDto
            {
                AsignacionID = asignacion.AsignacionID,
                CursoNombre = asignacion.CursoNombre,
                GradoSeccion =
                    asignacion.GradoNombre + " - " +
                    asignacion.SeccionNombre,

                Alumnos = alumnos,

                NuevaAnotacion = new CrearAnotacionDto
                {
                    AsignacionID = asignacion.AsignacionID,
                    Fecha = DateOnly.FromDateTime(DateTime.Today),
                    Tipo = "Negativa",
                    Gravedad = "Leve"
                },

                Anotaciones = anotaciones
            };
        }

        public async Task<bool> AlumnoPerteneceAsignacion(
            int alumnoId,
            int asignacionId)
        {
            return await _context.AsignacionesDocente
                .Where(a => a.AsignacionID == asignacionId)
                .AnyAsync(a =>
                    _context.Alumnos.Any(al =>
                        al.AlumnoID == alumnoId &&
                        al.SeccionID == a.SeccionID));
        }

        public async Task CrearAnotacion(
            AnotacionConducta anotacion)
        {
            _context.AnotacionesConducta.Add(anotacion);
            await _context.SaveChangesAsync();
        }
    }
}
