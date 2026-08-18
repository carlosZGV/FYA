using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;


namespace IE_FYA_Blackboard.Repositories
{
    public class EvaluacionRepository : IEvaluacionRepository
    {
        private readonly AppDbContext _context;

        public EvaluacionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DocenteTieneAsignacion(
            int docenteId,
            int asignacionId)
        {
            return await _context.AsignacionesDocente.AnyAsync(a =>
                a.AsignacionID == asignacionId &&
                a.DocenteID == docenteId);
        }

        public async Task<EvaluacionesViewDto?> ObtenerEvaluaciones(
            int docenteId,
            int asignacionId)
        {
            var asignacion = await _context.AsignacionesDocente
                .Where(a =>
                    a.AsignacionID == asignacionId &&
                    a.DocenteID == docenteId)
                .Select(a => new
                {
                    a.AsignacionID,
                    CursoNombre = a.Curso!.Nombre,
                    GradoNombre = a.Seccion!.Grado!.Nombre,
                    SeccionNombre = a.Seccion.Nombre
                })
                .FirstOrDefaultAsync();

            if (asignacion == null)
            {
                return null;
            }

            var evaluaciones = await _context.Evaluaciones
                .Where(e => e.AsignacionID == asignacionId)
                .OrderBy(e => e.Bimestre)
                .ThenBy(e => e.Fecha)
                .Select(e => new EvaluacionDto
                {
                    EvaluacionID = e.EvaluacionID,
                    AsignacionID = e.AsignacionID,
                    Nombre = e.Nombre,
                    Tipo = e.Tipo,
                    Bimestre = e.Bimestre,
                    Peso = e.Peso,
                    Fecha = e.Fecha,
                    CantidadNotasRegistradas = e.Notas.Count
                })
                .ToListAsync();

            return new EvaluacionesViewDto
            {
                AsignacionID = asignacion.AsignacionID,
                CursoNombre = asignacion.CursoNombre,
                GradoSeccion =
                    asignacion.GradoNombre + " - " + asignacion.SeccionNombre,

                NuevaEvaluacion = new CrearEvaluacionDto
                {
                    AsignacionID = asignacion.AsignacionID,
                    Bimestre = 1,
                    Fecha = DateOnly.FromDateTime(DateTime.Today)
                },

                Evaluaciones = evaluaciones
            };
        }

        public async Task<decimal> ObtenerPesoAcumulado(
            int asignacionId,
            int bimestre)
        {
            return await _context.Evaluaciones
                .Where(e =>
                    e.AsignacionID == asignacionId &&
                    e.Bimestre == bimestre)
                .SumAsync(e => (decimal?)e.Peso) ?? 0;
        }

        public async Task CrearEvaluacion(Evaluacion evaluacion)
        {
            _context.Evaluaciones.Add(evaluacion);
            await _context.SaveChangesAsync();
        }
    }
}
