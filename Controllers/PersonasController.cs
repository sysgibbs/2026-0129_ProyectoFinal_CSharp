using CineMVC.Models;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMVC.Controllers
{
    [Authorize(Roles = "Admin,Cajero")]
    public class PersonasController : Controller
    {
        private readonly IPersonaService _personaService;
        private readonly IClienteService _clienteService;
        private readonly IEmpleadoService _empleadoService;

        public PersonasController(IPersonaService personaService, IClienteService clienteService, IEmpleadoService empleadoService)
        {
            _personaService = personaService;
            _clienteService = clienteService;
            _empleadoService = empleadoService;
        }

        public async Task<IActionResult> Index()
        {
            var personas = await _personaService.GetAllAsync();
            var clientes = await _clienteService.GetAllAsync();
            var empleados = await _empleadoService.GetAllAsync();

            // Listas para que la vista sepa quién tiene qué rol
            ViewBag.ClientesIds = clientes.Select(c => c.PersonaId).ToList();
            ViewBag.EmpleadosIds = empleados.Select(e => e.PersonaId).ToList();

            return View(personas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var persona = await _personaService.GetByIdAsync(id.Value);
            if (persona == null) return NotFound();

            var clientes = await _clienteService.GetAllAsync();
            var empleados = await _empleadoService.GetAllAsync();

            ViewBag.EsCliente = clientes.Any(c => c.PersonaId == id);
            ViewBag.EsEmpleado = empleados.Any(e => e.PersonaId == id);

            return View(persona);
        }

        public IActionResult Create()
        {
            return View(new PersonaFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PersonaFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Validar cédula duplicada
            var personas = await _personaService.GetAllAsync();
            if (!string.IsNullOrEmpty(model.Cedula) && personas.Any(p => p.Cedula == model.Cedula))
            {
                ModelState.AddModelError("Cedula", "Ya existe una persona con esta cédula.");
                return View(model);
            }

            // Crear la Persona
            var persona = new Persona
            {
                Nombre = model.Nombre,
                Apellido = model.Apellido,
                Cedula = model.Cedula,
                Email = model.Email,
                Telefono = model.Telefono
            };
            await _personaService.CreateAsync(persona);

            // Asignar el Rol
            if (model.Rol == "Cliente")
            {
                var cliente = new Cliente { PersonaId = persona.Id, FechaRegistro = DateTime.Now };
                await _clienteService.CreateAsync(cliente);
            }
            else if (model.Rol == "Cajero")
            {
                var empleado = new Empleado { PersonaId = persona.Id, Cargo = "Cajero" };
                await _empleadoService.CreateAsync(empleado);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var persona = await _personaService.GetByIdAsync(id.Value);
            if (persona == null) return NotFound();

            // Verificamos su rol para que el dropdown salga seleccionado correctamente
            var clientes = await _clienteService.GetAllAsync();
            var empleados = await _empleadoService.GetAllAsync();
            var esEmpleado = empleados.Any(e => e.PersonaId == id);

            var model = new PersonaFormViewModel
            {
                Id = persona.Id,
                Nombre = persona.Nombre,
                Apellido = persona.Apellido,
                Cedula = persona.Cedula,
                Email = persona.Email,
                Telefono = persona.Telefono,
                Rol = esEmpleado ? "Cajero" : "Cliente" // Asignamos el rol actual
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PersonaFormViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var persona = await _personaService.GetByIdAsync(id);
            if (persona == null) return NotFound();

            // Actualizamos datos básicos
            persona.Nombre = model.Nombre;
            persona.Apellido = model.Apellido;
            persona.Cedula = model.Cedula;
            persona.Email = model.Email;
            persona.Telefono = model.Telefono;
            await _personaService.UpdateAsync(persona);

            // Lógica para agregar el nuevo rol si se cambió
            var clientes = await _clienteService.GetAllAsync();
            var empleados = await _empleadoService.GetAllAsync();
            var esCliente = clientes.Any(c => c.PersonaId == id);
            var esEmpleado = empleados.Any(e => e.PersonaId == id);

            try
            {
                if (model.Rol == "Cliente" && !esCliente)
                {
                    var nuevoCliente = new Cliente { PersonaId = id, FechaRegistro = DateTime.Now };
                    await _clienteService.CreateAsync(nuevoCliente);
                }
                else if (model.Rol == "Cajero" && !esEmpleado)
                {
                    var nuevoEmpleado = new Empleado { PersonaId = id, Cargo = "Cajero" };
                    await _empleadoService.CreateAsync(nuevoEmpleado);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "No se pudo cambiar el rol porque la persona tiene registros activos asociados a su rol anterior.");
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var persona = await _personaService.GetByIdAsync(id.Value);
            if (persona == null) return NotFound();
            return View(persona);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _personaService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}