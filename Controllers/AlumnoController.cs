using IE_FYA_Blackboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace IE_FYA_Blackboard.Controllers
{
    public class AlumnoController : Controller
    {
        private readonly AlumnoService _alumnoService;

        public AlumnoController(AlumnoService alumnoService)
        {
            _alumnoService = alumnoService;
        }

        public async Task<IActionResult> Index()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var dashboard = await _alumnoService.ObtenerDashboard(usuarioId.Value);

            if (dashboard == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // NOTAS
            var notas = await _alumnoService.ObtenerNotas(dashboard.AlumnoID);
            ViewBag.Notas = notas;

            // ASISTENCIAS
            var asistencias = await _alumnoService.ObtenerAsistencias(dashboard.AlumnoID);
            ViewBag.Asistencias = asistencias;

            // Mantener el dashboard como modelo de la vista
            return View(dashboard);
        }
    }
}