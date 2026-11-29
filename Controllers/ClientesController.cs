using CineMVC.Models;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMVC.Controllers
{
    [Authorize(Roles = "Admin,Cajero")]
    public class ClientesController : Controller
    {
        private readonly IClienteService _clienteService;
        private readonly IPersonaService _personaService;

        public ClientesController(IClienteService clienteService, IPersonaService personaService)
        {
            _clienteService = clienteService;
            _personaService = personaService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _clienteService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _clienteService.GetByIdAsync(id.Value);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        public IActionResult Create()
        {
            return View(new ClienteFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Validar cédula duplicada
            if (!string.IsNullOrEmpty(model.Cedula))
            {
                var personas = await _personaService.GetAllAsync();
                if (personas.Any(p => p.Cedula == model.Cedula))
                {
                    ModelState.AddModelError("Cedula", "Ya existe una persona con esta cédula.");
                    return View(model);
                }
            }

            // 1. Crear la Persona
            var persona = new Persona
            {
                Nombre = model.Nombre,
                Apellido = model.Apellido,
                Cedula = model.Cedula,
                Email = model.Email,
                Telefono = model.Telefono
            };
            await _personaService.CreateAsync(persona);

            // 2. Crear el Cliente
            var cliente = new Cliente { PersonaId = persona.Id, FechaRegistro = DateTime.Now };
            await _clienteService.CreateAsync(cliente);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _clienteService.GetByIdAsync(id.Value);
            if (cliente == null) return NotFound();

            var model = new ClienteFormViewModel
            {
                Id = cliente.Id,
                Nombre = cliente.Persona?.Nombre ?? "",
                Apellido = cliente.Persona?.Apellido ?? "",
                Cedula = cliente.Persona?.Cedula,
                Email = cliente.Persona?.Email,
                Telefono = cliente.Persona?.Telefono
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteFormViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var cliente = await _clienteService.GetByIdAsync(id);
            if (cliente == null) return NotFound();

            
            var persona = await _personaService.GetByIdAsync(cliente.PersonaId);
            if (persona != null)
            {
                persona.Nombre = model.Nombre;
                persona.Apellido = model.Apellido;
                persona.Cedula = model.Cedula;
                persona.Email = model.Email;
                persona.Telefono = model.Telefono;
                await _personaService.UpdateAsync(persona);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _clienteService.GetByIdAsync(id.Value);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _clienteService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}