using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Models;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class ComunicadoRepository : IComunicadoRepository
    {
        private readonly AppDbContext _context;

        public ComunicadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> DocenteTieneSeccion(
            int docenteId,
            int seccionId)
        {
            return await _context.AsignacionesDocente.AnyAsync(a =>
                a.DocenteID == docenteId &&
                a.SeccionID == seccionId);
        }

        public async Task<ComunicadosViewDto?> ObtenerVista(
            int docenteId,
            int seccionId)
        {
            var seccion = await _context.AsignacionesDocente
                .Where(a =>
                    a.DocenteID == docenteId &&
                    a.SeccionID == seccionId)
                .Select(a => new
                {
                    a.SeccionID,
                    GradoNombre = a.Seccion!.Grado!.Nombre,
                    SeccionNombre = a.Seccion.Nombre
                })
                .FirstOrDefaultAsync();

            if (seccion == null)
            {
                return null;
            }

            var comunicados = await _context.Comunicados
                .Where(c =>
                    c.DocenteID == docenteId &&
                    c.SeccionID == seccionId)
                .OrderByDescending(c => c.FechaPublicacion)
                .Select(c => new ComunicadoDto
                {
                    ComunicadoID = c.ComunicadoID,
                    Titulo = c.Titulo,
                    Contenido = c.Contenido,
                    EsImportante = c.EsImportante,
                    FechaPublicacion = c.FechaPublicacion,
                    FechaExpiracion = c.FechaExpiracion,
                    Activo = c.Activo
                })
                .ToListAsync();

            return new ComunicadosViewDto
            {
                SeccionID = seccion.SeccionID,

                GradoSeccion =
                    seccion.GradoNombre + " - " +
                    seccion.SeccionNombre,

                NuevoComunicado = new CrearComunicadoDto
                {
                    SeccionID = seccion.SeccionID
                },

                Comunicados = comunicados
            };
        }

        public async Task CrearComunicado(Comunicado comunicado)
        {
            _context.Comunicados.Add(comunicado);
            await _context.SaveChangesAsync();
        }

        public async Task<Comunicado?> ObtenerComunicado(
            int comunicadoId,
            int docenteId)
        {
            return await _context.Comunicados
                .FirstOrDefaultAsync(c =>
                    c.ComunicadoID == comunicadoId &&
                    c.DocenteID == docenteId);
        }

        public async Task GuardarCambios()
        {
            await _context.SaveChangesAsync();
        }
    }
}
