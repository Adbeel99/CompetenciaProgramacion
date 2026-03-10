using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CompetenciaProgramacion.Models;
using CompetenciaProgramacion.Data;

namespace CompetenciaProgramacion.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<Estudiante> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(UserManager<Estudiante> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // GET: Admin/Solicitudes
        public async Task<IActionResult> Solicitudes()
        {
            var estudiantes = await _userManager.Users
                .OrderByDescending(e => e.FechaRegistro)
                .ToListAsync();

            var viewModel = new List<AdministracionViewModel>();

            foreach (var estudiante in estudiantes)
            {
                var roles = await _userManager.GetRolesAsync(estudiante);

                // Solo mostrar participantes, no administradores
                if (roles.Contains("Participante"))
                {
                    viewModel.Add(new AdministracionViewModel
                    {
                        Id = estudiante.Id,
                        NombreCompleto = estudiante.NombreCompleto,
                        Email = estudiante.Email ?? string.Empty,
                        Telefono = estudiante.Telefono,
                        Carrera = estudiante.Carrera,
                        Estado = estudiante.Estado,
                        FechaRegistro = estudiante.FechaRegistro,
                        ComentarioAdmin = estudiante.ComentarioAdmin,
                        Roles = roles
                    });
                }
            }

            return View(viewModel);
        }

        // POST: Admin/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado([FromBody] CambioEstadoViewModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.UsuarioId))
            {
                return Json(new { success = false, message = "Datos inválidos" });
            }

            var usuario = await _userManager.FindByIdAsync(model.UsuarioId);
            if (usuario == null)
            {
                return Json(new { success = false, message = "Usuario no encontrado" });
            }

            usuario.Estado = model.NuevoEstado;
            usuario.ComentarioAdmin = model.Comentario;

            var result = await _userManager.UpdateAsync(usuario);

            if (result.Succeeded)
            {
                return Json(new
                {
                    success = true,
                    message = $"Solicitud {(model.NuevoEstado == EstadoSolicitud.Aprobado ? "aprobada" : "rechazada")} correctamente"
                });
            }

            return Json(new { success = false, message = "Error al actualizar el estado" });
        }

        // GET: Admin/Detalle/{id}
        public async Task<IActionResult> Detalle(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(usuario);

            var viewModel = new AdministracionViewModel
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Telefono = usuario.Telefono,
                Carrera = usuario.Carrera,
                Estado = usuario.Estado,
                FechaRegistro = usuario.FechaRegistro,
                ComentarioAdmin = usuario.ComentarioAdmin,
                Roles = roles
            };

            return View(viewModel);
        }
    }
}