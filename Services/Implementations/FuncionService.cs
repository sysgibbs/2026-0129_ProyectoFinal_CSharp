using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Services.Implementations
{
    // Implementa IFuncionService: cumple con Abstracción y Polimorfismo en POO,
    // y permite que FuncionesController dependa de la interfaz y no de esta clase concreta (DIP).
    public class FuncionService : IFuncionService
    {
        // ENCAPSULAMIENTO: El contexto de SQL Server es privado y de solo lectura;
        // nadie fuera de esta clase puede manipular directamente la conexión a la BD.
        private readonly ApplicationDbContext _context;

        // INYECCIÓN DE DEPENDENCIAS: El contenedor de ASP.NET Core entrega el DbContext automáticamente.
        public FuncionService(ApplicationDbContext context)
        {
            _context = context;
        }

        // LECTURA DE CARTELERA COMPLETA:
        public async Task<List<Funcion>> GetAllAsync()
        {
            return await _context.Funciones
                .Include(f => f.Pelicula) // Eager Loading: trae los datos de la película (JOIN)
                .Include(f => f.Sala)     // Eager Loading: trae los datos de la sala (JOIN)
                .AsNoTracking()           // Optimización (RNF-06): evita el rastreo en memoria al ser solo lectura
                .OrderByDescending(f => f.FechaHora)
                .ToListAsync();
        }

        // BÚSQUEDA INDIVIDUAL POR ID (usada en Details, Edit, Delete y HomeController.Comprar):
        public async Task<Funcion?> GetByIdAsync(int id)
        {
            return await _context.Funciones
                .Include(f => f.Pelicula) // Necesario para mostrar el título en la pantalla de compra/edición
                .Include(f => f.Sala)     // Necesario para mostrar el nombre de la sala en detalles
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        // CREACIÓN DE FUNCIÓN:
        public async Task CreateAsync(Funcion funcion)
        {
            // Primero ejecuta la regla de negocio RN-01; si hay choque de horario, lanza excepción
            await ValidarHorarioAsync(funcion);

            _context.Funciones.Add(funcion);
            await _context.SaveChangesAsync();
        }

        // ACTUALIZACIÓN DE FUNCIÓN:
        public async Task UpdateAsync(Funcion funcion)
        {
            // Pasamos funcion.Id como segundo parámetro (idExcluir) para que la función
            // no detecte un falso choque de horario consigo misma al editarla
            await ValidarHorarioAsync(funcion, funcion.Id);

            // Aquí NO usamos AsNoTracking porque necesitamos que EF Core rastree los cambios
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

        // ELIMINACIÓN DE FUNCIÓN:
        // Nota: Si la función ya tiene entradas vendidas, SQL Server lanzará una excepción
        // por la regla DeleteBehavior.Restrict definida en ApplicationDbContext (RN-05).
        public async Task DeleteAsync(int id)
        {
            var funcion = await _context.Funciones.FindAsync(id);
            if (funcion != null)
            {
                _context.Funciones.Remove(funcion);
                await _context.SaveChangesAsync();
            }
        }

        // REGLA DE NEGOCIO RN-01 (Sin cruce de horarios):
        // Método privado (Encapsulamiento) reutilizado tanto al crear como al editar.
        private async Task ValidarHorarioAsync(Funcion nuevaFuncion, int? idExcluir = null)
        {
            // 1. Buscamos la película para saber cuánto dura en minutos
            var pelicula = await _context.Peliculas
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == nuevaFuncion.PeliculaId);
            if (pelicula == null) throw new Exception("Película no encontrada");

            // 2. Calculamos la hora real en que se desocupa la sala: Duración + 15 min de limpieza
            var horaFin = nuevaFuncion.FechaHora.AddMinutes(pelicula.DuracionMin + 15);

            // 3. Traemos solo las funciones ACTIVAS en la MISMA SALA (ignorando la propia si es edición)
            var funcionesEnSala = await _context.Funciones
                .Include(f => f.Pelicula)
                .AsNoTracking()
                .Where(f => f.SalaId == nuevaFuncion.SalaId && f.Activa && f.Id != idExcluir)
                .ToListAsync();

            // 4. Comparamos intervalos de tiempo contra cada función existente en esa sala
            foreach (var f in funcionesEnSala)
            {
                var finExistente = f.FechaHora.AddMinutes(f.Pelicula.DuracionMin + 15);

                // Fórmula estándar de superposición de intervalos:
                // Hay conflicto si la nueva empieza antes de que acabe la existente
                // Y termina después de que empiece la existente.
                if (nuevaFuncion.FechaHora < finExistente && horaFin > f.FechaHora)
                {
                    throw new Exception($"La sala ya está ocupada en ese horario por la película: {f.Pelicula.Titulo}");
                }
            }
        }
    }
}