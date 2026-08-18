using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Services
{
    public interface IConductaService
    {
        Task<ConductaViewDto?> ObtenerVista(
            int usuarioId,
            int asignacionId);

        Task<(bool Exito, string Mensaje)> CrearAnotacion(
            int usuarioId,
            CrearAnotacionDto dto);
    }
}
