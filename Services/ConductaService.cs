using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class ConductaService : IConductaService
    {
        private readonly IDocenteRepository _docenteRepository;
        private readonly IConductaRepository _conductaRepository;

        public ConductaService(
            IDocenteRepository docenteRepository,
            IConductaRepository conductaRepository)
        {
            _docenteRepository = docenteRepository;
            _conductaRepository = conductaRepository;
        }

        public async Task<ConductaViewDto?> ObtenerVista(
            int usuarioId,
            int asignacionId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return null;
            }

            return await _conductaRepository.ObtenerVista(
                docenteId.Value,
                asignacionId);
        }

        public async Task<(bool Exito, string Mensaje)> CrearAnotacion(
            int usuarioId,
            CrearAnotacionDto dto)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return (false, "No se encontró el docente.");
            }

            var vista = await _conductaRepository.ObtenerVista(
                docenteId.Value,
                dto.AsignacionID);

            if (vista == null)
            {
                return (false, "No tiene acceso a esta asignación.");
            }

            var alumnoValido =
                await _conductaRepository.AlumnoPerteneceAsignacion(
                    dto.AlumnoID,
                    dto.AsignacionID);

            if (!alumnoValido)
            {
                return (
                    false,
                    "El alumno no pertenece a la sección seleccionada."
                );
            }

            var tiposPermitidos = new[] { "Positiva", "Negativa" };
            var gravedadesPermitidas =
                new[] { "Leve", "Moderada", "Grave" };

            if (!tiposPermitidos.Contains(dto.Tipo))
            {
                return (false, "Tipo de anotación no válido.");
            }

            if (!gravedadesPermitidas.Contains(dto.Gravedad))
            {
                return (false, "Gravedad no válida.");
            }

            var anotacion = new AnotacionConducta
            {
                AlumnoID = dto.AlumnoID,
                DocenteID = docenteId.Value,
                AsignacionID = dto.AsignacionID,
                Fecha = dto.Fecha,
                Tipo = dto.Tipo,
                Gravedad = dto.Gravedad,
                Descripcion = dto.Descripcion.Trim(),
                MedidaTomada = dto.MedidaTomada?.Trim()
            };

            await _conductaRepository.CrearAnotacion(anotacion);

            return (true, "Anotación registrada correctamente.");
        }
    }
}
