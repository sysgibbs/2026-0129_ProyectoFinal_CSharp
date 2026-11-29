using CineMVC.Models;

namespace CineMVC.Services.Interfaces
{
    public interface IFuncionService
    {
        Task<List<Funcion>> GetAllAsync();
        Task<Funcion?> GetByIdAsync(int id);
        Task CreateAsync(Funcion funcion);
        Task UpdateAsync(Funcion funcion);
        Task DeleteAsync(int id);
    }
}