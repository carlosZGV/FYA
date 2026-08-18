using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Services
{
    public interface IEvaluacionService
    {
        Task<EvaluacionesViewDto?> ObtenerEvaluaciones(
            int usuarioId,
            int asignacionId);

        Task<(bool Exito, string Mensaje)> CrearEvaluacion(
            int usuarioId,
            CrearEvaluacionDto dto);
    }
}
