using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CompetenciaProgramacion.Models;
using System.Security.Claims;

namespace CompetenciaProgramacion.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Estudiante> _userManager;
        private readonly SignInManager<Estudiante> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<Estudiante> userManager,
            SignInManager<Estudiante> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            var model = new RegistroViewModel();
            ViewBag.Carreras = Carreras.ObtenerCarreras();
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistroViewModel model)
        {
            ViewBag.Carreras = Carreras.ObtenerCarreras();

            if (ModelState.IsValid)
            {
                var user = new Estudiante
                {
                    UserName = model.Email,
                    Email = model.Email,
                    NombreCompleto = model.NombreCompleto,
                    Telefono = model.Telefono,
                    Carrera = model.Carrera,
                    Estado = EstadoSolicitud.Pendiente
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Asignar rol de Participante por defecto
                    if (!await _roleManager.RoleExistsAsync("Participante"))
                        await _roleManager.CreateAsync(new IdentityRole("Participante"));

                    await _userManager.AddToRoleAsync(user, "Participante");

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}