using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Services
{
    public interface IAsistenciaService
    {

        public Task<RegistrarAsistenciaDto?> ObtenerListaClase(int usuarioId, int asignacionId, DateOnly fecha);

        public Task<bool> GuardarAsistencias(int usuarioId, RegistrarAsistenciaDto dto);

    }
}
