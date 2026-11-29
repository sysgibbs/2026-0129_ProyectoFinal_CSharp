using CineMVC.Models;

namespace CineMVC.ViewModels
{
    public class ReporteIngresosViewModel
    {
        public DateTime FechaFiltro { get; set; } = DateTime.Today;
        public decimal TotalIngresos { get; set; }
        public int TotalEntradas { get; set; }
        public List<Venta> Ventas { get; set; } = new List<Venta>();
    }
}