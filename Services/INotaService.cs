using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Services
{
    public interface INotaService
    {
        Task<RegistroNotasViewDto?> ObtenerRegistroNotas(
            int usuarioId,
            int evaluacionId);

        Task<bool> GuardarNotas(
            int usuarioId,
            RegistroNotasViewDto dto);
    }
}
