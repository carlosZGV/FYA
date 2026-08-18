using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;

namespace IE_FYA_Blackboard.Repositories
{
    public interface IConductaRepository
    {
        Task<ConductaViewDto?> ObtenerVista(
            int docenteId,
            int asignacionId);

        Task<bool> AlumnoPerteneceAsignacion(
            int alumnoId,
            int asignacionId);

        Task CrearAnotacion(AnotacionConducta anotacion);
    }
}
