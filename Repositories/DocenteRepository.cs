using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class DocenteRepository : IDocenteRepository
    {
        private readonly AppDbContext _context;

        public DocenteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int?> ObtenerDocenteIdPorUsuarioId(int usuarioId)
        {
            return await _context.Docentes
                .Where(d => d.UsuarioID == usuarioId)
                .Select(d => (int?)d.DocenteID)
                .FirstOrDefaultAsync();
        }

        public async Task<List<CursoAsignadoDto>> ObtenerCursosAsignados(int docenteId)
        {
            return await _context.AsignacionesDocente
                .Where(a => a.DocenteID == docenteId)
                .Select(a => new CursoAsignadoDto
                {
                    AsignacionID = a.AsignacionID,
                    CursoID = a.CursoID,
                    CursoNombre = a.Curso!.Nombre,
                    SeccionID = a.SeccionID,
                    SeccionNombre = a.Seccion!.Nombre,
                    GradoNombre = a.Seccion.Grado!.Nombre,

                    CantidadAlumnos = _context.Alumnos
                        .Count(al => al.SeccionID == a.SeccionID),

                    Horario = string.Join(", ",
                        a.Horarios.Select(h =>
                            h.DiaSemana + " " +
                            h.HoraInicio.ToString(@"hh\:mm") + " - " +
                            h.HoraFin.ToString(@"hh\:mm"))),

                    Aula = a.Horarios
                        .Select(h => h.Aula!.Codigo)
                        .FirstOrDefault() ?? "Sin aula"
                })
                .ToListAsync();
        }
    }
}