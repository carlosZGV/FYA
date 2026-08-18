using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Services
{
    public interface IComunicadoService
    {
        Task<ComunicadosViewDto?> ObtenerVista(
            int usuarioId,
            int seccionId);

        Task<(bool Exito, string Mensaje)> CrearComunicado(
            int usuarioId,
            CrearComunicadoDto dto);

        Task<(bool Exito, string Mensaje)> CambiarEstado(
            int usuarioId,
            int comunicadoId);
    }
}
