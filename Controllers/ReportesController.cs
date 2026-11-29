using CineMVC.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMVC.Controllers
{
    [Authorize(Roles = "Admin,Cajero")]
    public class ReportesController : Controller
    {
        private readonly IReporteService _reporteService;

        public ReportesController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        public async Task<IActionResult> IngresosDiarios(DateTime? fecha)
        {
            var fechaFiltro = fecha ?? DateTime.Today;
            var viewModel = await _reporteService.ObtenerIngresosDiariosAsync(fechaFiltro);

            return View(viewModel);
        }
    }
}