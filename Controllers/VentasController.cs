using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Controllers
{
    // AUTORIZACIÓN POR ROLES (RF-02): Restringe el acceso a taquilla únicamente a Admin y Cajero.
    [Authorize(Roles = "Admin,Cajero")]
    public class VentasController : Controller
    {
        // INYECCIÓN DE DEPENDENCIAS (Principio DIP - "D" de SOLID):
        // El controlador depende de interfaces (contratos) y no de las clases concretas de servicio.
        private readonly IVentaService _ventaService;
        private readonly IClienteService _clienteService;
        private readonly IFuncionService _funcionService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VentasController(
            IVentaService ventaService,
            IClienteService clienteService,
            IFuncionService funcionService,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _ventaService = ventaService;
            _clienteService = clienteService;
            _funcionService = funcionService;
            _context = context;
            _userManager = userManager;
        }

        // GET: /Ventas -> Lista el historial completo delegando la consulta a IVentaService (RF-13)
        public async Task<IActionResult> Index()
        {
            return View(await _ventaService.GetAllAsync());
        }

        // GET: /Ventas/Create -> Carga los desplegables de clientes y funciones activas en el ViewModel
        public async Task<IActionResult> Create()
        {
            var viewModel = new VentaFormViewModel
            {
                ClientesDisponibles = await ObtenerClientesAsync(),
                FuncionesDisponibles = await ObtenerFuncionesAsync()
            };
            return View(viewModel);
        }

        // POST: /Ventas/Create -> Procesa una venta presencial en taquilla (RF-09)
        [HttpPost]
        [ValidateAntiForgeryToken] // Protección contra ataques CSRF (RNF-02)
        public async Task<IActionResult> Create(VentaFormViewModel model) // ViewModel evita overposting (RNF-03)
        {
            // Si fallan las DataAnnotations (ej. asientos vacíos), recarga listas y devuelve el formulario
            if (!ModelState.IsValid)
            {
                model.ClientesDisponibles = await ObtenerClientesAsync();
                model.FuncionesDisponibles = await ObtenerFuncionesAsync();
                return View(model);
            }

            try
            {
                // 1. IDENTIFICACIÓN DE SESIÓN: Obtiene la cuenta Identity del usuario autenticado
                var user = await _userManager.GetUserAsync(User);
                if (user == null) throw new Exception("Usuario no autenticado.");

                // 2. VÍNCULO CON EMPLEADO: Busca el registro en Empleados asociado a esa cuenta (ApplicationUserId)
                var empleado = await _context.Empleados
                    .FirstOrDefaultAsync(e => e.ApplicationUserId == user.Id);

                // Regla RF-09: Si la cuenta no está vinculada a un empleado (ej. baja parcial), rechaza la venta
                if (empleado == null)
                {
                    throw new Exception("El usuario logueado no está vinculado a un empleado.");
                }

                // 3. DELEGACIÓN DE NEGOCIO (Principio SRP - "S" de SOLID):
                // El controlador no calcula montos ni valida asientos; delega la transacción a IVentaService
                var venta = await _ventaService.RegistrarVentaAsync(
                    model.ClienteId,
                    empleado.Id,
                    model.FuncionId,
                    model.AsientosTexto,
                    model.MetodoPago);

                // 4. Redirige inmediatamente a la vista de impresión del comprobante
                return RedirectToAction(nameof(Ticket), new { id = venta.Id });
            }
            catch (Exception ex)
            {
                // Captura excepciones de negocio (ej. asiento ya ocupado en SQL Server) y las muestra en pantalla
                ModelState.AddModelError("", ex.Message);
                model.ClientesDisponibles = await ObtenerClientesAsync();
                model.FuncionesDisponibles = await ObtenerFuncionesAsync();
                return View(model);
            }
        }

        // GET: /Ventas/Ticket/5 -> Renderiza el ticket imprimible (RF-11)
        // [AllowAnonymous] permite que compradores públicos vean su ticket sin iniciar sesión
        [AllowAnonymous]
        public async Task<IActionResult> Ticket(int id)
        {
            // Eager Loading encadenado: carga Cliente, Empleado, Entradas, Función, Película y Sala en una consulta
            var venta = await _context.Ventas
                .Include(v => v.Cliente).ThenInclude(c => c.Persona)
                .Include(v => v.Empleado).ThenInclude(e => e.Persona)
                .Include(v => v.Entradas).ThenInclude(en => en.Funcion).ThenInclude(f => f.Pelicula)
                .Include(v => v.Entradas).ThenInclude(en => en.Funcion).ThenInclude(f => f.Sala)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();

            return View(venta);
        }

        // Métodos auxiliares privados para poblar los <select> de clientes y funciones activas
        private async Task<IEnumerable<SelectListItem>> ObtenerClientesAsync()
        {
            var clientes = await _clienteService.GetAllAsync();
            return clientes.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.Persona.Nombre} {c.Persona.Apellido}"
            });
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerFuncionesAsync()
        {
            var funciones = await _funcionService.GetAllAsync();
            return funciones
                .Where(f => f.Activa)
                .Select(f => new SelectListItem
                {
                    Value = f.Id.ToString(),
                    Text = $"{f.Pelicula.Titulo} - {f.Sala.Nombre} - {f.FechaHora:dd/MM hh:mm tt}"
                });
        }
    }
}