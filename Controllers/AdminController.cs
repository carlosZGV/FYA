using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IE_FYA_Blackboard.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminService _adminService;

        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult> Index()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var metrics = await _adminService.GetDashboardMetrics();
            return View(metrics);
        }

        [HttpGet]
        public async Task<IActionResult> Horarios(int seccionId = 1)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var secciones = await _adminService.GetSecciones();
            ViewBag.Secciones = new SelectList(secciones.Select(s => new {
                SeccionID = s.SeccionID,
                NombreCompleto = (s.Grado != null ? s.Grado.Nombre : "") + " - " + s.Nombre
            }), "SeccionID", "NombreCompleto", seccionId);

            ViewBag.SeccionIdActual = seccionId;

            var horarios = await _adminService.GetHorariosPorSeccion(seccionId);
            return View(horarios);
        }

        [HttpGet]
        public async Task<IActionResult> CrearHorario()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            await CargarCombosHorarioAsync();
            return View(new HorarioCrearDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearHorario(HorarioCrearDto dto)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                await CargarCombosHorarioAsync();
                return View(dto);
            }

            var errorCruce = await _adminService.ValidarConflictoHorario(dto.DocenteID, dto.AulaID, dto.DiaSemana, dto.HoraInicio, dto.HoraFin);
            if (errorCruce != null)
            {
                ModelState.AddModelError("", errorCruce);
                await CargarCombosHorarioAsync();
                return View(dto);
            }

            await _adminService.saveHorario(dto);
            TempData["MensajeExito"] = "Horario asignado correctamente mediante Procedimiento Almacenado.";
            return RedirectToAction(nameof(Horarios));
        }

        [HttpGet]
        public async Task<IActionResult> EditarHorario(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var horarioDto = await _adminService.GetHorarioById(id);
            if (horarioDto == null) return NotFound();

            await CargarCombosHorarioAsync();
            return View(horarioDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarHorario(HorarioEditarDto dto)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                await CargarCombosHorarioAsync();
                return View(dto);
            }

            var errorCruce = await _adminService.ValidarConflictoHorario(dto.DocenteID, dto.AulaID, dto.DiaSemana, dto.HoraInicio, dto.HoraFin, dto.HorarioID);
            if (errorCruce != null)
            {
                ModelState.AddModelError("", errorCruce);
                await CargarCombosHorarioAsync();
                return View(dto);
            }

            await _adminService.updateHorario(dto);
            TempData["MensajeExito"] = "Horario movido y actualizado exitosamente mediante Procedimiento Almacenado.";
            return RedirectToAction(nameof(Horarios));
        }

        [HttpGet]
        public async Task<IActionResult> Matricula()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            await CargarCombosMatriculaAsync();
            ViewBag.Alumnos = await _adminService.GetAlumnosMatriculados();
            return View(new AlumnoMatriculaDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Matricula(AlumnoMatriculaDto dto)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            if (await _adminService.ExisteUsername(dto.Username))
            {
                ModelState.AddModelError("Username", "El usuario login ya se encuentra registrado.");
            }

            if (await _adminService.ExisteDniAlumno(dto.DNI))
            {
                ModelState.AddModelError("DNI", "El DNI ya se encuentra registrado para otro alumno.");
            }

            if (!ModelState.IsValid)
            {
                await CargarCombosMatriculaAsync();
                ViewBag.Alumnos = await _adminService.GetAlumnosMatriculados();
                return View(dto);
            }

            try
            {
                await _adminService.registrarAlumno(dto);
                TempData["MensajeExito"] = "Alumno matriculado exitosamente en el sistema.";
                return RedirectToAction(nameof(Matricula));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al procesar la matrícula. Verifique los datos ingresados.");
                await CargarCombosMatriculaAsync();
                ViewBag.Alumnos = await _adminService.GetAlumnosMatriculados();
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Docentes()
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.Docentes = await _adminService.GetDocentes();
            return View(new DocenteRegistroDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Docentes(DocenteRegistroDto dto)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            if (await _adminService.ExisteUsername(dto.Username))
            {
                ModelState.AddModelError("Username", "El usuario login ya se encuentra registrado.");
            }

            if (await _adminService.ExisteDniDocente(dto.DNI))
            {
                ModelState.AddModelError("DNI", "El DNI ya se encuentra registrado para otro docente.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Docentes = await _adminService.GetDocentes();
                return View(dto);
            }

            try
            {
                await _adminService.registrarDocente(dto);
                TempData["MensajeExito"] = "Nuevo docente registrado exitosamente en la institución.";
                return RedirectToAction(nameof(Docentes));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al registrar al docente. Verifique los datos ingresados.");
                ViewBag.Docentes = await _adminService.GetDocentes();
                return View(dto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditarAlumno(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var dto = await _adminService.GetAlumnoById(id);
            if (dto == null) return NotFound();

            await CargarCombosMatriculaAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarAlumno(AlumnoEditarDto dto)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            if (await _adminService.ExisteUsername(dto.Username, dto.UsuarioID))
            {
                ModelState.AddModelError("Username", "El usuario login ya se encuentra registrado.");
            }

            if (await _adminService.ExisteDniAlumno(dto.DNI, dto.AlumnoID))
            {
                ModelState.AddModelError("DNI", "El DNI ya se encuentra registrado para otro alumno.");
            }

            if (!ModelState.IsValid)
            {
                await CargarCombosMatriculaAsync();
                return View(dto);
            }

            try
            {
                await _adminService.UpdateAlumno(dto);
                TempData["MensajeExito"] = "Datos del alumno actualizados correctamente.";
                return RedirectToAction(nameof(Matricula));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar los datos del alumno.");
                await CargarCombosMatriculaAsync();
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarAlumno(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                await _adminService.DeleteAlumno(id);
                TempData["MensajeExito"] = "Alumno eliminado del sistema correctamente.";
            }
            catch (Exception)
            {
                TempData["MensajeError"] = "No se pudo eliminar el alumno porque tiene registros asociados.";
            }
            return RedirectToAction(nameof(Matricula));
        }

        [HttpGet]
        public async Task<IActionResult> EditarDocente(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            var dto = await _adminService.GetDocenteById(id);
            if (dto == null) return NotFound();

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarDocente(DocenteEditarDto dto)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            if (await _adminService.ExisteUsername(dto.Username, dto.UsuarioID))
            {
                ModelState.AddModelError("Username", "El usuario login ya se encuentra registrado.");
            }

            if (await _adminService.ExisteDniDocente(dto.DNI, dto.DocenteID))
            {
                ModelState.AddModelError("DNI", "El DNI ya se encuentra registrado para otro docente.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                await _adminService.UpdateDocente(dto);
                TempData["MensajeExito"] = "Datos del docente actualizados correctamente.";
                return RedirectToAction(nameof(Docentes));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Ocurrió un error al actualizar los datos del docente.");
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarDocente(int id)
        {
            if (!EsAdmin()) return RedirectToAction("Login", "Account");

            try
            {
                await _adminService.DeleteDocente(id);
                TempData["MensajeExito"] = "Docente eliminado del sistema correctamente.";
            }
            catch (Exception)
            {
                TempData["MensajeError"] = "No se pudo eliminar el docente porque tiene registros asociados.";
            }
            return RedirectToAction(nameof(Docentes));
        }

        private bool EsAdmin()
        {
            return HttpContext.Session.GetInt32("UsuarioRol") == 1;
        }

        private async Task CargarCombosHorarioAsync()
        {
            var docentes = await _adminService.GetDocentes();
            ViewBag.Docentes = new SelectList(docentes.Select(d => new {
                DocenteID = d.DocenteID,
                NombreCompleto = "Prof. " + (d.Usuario != null ? d.Usuario.Nombres + " " + d.Usuario.Apellidos : "") + " (" + d.Especialidad + ")"
            }), "DocenteID", "NombreCompleto");

            var cursos = await _adminService.GetCursos();
            ViewBag.Cursos = new SelectList(cursos, "CursoID", "Nombre");

            var aulas = await _adminService.GetAulas();
            ViewBag.Aulas = new SelectList(aulas, "AulaID", "Codigo");

            ViewBag.Dias = new SelectList(new[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes" });
        }

        private async Task CargarCombosMatriculaAsync()
        {
            var grados = await _adminService.GetGrados();
            ViewBag.Grados = new SelectList(grados, "GradoID", "Nombre");

            var secciones = await _adminService.GetSecciones();
            ViewBag.Secciones = new SelectList(secciones.Select(s => new {
                SeccionID = s.SeccionID,
                NombreCompleto = (s.Grado != null ? s.Grado.Nombre : "") + " - " + s.Nombre
            }), "SeccionID", "NombreCompleto");
        }
    }
}
