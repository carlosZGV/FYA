using IE_FYA_Blackboard.Dtos.Docente;

namespace IE_FYA_Blackboard.Repositories
{
    public interface INotaRepository
    {
        Task<RegistroNotasViewDto?> ObtenerRegistroNotas(
            int docenteId,
            int evaluacionId);

        Task GuardarNotas(
            int evaluacionId,
            List<NotaAlumnoDto> alumnos);
    }
}
