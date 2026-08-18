using IE_FYA_Blackboard.Dtos.Docente;
using IE_FYA_Blackboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace IE_FYA_Blackboard.Controllers
{
    public class DocenteController : Controller
    {
        
        private readonly IDocenteService _docenteService;
        private readonly IAsistenciaService _asistenciaService;
        private readonly IEvaluacionService _evaluacionService;
        private readonly INotaService _notaService;
        private readonly ILimpiezaService _limpiezaService;
        private readonly IComunicadoService _comunicadoService;
        private readonly IConductaService _conductaService;

        public DocenteController(IDocenteService docenteService, IAsistenciaService asistenciaService, IEvaluacionService evaluacionService, INotaService notaService, ILimpiezaService limpiezaService, IComunicadoService comunicadoService, IConductaService conductaService)
        {
            _docenteService = docenteService;
            _asistenciaService = asistenciaService;
            _evaluacionService = evaluacionService;
            _notaService = notaService;
            _limpiezaService = limpiezaService;
            _comunicadoService = comunicadoService;
            _conductaService = conductaService;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UsuarioRol") != 2)
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        public async Task<IActionResult> Cursos()
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cursos =
                await _docenteService.ObtenerCursosAsignados(usuarioId.Value);

            return View(cursos);
        }

        [HttpGet]
        public async Task<IActionResult> Asistencia(int asignacionId, DateOnly? fecha)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var fechaSeleccionada =
                fecha ?? DateOnly.FromDateTime(DateTime.Today);

            var model = await _asistenciaService.ObtenerListaClase(
                usuarioId.Value,
                asignacionId,
                fechaSeleccionada);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarAsistencia(RegistrarAsistenciaDto dto)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                return View("Asistencia", dto);
            }

            var guardado = await _asistenciaService.GuardarAsistencias(
                usuarioId.Value,
                dto);

            if (!guardado)
            {
                return Forbid();
            }

            var presentes = dto.Alumnos.Count(a => a.Estado == "Presente");
            var tardanzas = dto.Alumnos.Count(a => a.Estado == "Tardanza");
            var ausentes = dto.Alumnos.Count(a => a.Estado == "Ausente");
            var justificados = dto.Alumnos.Count(a => a.Estado == "Justificado");

            TempData["Mensaje"] =
                $"Asistencia del {dto.Fecha:dd/MM/yyyy} guardada correctamente.";

            TempData["ResumenAsistencia"] =
                $"Presentes: {presentes} | Tardanzas: {tardanzas} | " +
                $"Ausentes: {ausentes} | Justificados: {justificados}";

            return RedirectToAction(
                nameof(Asistencia),
                new
                {
                    asignacionId = dto.AsignacionID,
                    fecha = dto.Fecha.ToString("yyyy-MM-dd")
                });
        }

        [HttpGet]
        public async Task<IActionResult> Evaluaciones(int asignacionId)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _evaluacionService.ObtenerEvaluaciones(
                usuarioId.Value,
                asignacionId);

            if (model == null)
            {
                return NotFound();
            }

            return View("Evaluaciones", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearEvaluacion(
            EvaluacionesViewDto model)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                var vista = await _evaluacionService.ObtenerEvaluaciones(
                    usuarioId.Value,
                    model.NuevaEvaluacion.AsignacionID);

                if (vista == null)
                {
                    return NotFound();
                }

                vista.NuevaEvaluacion = model.NuevaEvaluacion;
                return View("Evaluaciones", vista);
            }

            var resultado = await _evaluacionService.CrearEvaluacion(
                usuarioId.Value,
                model.NuevaEvaluacion);

            if (!resultado.Exito)
            {
                TempData["Error"] = resultado.Mensaje;
            }
            else
            {
                TempData["Mensaje"] = resultado.Mensaje;
            }

            return RedirectToAction(
                nameof(Evaluaciones),
                new
                {
                    asignacionId = model.NuevaEvaluacion.AsignacionID
                });
        }
        [HttpGet]
        public async Task<IActionResult> Notas(int evaluacionId)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _notaService.ObtenerRegistroNotas(
                usuarioId.Value,
                evaluacionId);

            if (model == null)
            {
                return NotFound();
            }

            return View("Notas", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarNotas(
            RegistroNotasViewDto model)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                var vista = await _notaService.ObtenerRegistroNotas(
                    usuarioId.Value,
                    model.EvaluacionID);

                if (vista == null)
                {
                    return NotFound();
                }

                for (var i = 0; i < vista.Alumnos.Count; i++)
                {
                    var notaEnviada = model.Alumnos
                        .FirstOrDefault(a =>
                            a.AlumnoID == vista.Alumnos[i].AlumnoID);

                    if (notaEnviada != null)
                    {
                        vista.Alumnos[i].NotaEvaluacion =
                            notaEnviada.NotaEvaluacion;

                        vista.Alumnos[i].Observacion =
                            notaEnviada.Observacion;
                    }
                }

                return View("Notas", vista);
            }

            var guardado = await _notaService.GuardarNotas(
                usuarioId.Value,
                model);

            if (!guardado)
            {
                return Forbid();
            }

            TempData["Mensaje"] = "Notas guardadas correctamente.";

            return RedirectToAction(
                nameof(Notas),
                new
                {
                    evaluacionId = model.EvaluacionID
                });
        }

        [HttpGet]
        public async Task<IActionResult> Limpieza(int seccionId, DateOnly? fecha)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var fechaSeleccionada =
                fecha ?? DateOnly.FromDateTime(DateTime.Today);

            var model = await _limpiezaService.ObtenerVista(
                usuarioId.Value,
                seccionId,
                fechaSeleccionada);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarTurnoLimpieza(LimpiezaViewDto model)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resultado = await _limpiezaService.GuardarTurno(
                usuarioId.Value,
                model);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Mensaje;

            return RedirectToAction(
                nameof(Limpieza),
                new
                {
                    seccionId = model.SeccionID,
                    fecha = model.Fecha.ToString("yyyy-MM-dd")
                });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarLimpiezaAleatoria(
            int seccionId,
            DateOnly fecha)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _limpiezaService.ObtenerVista(
                usuarioId.Value,
                seccionId,
                fecha);

            if (model == null)
            {
                return NotFound();
            }

            model.AlumnosSeleccionados =
                await _limpiezaService.GenerarAleatorio(
                    usuarioId.Value,
                    seccionId);

            return View("Limpieza", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarTurnoLimpieza(
            int turnoId,
            int seccionId,
            string estado,
            string? observacion)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resultado = await _limpiezaService.ActualizarEstado(
                usuarioId.Value,
                turnoId,
                estado,
                observacion);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Mensaje;

            return RedirectToAction(
                nameof(Limpieza),
                new { seccionId });
        }

        [HttpGet]
        public async Task<IActionResult> Comunicados(int seccionId)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _comunicadoService.ObtenerVista(
                usuarioId.Value,
                seccionId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearComunicado(
            ComunicadosViewDto model)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                var vista = await _comunicadoService.ObtenerVista(
                    usuarioId.Value,
                    model.NuevoComunicado.SeccionID);

                if (vista == null)
                {
                    return NotFound();
                }

                vista.NuevoComunicado = model.NuevoComunicado;

                return View("Comunicados", vista);
            }

            var resultado = await _comunicadoService.CrearComunicado(
                usuarioId.Value,
                model.NuevoComunicado);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Mensaje;

            return RedirectToAction(
                nameof(Comunicados),
                new
                {
                    seccionId = model.NuevoComunicado.SeccionID
                });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoComunicado(
            int comunicadoId,
            int seccionId)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var resultado = await _comunicadoService.CambiarEstado(
                usuarioId.Value,
                comunicadoId);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Mensaje;

            return RedirectToAction(
                nameof(Comunicados),
                new { seccionId });
        }

        [HttpGet]
        public async Task<IActionResult> Conducta(int asignacionId)
        {
            var rolId = HttpContext.Session.GetInt32("UsuarioRol");
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (rolId != 2 || usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = await _conductaService.ObtenerVista(
                usuarioId.Value,
                asignacionId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearAnotacion(
            ConductaViewDto model)
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioID");

            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                var vista = await _conductaService.ObtenerVista(
                    usuarioId.Value,
                    model.NuevaAnotacion.AsignacionID);

                if (vista == null)
                {
                    return NotFound();
                }

                vista.NuevaAnotacion = model.NuevaAnotacion;

                return View("Conducta", vista);
            }

            var resultado = await _conductaService.CrearAnotacion(
                usuarioId.Value,
                model.NuevaAnotacion);

            TempData[resultado.Exito ? "Mensaje" : "Error"] =
                resultado.Mensaje;

            return RedirectToAction(
                nameof(Conducta),
                new
                {
                    asignacionId = model.NuevaAnotacion.AsignacionID
                });
        }
    }
}
