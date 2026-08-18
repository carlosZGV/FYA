using IE_FYA_Blackboard.Dtos;

namespace IE_FYA_Blackboard.Repositories
{
    public interface IDocenteRepository
    {
        Task<int?> ObtenerDocenteIdPorUsuarioId(int usuarioId);

        Task<List<CursoAsignadoDto>> ObtenerCursosAsignados(int docenteId);
    }
}