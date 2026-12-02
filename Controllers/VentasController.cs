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
    [Authorize(Roles = "Admin,Cajero")]
    public class VentasController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IClienteService _clienteService;
        private readonly IFuncionService _funcionService;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VentasController(IVentaService ventaService, IClienteService clienteService,
            IFuncionService funcionService, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _ventaService = ventaService;
            _clienteService = clienteService;
            _funcionService = funcionService;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _ventaService.GetAllAsync());
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new VentaFormViewModel
            {
                ClientesDisponibles = await ObtenerClientesAsync(),
                FuncionesDisponibles = await ObtenerFuncionesAsync()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VentaFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ClientesDisponibles = await ObtenerClientesAsync();
                model.FuncionesDisponibles = await ObtenerFuncionesAsync();
                return View(model);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null) throw new Exception("Usuario no autenticado.");

                // Buscamos el empleado EXACTAMENTE vinculado a tu cuenta
                var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.ApplicationUserId == user.Id);

                if (empleado == null)
                {
                    throw new Exception("El usuario logueado no está vinculado a un empleado.");
                }

                var venta = await _ventaService.RegistrarVentaAsync(
                    model.ClienteId,
                    empleado.Id,
                    model.FuncionId,
                    model.AsientosTexto,
                    model.MetodoPago);

                return RedirectToAction(nameof(Ticket), new { id = venta.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                model.ClientesDisponibles = await ObtenerClientesAsync();
                model.FuncionesDisponibles = await ObtenerFuncionesAsync();
                return View(model);
            }
        }

        // Mostrar el ticket
        [AllowAnonymous]
        public async Task<IActionResult> Ticket(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente).ThenInclude(c => c.Persona)
                .Include(v => v.Empleado).ThenInclude(e => e.Persona)
                .Include(v => v.Entradas).ThenInclude(en => en.Funcion).ThenInclude(f => f.Pelicula)
                .Include(v => v.Entradas).ThenInclude(en => en.Funcion).ThenInclude(f => f.Sala)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null) return NotFound();

            return View(venta);
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerClientesAsync()
        {
            var clientes = await _clienteService.GetAllAsync();
            return clientes.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = $"{c.Persona.Nombre} {c.Persona.Apellido}" });
        }

        private async Task<IEnumerable<SelectListItem>> ObtenerFuncionesAsync()
        {
            var funciones = await _funcionService.GetAllAsync();
            return funciones.Where(f => f.Activa).Select(f => new SelectListItem
            {
                Value = f.Id.ToString(),
                Text = $"{f.Pelicula.Titulo} - {f.Sala.Nombre} - {f.FechaHora:dd/MM hh:mm tt}"
            });
        }
    }
}