using CineMVC.Models;

namespace CineMVC.Services.Interfaces
{
    public interface IVentaService
    {
        Task<Venta> RegistrarVentaAsync(int clienteId, int empleadoId, int funcionId, string asientosTexto, string metodoPago);
        Task<List<Venta>> GetAllAsync();
    }
}