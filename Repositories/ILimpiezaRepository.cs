using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;

namespace IE_FYA_Blackboard.Repositories
{
    public interface ILimpiezaRepository
    {
        Task<bool> DocenteTieneSeccion(int docenteId, int seccionId);

        Task<LimpiezaViewDto?> ObtenerVista(
            int docenteId,
            int seccionId,
            DateOnly fecha);

        Task<bool> ExisteTurno(int seccionId, DateOnly fecha);

        Task CrearTurno(
            TurnoLimpieza turno,
            List<int> alumnosIds);

        Task<TurnoLimpieza?> ObtenerTurno(int turnoId);

        Task ActualizarTurno(
            TurnoLimpieza turno);
    }
}
