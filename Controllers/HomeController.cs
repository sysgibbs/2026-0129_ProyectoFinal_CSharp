using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IPeliculaService _peliculaService;
        private readonly IFuncionService _funcionService;
        private readonly IPersonaService _personaService;
        private readonly IClienteService _clienteService;
        private readonly IVentaService _ventaService;
        private readonly ApplicationDbContext _context;

        public HomeController(IPeliculaService peliculaService, IFuncionService funcionService,
            IPersonaService personaService, IClienteService clienteService,
            IVentaService ventaService, ApplicationDbContext context)
        {
            _peliculaService = peliculaService;
            _funcionService = funcionService;
            _personaService = personaService;
            _clienteService = clienteService;
            _ventaService = ventaService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var peliculas = await _peliculaService.GetAllAsync();
            var funciones = await _funcionService.GetAllAsync();

            var cartelera = peliculas
                .Where(p => p.Activa)
                .Select(p => new CarteleraViewModel
                {
                    Pelicula = p,
                    Funciones = funciones
                        .Where(f => f.PeliculaId == p.Id && f.Activa && f.FechaHora >= DateTime.Now)
                        .OrderBy(f => f.FechaHora)
                        .ToList()
                })
                .ToList();

            return View(cartelera);
        }

        public async Task<IActionResult> Comprar(int funcionId)
        {
            var funcion = await _funcionService.GetByIdAsync(funcionId);
            if (funcion == null) return NotFound();

            var model = new VentaInvitadoViewModel
            {
                FuncionId = funcion.Id,
                PeliculaTitulo = funcion.Pelicula.Titulo,
                PrecioBase = funcion.PrecioBase
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comprar(VentaInvitadoViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                // 1. Crear o buscar Persona por Email
                var personas = await _personaService.GetAllAsync();
                var persona = personas.FirstOrDefault(p => p.Email == model.Email);

                if (persona == null)
                {
                    persona = new Persona
                    {
                        Nombre = model.Nombre,
                        Apellido = model.Apellido,
                        Email = model.Email,
                        Telefono = model.Telefono
                    };
                    await _personaService.CreateAsync(persona);
                }

                // 2. Crear o buscar Cliente
                var clientes = await _clienteService.GetAllAsync();
                var cliente = clientes.FirstOrDefault(c => c.PersonaId == persona.Id);

                if (cliente == null)
                {
                    cliente = new Cliente { PersonaId = persona.Id, FechaRegistro = DateTime.Now };
                    await _clienteService.CreateAsync(cliente);
                }

                // 3. BUSCAMOS ESPECÍFICAMENTE AL EMPLEADO VIRTUAL "MÁQUINA"
                var maquinaEmpleado = await _context.Empleados
                    .Include(e => e.Persona)
                    .FirstOrDefaultAsync(e => e.Persona.Email == "maquina@cine.com");

                if (maquinaEmpleado == null)
                {
                    throw new Exception("No se encontró el empleado virtual 'maquina@cine.com' en el sistema.");
                }

                // 4. Procesar la Venta
                var venta = await _ventaService.RegistrarVentaAsync(
                    cliente.Id,
                    maquinaEmpleado.Id, // <-- Usamos el ID de la Máquina
                    model.FuncionId,
                    model.AsientosTexto,
                    "Tarjeta (Web)");

                // 5. Redirigir al Ticket
                return RedirectToAction("Ticket", "Ventas", new { id = venta.Id });
            }
            catch (Exception ex)
            {
                // Si el asiento está realmente ocupado o hay otro error, lo muestra aquí
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
    }
}