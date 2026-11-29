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
                // Obtener el empleado logueado
                var user = await _userManager.GetUserAsync(User);
                if (user == null) throw new Exception("Usuario no autenticado.");

                var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.ApplicationUserId == user.Id);
                int empleadoId = empleado?.Id ?? 1;

                // AHORA PASAMOS model.MetodoPago COMO QUINTO PARÁMETRO
                var venta = await _ventaService.RegistrarVentaAsync(
                    model.ClienteId,
                    empleadoId,
                    model.FuncionId,
                    model.AsientosTexto,
                    model.MetodoPago);

                TempData["Exito"] = $"Venta registrada. Código: {venta.CodigoConfirmacion}. Total: {venta.MontoTotal.ToString("C")}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                model.ClientesDisponibles = await ObtenerClientesAsync();
                model.FuncionesDisponibles = await ObtenerFuncionesAsync();
                return View(model);
            }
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