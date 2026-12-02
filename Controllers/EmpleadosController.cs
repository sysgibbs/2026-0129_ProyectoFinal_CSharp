using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CineMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmpleadosController : Controller
    {
        private readonly IEmpleadoService _empleadoService;
        private readonly IPersonaService _personaService;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmpleadosController(IEmpleadoService empleadoService, IPersonaService personaService, UserManager<ApplicationUser> userManager)
        {
            _empleadoService = empleadoService;
            _personaService = personaService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _empleadoService.GetAllAsync());
        }

        public IActionResult Create()
        {
            return View(new EmpleadoFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmpleadoFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Validar que el correo no exista en Identity
            var existingUser = await _userManager.FindByEmailAsync(model.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Este correo ya está registrado en el sistema.");
                return View(model);
            }

            // 1. Crear la Persona
            var persona = new Persona
            {
                Nombre = model.Nombre,
                Apellido = model.Apellido,
                Cedula = model.Cedula,
                Telefono = model.Telefono,
                Email = model.Email // El email también se guarda en Persona
            };
            await _personaService.CreateAsync(persona);

            // 2. Crear la cuenta de usuario
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
                return View(model);
            }

            // 3. Asignar el Rol seleccionado
            var roleResult = await _userManager.AddToRoleAsync(user, model.Rol);
            if (!roleResult.Succeeded)
            {
                throw new Exception("No se pudo asignar el rol al usuario.");
            }

            // 4. Crear el Empleado
            var empleado = new Empleado
            {
                PersonaId = persona.Id,
                Cargo = model.Cargo,
                ApplicationUserId = user.Id
            };
            await _empleadoService.CreateAsync(empleado);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var empleado = await _empleadoService.GetByIdAsync(id.Value);
            if (empleado == null) return NotFound();

            var user = await _userManager.FindByIdAsync(empleado.ApplicationUserId ?? "");
            var roles = user != null ? await _userManager.GetRolesAsync(user) : new List<string>();

            var model = new EmpleadoFormViewModel
            {
                Id = empleado.Id,
                Nombre = empleado.Persona.Nombre,
                Apellido = empleado.Persona.Apellido,
                Cedula = empleado.Persona.Cedula,
                Telefono = empleado.Persona.Telefono,
                Cargo = empleado.Cargo,
                Email = user?.Email ?? "",
                Rol = roles.FirstOrDefault() ?? "Cajero"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmpleadoFormViewModel model)
        {
            if (id != model.Id) return NotFound();

            ModelState.Remove("Password"); // No validamos contraseña en edición
            if (!ModelState.IsValid) return View(model);

            var empleado = await _empleadoService.GetByIdAsync(id);
            if (empleado == null) return NotFound();

            // Actualizar Persona
            var persona = await _personaService.GetByIdAsync(empleado.PersonaId);
            if (persona != null)
            {
                persona.Nombre = model.Nombre;
                persona.Apellido = model.Apellido;
                persona.Cedula = model.Cedula;
                persona.Telefono = model.Telefono;
                await _personaService.UpdateAsync(persona);
            }

            // Actualizar Empleado
            empleado.Cargo = model.Cargo;
            await _empleadoService.UpdateAsync(empleado);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var empleado = await _empleadoService.GetByIdAsync(id.Value);
            if (empleado == null) return NotFound();
            return View(empleado);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _empleadoService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}