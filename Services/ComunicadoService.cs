using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class ComunicadoService : IComunicadoService
    {
        private readonly IDocenteRepository _docenteRepository;
        private readonly IComunicadoRepository _comunicadoRepository;

        public ComunicadoService(
            IDocenteRepository docenteRepository,
            IComunicadoRepository comunicadoRepository)
        {
            _docenteRepository = docenteRepository;
            _comunicadoRepository = comunicadoRepository;
        }

        public async Task<ComunicadosViewDto?> ObtenerVista(
            int usuarioId,
            int seccionId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return null;
            }

            return await _comunicadoRepository.ObtenerVista(
                docenteId.Value,
                seccionId);
        }

        public async Task<(bool Exito, string Mensaje)> CrearComunicado(
            int usuarioId,
            CrearComunicadoDto dto)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return (false, "No se encontró el docente.");
            }

            var autorizado =
                await _comunicadoRepository.DocenteTieneSeccion(
                    docenteId.Value,
                    dto.SeccionID);

            if (!autorizado)
            {
                return (false, "No tiene acceso a esta sección.");
            }

            if (dto.FechaExpiracion.HasValue &&
                dto.FechaExpiracion.Value <= DateTime.Now)
            {
                return (
                    false,
                    "La fecha de expiración debe ser posterior a la fecha actual."
                );
            }

            var comunicado = new Comunicado
            {
                DocenteID = docenteId.Value,
                SeccionID = dto.SeccionID,
                Titulo = dto.Titulo.Trim(),
                Contenido = dto.Contenido.Trim(),
                EsImportante = dto.EsImportante,
                FechaPublicacion = DateTime.Now,
                FechaExpiracion = dto.FechaExpiracion,
                Activo = true
            };

            await _comunicadoRepository.CrearComunicado(comunicado);

            return (true, "Comunicado publicado correctamente.");
        }

        public async Task<(bool Exito, string Mensaje)> CambiarEstado(
            int usuarioId,
            int comunicadoId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return (false, "No se encontró el docente.");
            }

            var comunicado =
                await _comunicadoRepository.ObtenerComunicado(
                    comunicadoId,
                    docenteId.Value);

            if (comunicado == null)
            {
                return (false, "No se encontró el comunicado.");
            }

            comunicado.Activo = !comunicado.Activo;

            await _comunicadoRepository.GuardarCambios();

            return (
                true,
                comunicado.Activo
                    ? "Comunicado activado."
                    : "Comunicado desactivado."
            );
        }
    }
}
