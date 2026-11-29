using CineMVC.Data;
using CineMVC.Models.Enums;
using CineMVC.Services.Interfaces;
using CineMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Services.Implementations
{
    public class ReporteService : IReporteService
    {
        private readonly ApplicationDbContext _context;

        public ReporteService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ReporteIngresosViewModel> ObtenerIngresosDiariosAsync(DateTime fecha)
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente).ThenInclude(c => c.Persona)
                .Include(v => v.Empleado).ThenInclude(e => e.Persona)
                .Include(v => v.Entradas)
                .Where(v => v.FechaVenta.Date == fecha.Date && v.Estado == EstadoPago.Pagado)
                .AsNoTracking()
                .OrderBy(v => v.FechaVenta)
                .ToListAsync();

            return new ReporteIngresosViewModel
            {
                FechaFiltro = fecha,
                Ventas = ventas,
                TotalIngresos = ventas.Sum(v => v.MontoTotal),
                TotalEntradas = ventas.Sum(v => v.Entradas.Count)
            };
        }
    }
}