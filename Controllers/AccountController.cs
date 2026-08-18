using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Services;
using Microsoft.AspNetCore.Mvc;

namespace IE_FYA_Blackboard.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UsuarioNombre") != null)
            {
                var rolId = HttpContext.Session.GetInt32("UsuarioRol");
                if (rolId == 1) return RedirectToAction("Index", "Admin");
                if (rolId == 2) return RedirectToAction("Index", "Docente");
                if (rolId == 3) return RedirectToAction("Index", "Alumno");
            }

            return View(new LoginDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var usuario = await _authService.ValidarCredenciales(dto);
            if (usuario == null)
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos. Verifique sus credenciales.");
                return View(dto);
            }

            HttpContext.Session.SetInt32("UsuarioID", usuario.UsuarioID);
            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombres + " " + usuario.Apellidos);
            HttpContext.Session.SetInt32("UsuarioRol", usuario.RolID);
            HttpContext.Session.SetString("NombreRol", usuario.Rol != null ? usuario.Rol.Nombre : "Usuario");

            if (usuario.RolID == 1)
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (usuario.RolID == 2)
            {
                return RedirectToAction("Index", "Docente");
            }
            else if (usuario.RolID == 3)
            {
                return RedirectToAction("Index", "Alumno");
            }

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
