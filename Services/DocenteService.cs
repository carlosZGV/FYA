using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class DocenteService : IDocenteService
    {
        private readonly IDocenteRepository _docenteRepository;

        public DocenteService(IDocenteRepository docenteRepository)
        {
            _docenteRepository = docenteRepository;
        }

        public async Task<List<CursoAsignadoDto>> ObtenerCursosAsignados(
            int usuarioId)
        {
            var docenteId =
                await _docenteRepository.ObtenerDocenteIdPorUsuarioId(usuarioId);

            if (docenteId == null)
            {
                return new List<CursoAsignadoDto>();
            }

            return await _docenteRepository
                .ObtenerCursosAsignados(docenteId.Value);
        }
    }
}