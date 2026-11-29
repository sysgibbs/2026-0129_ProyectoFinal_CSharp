using CineMVC.ViewModels;

namespace CineMVC.Services.Interfaces
{
    public interface IReporteService
    {
        Task<ReporteIngresosViewModel> ObtenerIngresosDiariosAsync(DateTime fecha);
    }
}