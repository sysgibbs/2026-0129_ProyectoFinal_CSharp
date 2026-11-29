using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Services.Implementations
{
    public class FuncionService : IFuncionService
    {
        private readonly ApplicationDbContext _context;

        public FuncionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Funcion>> GetAllAsync()
        {
            return await _context.Funciones
                .Include(f => f.Pelicula)
                .Include(f => f.Sala)
                .AsNoTracking()
                .OrderByDescending(f => f.FechaHora)
                .ToListAsync();
        }

        public async Task<Funcion?> GetByIdAsync(int id)
        {
            return await _context.Funciones
                .Include(f => f.Pelicula) // <-- AGREGADO
                .Include(f => f.Sala)     // <-- AGREGADO
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task CreateAsync(Funcion funcion)
        {
            await ValidarHorarioAsync(funcion);
            _context.Funciones.Add(funcion);
            await _context.SaveChangesAsync();
        }

  
        public async Task UpdateAsync(Funcion funcion)
        {
            await ValidarHorarioAsync(funcion, funcion.Id);

           
            var existingFuncion = await _context.Funciones.FindAsync(funcion.Id);
            if (existingFuncion != null)
            {
                
                existingFuncion.PeliculaId = funcion.PeliculaId;
                existingFuncion.SalaId = funcion.SalaId;
                existingFuncion.FechaHora = funcion.FechaHora;
                existingFuncion.PrecioBase = funcion.PrecioBase;
                existingFuncion.Activa = funcion.Activa;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var funcion = await _context.Funciones.FindAsync(id);
            if (funcion != null)
            {
                _context.Funciones.Remove(funcion);
                await _context.SaveChangesAsync();
            }
        }


        private async Task ValidarHorarioAsync(Funcion nuevaFuncion, int? idExcluir = null)
        {
            var pelicula = await _context.Peliculas.AsNoTracking().FirstOrDefaultAsync(p => p.Id == nuevaFuncion.PeliculaId);
            if (pelicula == null) throw new Exception("Película no encontrada");

            var horaFin = nuevaFuncion.FechaHora.AddMinutes(pelicula.DuracionMin + 15);

            
            var funcionesEnSala = await _context.Funciones
                .Include(f => f.Pelicula)
                .AsNoTracking() 
                .Where(f => f.SalaId == nuevaFuncion.SalaId && f.Activa && f.Id != idExcluir)
                .ToListAsync();

            foreach (var f in funcionesEnSala)
            {
                var finExistente = f.FechaHora.AddMinutes(f.Pelicula.DuracionMin + 15);
                if (nuevaFuncion.FechaHora < finExistente && horaFin > f.FechaHora)
                {
                    throw new Exception($"La sala ya está ocupada en ese horario por la película: {f.Pelicula.Titulo}");
                }
            }
        }
    }
}