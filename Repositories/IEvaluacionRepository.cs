using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;

namespace IE_FYA_Blackboard.Repositories
{
    public interface IEvaluacionRepository
    {
        Task<bool> DocenteTieneAsignacion(
            int docenteId,
            int asignacionId);

        Task<EvaluacionesViewDto?> ObtenerEvaluaciones(
            int docenteId,
            int asignacionId);

        Task<decimal> ObtenerPesoAcumulado(
            int asignacionId,
            int bimestre);

        Task CrearEvaluacion(Evaluacion evaluacion);
    }
}