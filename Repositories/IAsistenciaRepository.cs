using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Repositories
{
    public interface IAsistenciaRepository
    {
        Task<RegistrarAsistenciaDto?> ObtenerListaClase(
       int asignacionId,
       int docenteId,
       DateOnly fecha);

        Task GuardarAsistencias(
            int asignacionId,
            DateOnly fecha,
            List<AsistenciaAlumnoDto> alumnos);
    }
}
