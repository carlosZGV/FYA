using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;

namespace IE_FYA_Blackboard.Repositories
{
    public interface IComunicadoRepository
    {
        Task<bool> DocenteTieneSeccion(int docenteId, int seccionId);

        Task<ComunicadosViewDto?> ObtenerVista(
            int docenteId,
            int seccionId);

        Task CrearComunicado(Comunicado comunicado);

        Task<Comunicado?> ObtenerComunicado(
            int comunicadoId,
            int docenteId);

        Task GuardarCambios();
    }
}
