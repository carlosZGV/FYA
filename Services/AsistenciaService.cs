using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly IAsistenciaRepository _asistenciaRepository;
        private readonly IDocenteRepository _docenteRepository;

        public AsistenciaService(IAsistenciaRepository asistenciaRepository, IDocenteRepository docenteRepository)
        {
            _asistenciaRepository = asistenciaRepository;
            _docenteRepository = docenteRepository;
        }

        public async Task<RegistrarAsistenciaDto?> ObtenerListaClase(int usuarioId, int asignacionId, DateOnly fecha)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return null;
            }

            return await _asistenciaRepository.ObtenerListaClase(
                asignacionId,
                docenteId.Value,
                fecha);
        }
        public async Task<bool> GuardarAsistencias(int usuarioId, RegistrarAsistenciaDto dto)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
                return false;

            var existe =
                await _asistenciaRepository.ObtenerListaClase(
                    dto.AsignacionID,
                    docenteId.Value,
                    dto.Fecha);

            if (existe == null)
                return false;

            await _asistenciaRepository.GuardarAsistencias(
                dto.AsignacionID,
                dto.Fecha,
                dto.Alumnos);

            return true;
        }
    }
}
