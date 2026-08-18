using IE_FYA_Blackboard.Dtos;

namespace IE_FYA_Blackboard.Services
{
    public interface IDocenteService
    {
        Task<List<CursoAsignadoDto>> ObtenerCursosAsignados(int usuarioId);
    }
}