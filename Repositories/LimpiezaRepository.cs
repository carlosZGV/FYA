using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class LimpiezaRepository : ILimpiezaRepository
    {
        private readonly AppDbContext _context;

        public LimpiezaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DocenteTieneSeccion(
            int docenteId,
            int seccionId)
        {
            return await _context.AsignacionesDocente.AnyAsync(a =>
                a.DocenteID == docenteId &&
                a.SeccionID == seccionId);
        }

        public async Task<LimpiezaViewDto?> ObtenerVista(
            int docenteId,
            int seccionId,
            DateOnly fecha)
        {
            var seccion = await _context.AsignacionesDocente
                .Where(a =>
                    a.DocenteID == docenteId &&
                    a.SeccionID == seccionId)
                .Select(a => new
                {
                    a.SeccionID,
                    GradoNombre = a.Seccion!.Grado!.Nombre,
                    SeccionNombre = a.Seccion.Nombre
                })
                .FirstOrDefaultAsync();

            if (seccion == null)
            {
                return null;
            }

            var alumnos = await _context.Alumnos
                .Where(a => a.SeccionID == seccionId)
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

            var turnos = await _context.TurnosLimpieza
                .Where(t => t.SeccionID == seccionId)
                .OrderByDescending(t => t.Fecha)
                .Select(t => new TurnoLimpiezaDto
                {
                    TurnoID = t.TurnoID,
                    Fecha = t.Fecha,
                    Estado = t.Estado,
                    Observacion = t.Observacion,

                    Alumnos = t.Detalles
                        .OrderBy(d => d.Alumno!.Usuario!.Apellidos)
                        .Select(d =>
                            d.Alumno!.Usuario!.Nombres + " " +
                            d.Alumno.Usuario.Apellidos)
                        .ToList()
                })
                .ToListAsync();

            return new LimpiezaViewDto
            {
                SeccionID = seccion.SeccionID,
                GradoSeccion =
                    seccion.GradoNombre + " - " +
                    seccion.SeccionNombre,
                Fecha = fecha,
                AlumnosDisponibles = alumnos,
                TurnosRegistrados = turnos
            };
        }

        public async Task<bool> ExisteTurno(
            int seccionId,
            DateOnly fecha)
        {
            return await _context.TurnosLimpieza.AnyAsync(t =>
                t.SeccionID == seccionId &&
                t.Fecha == fecha);
        }

        public async Task CrearTurno(
            TurnoLimpieza turno,
            List<int> alumnosIds)
        {
            _context.TurnosLimpieza.Add(turno);

            await _context.SaveChangesAsync();

            var detalles = alumnosIds.Select(alumnoId =>
                new TurnoLimpiezaDetalle
                {
                    TurnoID = turno.TurnoID,
                    AlumnoID = alumnoId
                });

            _context.TurnosLimpiezaDetalle.AddRange(detalles);

            await _context.SaveChangesAsync();
        }

        public async Task<TurnoLimpieza?> ObtenerTurno(int turnoId)
        {
            return await _context.TurnosLimpieza
                .FirstOrDefaultAsync(t => t.TurnoID == turnoId);
        }

        public async Task ActualizarTurno(TurnoLimpieza turno)
        {
            _context.TurnosLimpieza.Update(turno);

            await _context.SaveChangesAsync();
        }
    }
}
