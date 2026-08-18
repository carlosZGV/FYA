using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Services
{
    public interface ILimpiezaService
    {
        Task<LimpiezaViewDto?> ObtenerVista(
            int usuarioId,
            int seccionId,
            DateOnly fecha);

        Task<(bool Exito, string Mensaje)> GuardarTurno(
            int usuarioId,
            LimpiezaViewDto dto);

        Task<List<int>> GenerarAleatorio(
            int usuarioId,
            int seccionId);

        Task<(bool Exito, string Mensaje)> ActualizarEstado(
            int usuarioId,
            int turnoId,
            string estado,
            string? observacion);
    }
}
