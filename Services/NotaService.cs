using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class NotaService : INotaService
    {
        private readonly IDocenteRepository _docenteRepository;
        private readonly INotaRepository _notaRepository;

        public NotaService(
            IDocenteRepository docenteRepository,
            INotaRepository notaRepository)
        {
            _docenteRepository = docenteRepository;
            _notaRepository = notaRepository;
        }

        public async Task<RegistroNotasViewDto?> ObtenerRegistroNotas(
            int usuarioId,
            int evaluacionId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return null;
            }

            return await _notaRepository.ObtenerRegistroNotas(
                docenteId.Value,
                evaluacionId);
        }

        public async Task<bool> GuardarNotas(
            int usuarioId,
            RegistroNotasViewDto dto)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return false;
            }

            var registro = await _notaRepository.ObtenerRegistroNotas(
                docenteId.Value,
                dto.EvaluacionID);

            if (registro == null)
            {
                return false;
            }

            var alumnosPermitidos = registro.Alumnos
                .Select(a => a.AlumnoID)
                .ToHashSet();

            var alumnosValidos = dto.Alumnos
                .Where(a => alumnosPermitidos.Contains(a.AlumnoID))
                .ToList();

            await _notaRepository.GuardarNotas(
                dto.EvaluacionID,
                alumnosValidos);

            return true;
        }
    }
}
