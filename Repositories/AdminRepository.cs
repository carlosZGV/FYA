using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class AdminRepository
    {
        private readonly AppDbContext _appDbContext;

        public AdminRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<DashboardAdminDto> getDashboardMetrics()
        {
            return new DashboardAdminDto
            {
                TotalAlumnos = await _appDbContext.Alumnos.CountAsync(),
                TotalDocentes = await _appDbContext.Docentes.CountAsync(),
                TotalSecciones = await _appDbContext.Secciones.CountAsync(),
                TotalHorarios = await _appDbContext.Horarios.CountAsync()
            };
        }

        public async Task<List<HorarioListarDto>> getHorariosBySeccion(int seccionId)
        {
            return await _appDbContext.Horarios
                .AsNoTracking()
                .Include(h => h.Aula)
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Curso)
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Docente)
                        .ThenInclude(d => d!.Usuario)
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Seccion)
                        .ThenInclude(s => s!.Grado)
                .Where(h => h.Asignacion != null && h.Asignacion.SeccionID == seccionId)
                .Select(h => new HorarioListarDto
                {
                    HorarioID = h.HorarioID,
                    DiaSemana = h.DiaSemana,
                    HoraInicio = h.HoraInicio,
                    HoraFin = h.HoraFin,
                    NombreCurso = h.Asignacion!.Curso!.Nombre,
                    NombreDocente = h.Asignacion!.Docente!.Usuario!.Nombres + " " + h.Asignacion!.Docente!.Usuario!.Apellidos,
                    CodigoAula = h.Aula!.Codigo,
                    NombreSeccion = h.Asignacion!.Seccion!.Nombre,
                    NombreGrado = h.Asignacion!.Seccion!.Grado!.Nombre
                })
                .ToListAsync();
        }

        public async Task<Horario?> getHorarioById(int id)
        {
            return await _appDbContext.Horarios
                .Include(h => h.Asignacion)
                .Include(h => h.Aula)
                .FirstOrDefaultAsync(h => h.HorarioID == id);
        }

        public async Task<string?> ValidarCruceHorariosPorDocenteYAula(int docenteId, int aulaId, string diaSemana, TimeSpan inicio, TimeSpan fin, int? ignoreHorarioId = null)
        {
            var docente = await _appDbContext.Docentes
                .Include(d => d.Usuario)
                .FirstOrDefaultAsync(d => d.DocenteID == docenteId);

            var cruceDocente = await _appDbContext.Horarios
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Curso)
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Seccion)
                .Where(h => h.DiaSemana == diaSemana &&
                            (ignoreHorarioId == null || h.HorarioID != ignoreHorarioId) &&
                            h.Asignacion!.DocenteID == docenteId &&
                            ((inicio >= h.HoraInicio && inicio < h.HoraFin) ||
                             (fin > h.HoraInicio && fin <= h.HoraFin) ||
                             (inicio <= h.HoraInicio && fin >= h.HoraFin)))
                .FirstOrDefaultAsync();

            if (cruceDocente != null)
            {
                var docenteNombre = docente?.Usuario != null 
                    ? docente.Usuario.Nombres + " " + docente.Usuario.Apellidos 
                    : "El profesor";
                return $"¡CONFLICTO DE HORARIO! El docente {docenteNombre} ya tiene asignada la clase de {cruceDocente.Asignacion?.Curso?.Nombre} ({cruceDocente.Asignacion?.Seccion?.Nombre}) el día {diaSemana} de {cruceDocente.HoraInicio:hh\\:mm} a {cruceDocente.HoraFin:hh\\:mm}.";
            }

            var cruceAula = await _appDbContext.Horarios
                .Include(h => h.Aula)
                .Include(h => h.Asignacion)
                    .ThenInclude(a => a!.Curso)
                .Where(h => h.DiaSemana == diaSemana &&
                            (ignoreHorarioId == null || h.HorarioID != ignoreHorarioId) &&
                            h.AulaID == aulaId &&
                            ((inicio >= h.HoraInicio && inicio < h.HoraFin) ||
                             (fin > h.HoraInicio && fin <= h.HoraFin) ||
                             (inicio <= h.HoraInicio && fin >= h.HoraFin)))
                .FirstOrDefaultAsync();

            if (cruceAula != null)
            {
                return $"¡CONFLICTO DE AULA! El {cruceAula.Aula?.Codigo} ya se encuentra ocupada por la clase de {cruceAula.Asignacion?.Curso?.Nombre} el día {diaSemana} de {cruceAula.HoraInicio:hh\\:mm} a {cruceAula.HoraFin:hh\\:mm}.";
            }

            return null;
        }

        public async Task<int> ObtenerOCrearAsignacion(int docenteId, int cursoId, int aulaId)
        {
            int seccionId = 9; 
            if (aulaId <= 10)
            {
                seccionId = aulaId; 
            }

            var asignacion = await _appDbContext.AsignacionesDocente
                .FirstOrDefaultAsync(a => a.DocenteID == docenteId && a.CursoID == cursoId && a.SeccionID == seccionId);

            if (asignacion != null)
            {
                return asignacion.AsignacionID;
            }

            var nuevaAsignacion = new AsignacionDocente
            {
                DocenteID = docenteId,
                CursoID = cursoId,
                SeccionID = seccionId
            };

            _appDbContext.AsignacionesDocente.Add(nuevaAsignacion);
            await _appDbContext.SaveChangesAsync();

            return nuevaAsignacion.AsignacionID;
        }

        public async Task saveHorario(HorarioCrearDto dto)
        {
            int asignacionId = await ObtenerOCrearAsignacion(dto.DocenteID, dto.CursoID, dto.AulaID);

            var parametros = new[]
            {
                new SqlParameter("@p_AsignacionID", asignacionId),
                new SqlParameter("@p_DiaSemana", dto.DiaSemana),
                new SqlParameter("@p_HoraInicio", dto.HoraInicio),
                new SqlParameter("@p_HoraFin", dto.HoraFin),
                new SqlParameter("@p_AulaID", dto.AulaID)
            };

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_AsignarHorario @p_AsignacionID, @p_DiaSemana, @p_HoraInicio, @p_HoraFin, @p_AulaID",
                parametros);
        }

        public async Task updateHorario(HorarioEditarDto dto)
        {
            int asignacionId = await ObtenerOCrearAsignacion(dto.DocenteID, dto.CursoID, dto.AulaID);

            var parametros = new[]
            {
                new SqlParameter("@p_HorarioID", dto.HorarioID),
                new SqlParameter("@p_AsignacionID", asignacionId),
                new SqlParameter("@p_DiaSemana", dto.DiaSemana),
                new SqlParameter("@p_HoraInicio", dto.HoraInicio),
                new SqlParameter("@p_HoraFin", dto.HoraFin),
                new SqlParameter("@p_AulaID", dto.AulaID)
            };

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_EditarHorario @p_HorarioID, @p_AsignacionID, @p_DiaSemana, @p_HoraInicio, @p_HoraFin, @p_AulaID",
                parametros);
        }

        public async Task registrarAlumno(AlumnoMatriculaDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter("@p_Username", dto.Username),
                new SqlParameter("@p_Password", dto.Password),
                new SqlParameter("@p_Nombres", dto.Nombres),
                new SqlParameter("@p_Apellidos", dto.Apellidos),
                new SqlParameter("@p_Email", (object?)dto.Email ?? DBNull.Value),
                new SqlParameter("@p_GradoID", dto.GradoID),
                new SqlParameter("@p_SeccionID", dto.SeccionID),
                new SqlParameter("@p_DNI", dto.DNI),
                new SqlParameter("@p_NombreApoderado", (object?)dto.NombreApoderado ?? DBNull.Value),
                new SqlParameter("@p_TelefonoApoderado", (object?)dto.TelefonoApoderado ?? DBNull.Value)
            };

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_RegistrarAlumno @p_Username, @p_Password, @p_Nombres, @p_Apellidos, @p_Email, @p_GradoID, @p_SeccionID, @p_DNI, @p_NombreApoderado, @p_TelefonoApoderado",
                parametros);
        }

        public async Task registrarDocente(DocenteRegistroDto dto)
        {
            var parametros = new[]
            {
                new SqlParameter("@p_Username", dto.Username),
                new SqlParameter("@p_Password", dto.Password),
                new SqlParameter("@p_Nombres", dto.Nombres),
                new SqlParameter("@p_Apellidos", dto.Apellidos),
                new SqlParameter("@p_Email", (object?)dto.Email ?? DBNull.Value),
                new SqlParameter("@p_Especialidad", dto.Especialidad),
                new SqlParameter("@p_DNI", dto.DNI),
                new SqlParameter("@p_Telefono", (object?)dto.Telefono ?? DBNull.Value)
            };

            await _appDbContext.Database.ExecuteSqlRawAsync(
                "EXEC sp_RegistrarDocente @p_Username, @p_Password, @p_Nombres, @p_Apellidos, @p_Email, @p_Especialidad, @p_DNI, @p_Telefono",
                parametros);
        }

        public async Task<List<Docente>> getAllDocentes()
        {
            return await _appDbContext.Docentes
                .AsNoTracking()
                .Include(d => d.Usuario)
                .OrderByDescending(d => d.DocenteID)
                .ToListAsync();
        }

        public async Task<List<Curso>> getAllCursos()
        {
            return await _appDbContext.Cursos
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<List<Alumno>> getAlumnosMatriculados()
        {
            return await _appDbContext.Alumnos
                .AsNoTracking()
                .Include(a => a.Usuario)
                .Include(a => a.Grado)
                .Include(a => a.Seccion)
                .OrderByDescending(a => a.AlumnoID)
                .ToListAsync();
        }

        public async Task<List<Seccion>> getAllSecciones()
        {
            return await _appDbContext.Secciones
                .AsNoTracking()
                .Include(s => s.Grado)
                .OrderBy(s => s.GradoID)
                .ThenBy(s => s.Nombre)
                .ToListAsync();
        }

        public async Task<List<Grado>> getAllGrados()
        {
            return await _appDbContext.Grados
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Aula>> getAllAulas()
        {
            return await _appDbContext.Aulas
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<AlumnoEditarDto?> getAlumnoById(int alumnoId)
        {
            var alumno = await _appDbContext.Alumnos
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.AlumnoID == alumnoId);

            if (alumno == null || alumno.Usuario == null) return null;

            return new AlumnoEditarDto
            {
                AlumnoID = alumno.AlumnoID,
                UsuarioID = alumno.UsuarioID,
                Username = alumno.Usuario.Username,
                Nombres = alumno.Usuario.Nombres,
                Apellidos = alumno.Usuario.Apellidos,
                Email = alumno.Usuario.Email,
                DNI = alumno.DNI,
                GradoID = alumno.GradoID,
                SeccionID = alumno.SeccionID,
                NombreApoderado = alumno.NombreApoderado,
                TelefonoApoderado = alumno.TelefonoApoderado
            };
        }

        public async Task updateAlumno(AlumnoEditarDto dto)
        {
            var alumno = await _appDbContext.Alumnos
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(a => a.AlumnoID == dto.AlumnoID);

            if (alumno != null)
            {
                if (alumno.Usuario != null)
                {
                    alumno.Usuario.Username = dto.Username;
                    alumno.Usuario.Nombres = dto.Nombres;
                    alumno.Usuario.Apellidos = dto.Apellidos;
                    alumno.Usuario.Email = dto.Email;
                }

                alumno.DNI = dto.DNI;
                alumno.GradoID = dto.GradoID;
                alumno.SeccionID = dto.SeccionID;
                alumno.NombreApoderado = dto.NombreApoderado;
                alumno.TelefonoApoderado = dto.TelefonoApoderado;

                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task deleteAlumno(int alumnoId)
        {
            var alumno = await _appDbContext.Alumnos
                .FirstOrDefaultAsync(a => a.AlumnoID == alumnoId);

            if (alumno != null)
            {
                var usuario = await _appDbContext.Usuarios
                    .FirstOrDefaultAsync(u => u.UsuarioID == alumno.UsuarioID);

                _appDbContext.Alumnos.Remove(alumno);
                if (usuario != null)
                {
                    _appDbContext.Usuarios.Remove(usuario);
                }

                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<DocenteEditarDto?> getDocenteById(int docenteId)
        {
            var docente = await _appDbContext.Docentes
                .Include(d => d.Usuario)
                .FirstOrDefaultAsync(d => d.DocenteID == docenteId);

            if (docente == null || docente.Usuario == null) return null;

            return new DocenteEditarDto
            {
                DocenteID = docente.DocenteID,
                UsuarioID = docente.UsuarioID,
                Username = docente.Usuario.Username,
                Nombres = docente.Usuario.Nombres,
                Apellidos = docente.Usuario.Apellidos,
                Email = docente.Usuario.Email,
                DNI = docente.DNI,
                Especialidad = docente.Especialidad,
                Telefono = docente.Telefono
            };
        }

        public async Task updateDocente(DocenteEditarDto dto)
        {
            var docente = await _appDbContext.Docentes
                .Include(d => d.Usuario)
                .FirstOrDefaultAsync(d => d.DocenteID == dto.DocenteID);

            if (docente != null)
            {
                if (docente.Usuario != null)
                {
                    docente.Usuario.Username = dto.Username;
                    docente.Usuario.Nombres = dto.Nombres;
                    docente.Usuario.Apellidos = dto.Apellidos;
                    docente.Usuario.Email = dto.Email;
                }

                docente.DNI = dto.DNI;
                docente.Especialidad = dto.Especialidad;
                docente.Telefono = dto.Telefono;

                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task deleteDocente(int docenteId)
        {
            var docente = await _appDbContext.Docentes
                .FirstOrDefaultAsync(d => d.DocenteID == docenteId);

            if (docente != null)
            {
                var usuario = await _appDbContext.Usuarios
                    .FirstOrDefaultAsync(u => u.UsuarioID == docente.UsuarioID);

                _appDbContext.Docentes.Remove(docente);
                if (usuario != null)
                {
                    _appDbContext.Usuarios.Remove(usuario);
                }

                await _appDbContext.SaveChangesAsync();
            }
        }

        public async Task<bool> existeUsername(string username, int? ignoreUsuarioId = null)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            return await _appDbContext.Usuarios
                .AnyAsync(u => u.Username.ToLower() == username.Trim().ToLower() && (ignoreUsuarioId == null || u.UsuarioID != ignoreUsuarioId));
        }

        public async Task<bool> existeDniAlumno(string dni, int? ignoreAlumnoId = null)
        {
            if (string.IsNullOrWhiteSpace(dni)) return false;
            return await _appDbContext.Alumnos
                .AnyAsync(a => a.DNI == dni.Trim() && (ignoreAlumnoId == null || a.AlumnoID != ignoreAlumnoId));
        }

        public async Task<bool> existeDniDocente(string dni, int? ignoreDocenteId = null)
        {
            if (string.IsNullOrWhiteSpace(dni)) return false;
            return await _appDbContext.Docentes
                .AnyAsync(d => d.DNI == dni.Trim() && (ignoreDocenteId == null || d.DocenteID != ignoreDocenteId));
        }
    }
}
