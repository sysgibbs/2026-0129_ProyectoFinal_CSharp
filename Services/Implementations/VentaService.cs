using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Models.Enums;
using CineMVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Services.Implementations
{
    public class VentaService : IVentaService
    {
        private readonly ApplicationDbContext _context;

        public VentaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Venta> RegistrarVentaAsync(int clienteId, int empleadoId, int funcionId, string asientosTexto, string metodoPago)
        {
            var funcion = await _context.Funciones.FindAsync(funcionId);
            if (funcion == null) throw new Exception("Función no encontrada");

            var asientos = asientosTexto.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(a => a.Trim().ToUpper())
                                        .Distinct()
                                        .ToList();

            if (asientos.Count == 0) throw new Exception("Debe ingresar al menos un asiento.");

            var venta = new Venta
            {
                ClienteId = clienteId,
                EmpleadoId = empleadoId,
                FechaVenta = DateTime.Now,
                MetodoPago = metodoPago,
                Estado = EstadoPago.Pagado,
                MontoTotal = funcion.PrecioBase * asientos.Count,
                CodigoConfirmacion = Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            };

            foreach (var asiento in asientos)
            {
                venta.Entradas.Add(new Entrada
                {
                    FuncionId = funcionId,
                    Asiento = asiento,
                    Precio = funcion.PrecioBase
                });
            }

            try
            {
                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();
                return venta;
            }
            catch (DbUpdateException)
            {
                throw new Exception("Uno o más asientos seleccionados ya están ocupados para esta función.");
            }
        }

        public async Task<List<Venta>> GetAllAsync()
        {
            return await _context.Ventas
                .Include(v => v.Cliente).ThenInclude(c => c.Persona)
                .Include(v => v.Empleado).ThenInclude(e => e.Persona)
                .AsNoTracking()
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
        }
    }
}