using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class LimpiezaService : ILimpiezaService
    {
        private readonly IDocenteRepository _docenteRepository;
        private readonly ILimpiezaRepository _limpiezaRepository;

        public LimpiezaService(
            IDocenteRepository docenteRepository,
            ILimpiezaRepository limpiezaRepository)
        {
            _docenteRepository = docenteRepository;
            _limpiezaRepository = limpiezaRepository;
        }

        public async Task<LimpiezaViewDto?> ObtenerVista(
            int usuarioId,
            int seccionId,
            DateOnly fecha)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return null;
            }

            return await _limpiezaRepository.ObtenerVista(
                docenteId.Value,
                seccionId,
                fecha);
        }

        public async Task<(bool Exito, string Mensaje)> GuardarTurno(
            int usuarioId,
            LimpiezaViewDto dto)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return (false, "No se encontró el docente.");
            }

            var tieneSeccion =
                await _limpiezaRepository.DocenteTieneSeccion(
                    docenteId.Value,
                    dto.SeccionID);

            if (!tieneSeccion)
            {
                return (false, "No tiene acceso a esta sección.");
            }

            var alumnosIds = dto.AlumnosSeleccionados
                .Distinct()
                .ToList();

            if (alumnosIds.Count != 3)
            {
                return (false, "Debe seleccionar exactamente 3 alumnos.");
            }

            var vista = await _limpiezaRepository.ObtenerVista(
                docenteId.Value,
                dto.SeccionID,
                dto.Fecha);

            if (vista == null)
            {
                return (false, "No se encontró la sección.");
            }

            var alumnosPermitidos = vista.AlumnosDisponibles
                .Select(a => a.AlumnoID)
                .ToHashSet();

            if (alumnosIds.Any(id => !alumnosPermitidos.Contains(id)))
            {
                return (false, "Uno o más alumnos no pertenecen a la sección.");
            }

            var existe = await _limpiezaRepository.ExisteTurno(
                dto.SeccionID,
                dto.Fecha);

            if (existe)
            {
                return (
                    false,
                    "Ya existe un turno para esta sección y fecha."
                );
            }

            var turno = new TurnoLimpieza
            {
                SeccionID = dto.SeccionID,
                Fecha = dto.Fecha,
                Estado = "Pendiente"
            };

            await _limpiezaRepository.CrearTurno(
                turno,
                alumnosIds);

            return (true, "Turno de limpieza registrado correctamente.");
        }

        public async Task<List<int>> GenerarAleatorio(
            int usuarioId,
            int seccionId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return new List<int>();
            }

            var vista = await _limpiezaRepository.ObtenerVista(
                docenteId.Value,
                seccionId,
                DateOnly.FromDateTime(DateTime.Today));

            if (vista == null || vista.AlumnosDisponibles.Count < 3)
            {
                return new List<int>();
            }

            return vista.AlumnosDisponibles
                .OrderBy(_ => Random.Shared.Next())
                .Take(3)
                .Select(a => a.AlumnoID)
                .ToList();
        }

        public async Task<(bool Exito, string Mensaje)> ActualizarEstado(
            int usuarioId,
            int turnoId,
            string estado,
            string? observacion)
        {
            var estadosPermitidos = new[]
            {
                "Pendiente",
                "Cumplido",
                "Incumplido",
                "Justificado"
            };

            if (!estadosPermitidos.Contains(estado))
            {
                return (false, "Estado no válido.");
            }

            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return (false, "No se encontró el docente.");
            }

            var turno = await _limpiezaRepository.ObtenerTurno(turnoId);

            if (turno == null)
            {
                return (false, "No se encontró el turno.");
            }

            var autorizado =
                await _limpiezaRepository.DocenteTieneSeccion(
                    docenteId.Value,
                    turno.SeccionID);

            if (!autorizado)
            {
                return (false, "No tiene acceso a este turno.");
            }

            turno.Estado = estado;
            turno.Observacion = observacion?.Trim();

            await _limpiezaRepository.ActualizarTurno(turno);

            return (true, "Turno actualizado correctamente.");
        }
    }
}
