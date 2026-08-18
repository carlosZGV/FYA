using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class AlumnoService
    {
        private readonly AlumnoRepository _alumnoRepository;

        public AlumnoService(AlumnoRepository alumnoRepository)
        {
            _alumnoRepository = alumnoRepository;
        }

        public async Task<Alumno?> ObtenerAlumnoPorUsuario(int usuarioId)
        {
            return await _alumnoRepository.ObtenerPorUsuarioId(usuarioId);
        }
        public async Task<AlumnoDashboardDto?> ObtenerDashboard(int usuarioId)
        {
            var alumno = await _alumnoRepository.ObtenerPorUsuarioId(usuarioId);

            if (alumno == null)
                return null;

            var horarios = await ObtenerHorario(alumno.SeccionID);

            var cursos = await ObtenerCursos(alumno.SeccionID);

            return new AlumnoDashboardDto
            {
                AlumnoID = alumno.AlumnoID,
                NombreCompleto =
                    $"{alumno.Usuario?.Nombres} {alumno.Usuario?.Apellidos}",
                DNI = alumno.DNI,
                Grado = alumno.Grado?.Nombre ?? "",
                Seccion = alumno.Seccion?.Nombre ?? "",
                Horarios = horarios,
                Cursos = cursos
            };
        }
        public async Task<List<HorarioAlumnoDto>> ObtenerHorario(int seccionId)
        {
            var horarios = await _alumnoRepository.ObtenerHorario(seccionId);

            var diaActual = DateTime.Now.DayOfWeek;

            string diaActualTexto = diaActual switch
            {
                DayOfWeek.Monday => "Lunes",
                DayOfWeek.Tuesday => "Martes",
                DayOfWeek.Wednesday => "Miércoles",
                DayOfWeek.Thursday => "Jueves",
                DayOfWeek.Friday => "Viernes",
                DayOfWeek.Saturday => "Sábado",
                DayOfWeek.Sunday => "Domingo",
                _ => ""
            };

            return horarios.Select(h => new HorarioAlumnoDto
            {
                DiaSemana = h.DiaSemana,
                HoraInicio = h.HoraInicio,
                HoraFin = h.HoraFin,
                Curso = h.Asignacion?.Curso?.Nombre ?? "Sin curso",
                Docente = h.Asignacion?.Docente?.Usuario != null
                    ? $"{h.Asignacion.Docente.Usuario?.Nombres} {h.Asignacion.Docente.Usuario?.Apellidos}"
                    : "Sin docente",
                Aula = h.Aula?.Codigo ?? "Sin aula",
                EsHoy = h.DiaSemana.Equals(
                    diaActualTexto,StringComparison.OrdinalIgnoreCase)
            }).ToList();
        }
        public async Task<List<CursoAlumnoDto>> ObtenerCursos(int seccionId)
        {
            var asignaciones = await _alumnoRepository.ObtenerCursos(seccionId);

            return asignaciones.Select(a => new CursoAlumnoDto
            {
                Curso = a.Curso?.Nombre ?? "Sin curso",

                Docente = a.Docente?.Usuario != null
                    ? $"{a.Docente.Usuario.Nombres} {a.Docente.Usuario.Apellidos}"
                    : "Sin docente",

                Especialidad = a.Docente?.Especialidad ?? "Sin especialidad"

            }).ToList();
        }
        public async Task<List<NotaAlumnoDto>> ObtenerNotas(int alumnoId)
        {
            return await _alumnoRepository.ObtenerNotasAlumno(alumnoId);
        }
        public async Task<List<AsistenciaAlumnoDto>> ObtenerAsistencias(int alumnoId)
        {
            return await _alumnoRepository.ObtenerAsistencias(alumnoId);
        }
    }
}