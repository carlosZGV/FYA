using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class AdminService
    {
        private readonly AdminRepository _adminRepository;

        public AdminService(AdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public async Task<DashboardAdminDto> GetDashboardMetrics()
        {
            return await _adminRepository.getDashboardMetrics();
        }

        public async Task<List<HorarioListarDto>> GetHorariosPorSeccion(int seccionId)
        {
            return await _adminRepository.getHorariosBySeccion(seccionId);
        }

        public async Task<HorarioEditarDto?> GetHorarioById(int id)
        {
            var h = await _adminRepository.getHorarioById(id);
            if (h == null) return null;

            return new HorarioEditarDto
            {
                HorarioID = h.HorarioID,
                DocenteID = h.Asignacion != null ? h.Asignacion.DocenteID : 0,
                CursoID = h.Asignacion != null ? h.Asignacion.CursoID : 0,
                DiaSemana = h.DiaSemana,
                HoraInicio = h.HoraInicio,
                HoraFin = h.HoraFin,
                AulaID = h.AulaID
            };
        }

        public async Task<string?> ValidarConflictoHorario(int docenteId, int aulaId, string diaSemana, TimeSpan inicio, TimeSpan fin, int? ignoreHorarioId = null)
        {
            return await _adminRepository.ValidarCruceHorariosPorDocenteYAula(docenteId, aulaId, diaSemana, inicio, fin, ignoreHorarioId);
        }

        public async Task saveHorario(HorarioCrearDto dto)
        {
            await _adminRepository.saveHorario(dto);
        }

        public async Task updateHorario(HorarioEditarDto dto)
        {
            await _adminRepository.updateHorario(dto);
        }

        public async Task registrarAlumno(AlumnoMatriculaDto dto)
        {
            await _adminRepository.registrarAlumno(dto);
        }

        public async Task registrarDocente(DocenteRegistroDto dto)
        {
            await _adminRepository.registrarDocente(dto);
        }

        public async Task<List<Docente>> GetDocentes()
        {
            return await _adminRepository.getAllDocentes();
        }

        public async Task<List<Curso>> GetCursos()
        {
            return await _adminRepository.getAllCursos();
        }

        public async Task<List<Alumno>> GetAlumnosMatriculados()
        {
            return await _adminRepository.getAlumnosMatriculados();
        }

        public async Task<List<Seccion>> GetSecciones()
        {
            return await _adminRepository.getAllSecciones();
        }

        public async Task<List<Grado>> GetGrados()
        {
            return await _adminRepository.getAllGrados();
        }

        public async Task<List<Aula>> GetAulas()
        {
            return await _adminRepository.getAllAulas();
        }

        public async Task<AlumnoEditarDto?> GetAlumnoById(int id)
        {
            return await _adminRepository.getAlumnoById(id);
        }

        public async Task UpdateAlumno(AlumnoEditarDto dto)
        {
            await _adminRepository.updateAlumno(dto);
        }

        public async Task DeleteAlumno(int id)
        {
            await _adminRepository.deleteAlumno(id);
        }

        public async Task<DocenteEditarDto?> GetDocenteById(int id)
        {
            return await _adminRepository.getDocenteById(id);
        }

        public async Task UpdateDocente(DocenteEditarDto dto)
        {
            await _adminRepository.updateDocente(dto);
        }

        public async Task DeleteDocente(int id)
        {
            await _adminRepository.deleteDocente(id);
        }

        public async Task<bool> ExisteUsername(string username, int? ignoreUsuarioId = null)
        {
            return await _adminRepository.existeUsername(username, ignoreUsuarioId);
        }

        public async Task<bool> ExisteDniAlumno(string dni, int? ignoreAlumnoId = null)
        {
            return await _adminRepository.existeDniAlumno(dni, ignoreAlumnoId);
        }

        public async Task<bool> ExisteDniDocente(string dni, int? ignoreDocenteId = null)
        {
            return await _adminRepository.existeDniDocente(dni, ignoreDocenteId);
        }
    }
}
