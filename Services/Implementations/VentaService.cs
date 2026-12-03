using CineMVC.Data;
using CineMVC.Models;
using CineMVC.Models.Enums;
using CineMVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CineMVC.Services.Implementations
{
    public class VentaService : IVentaService
    {
        // Encapsula el acceso a la base de datos sea
        // exclusivo en este archivo para
        // gestionar las operacines de venta
        // inyeccion de dependencias y se guarda en _context
        private readonly ApplicationDbContext _context;

        public VentaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Proceso de compra de boletos
        public async Task<Venta> RegistrarVentaAsync(int clienteId, int empleadoId, int funcionId, string asientosTexto, string metodoPago)
        {
            // Busca la funcion en SQL existe
            var funcion = await _context.Funciones.FindAsync(funcionId);
            // Si no existe lanzara esa 
            if (funcion == null) throw new Exception("Función no encontrada");


            // Formateo de texto en la seleccion de asientos
            var asientos = asientosTexto.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(a => a.Trim().ToUpper())
                                        .Distinct()
                                        .ToList();

            if (asientos.Count == 0) throw new Exception("Debe ingresar al menos un asiento.");

            // Cabecera de ventas
            var venta = new Venta
            {
                ClienteId = clienteId,
                EmpleadoId = empleadoId,
                FechaVenta = DateTime.Now,
                MetodoPago = metodoPago,
                Estado = EstadoPago.Pagado,
                // Se calcula el monto exacto  
                MontoTotal = funcion.PrecioBase * asientos.Count,
                //Genera el codigo unico de 8 caracteres de Guid
                CodigoConfirmacion = Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            };


            // Recorre cada asiento y se le asigna a la a entrada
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
                // Guarda y atrapa que los asientos no esten seleccionados
                _context.Ventas.Add(venta); // verifca el indice unico FuncionId/Asiento definido en OnModelCreating
                await _context.SaveChangesAsync();
                return venta;
            }
            catch (DbUpdateException)
            {    // SI el indice FuncionID/Asientos en SQL se ve rechazado en la inyeccion
                 // significa que otro usuario compro el asiento.
                throw new Exception("Uno o más asientos seleccionados ya están ocupados para esta función.");
            }
        }


        // Consulta el historial de ventas diarias y las muestra como reporte en forma de lista
        public async Task<List<Venta>> GetAllAsync() 
        {
            return await _context.Ventas
                //Aqui hacemos un JOIN en SQL para visualizar
                //la Venta con el Cliente y la Persona en una sola consulta
                .Include(v => v.Cliente).ThenInclude(c => c.Persona) 
                .Include(v => v.Empleado).ThenInclude(e => e.Persona)
                // Le indico a Entity Framework qye solo sera lectura y no se editaran
                .AsNoTracking() 
                // Para ordernar la venta de mas reciente a mas antigua
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
        }
    }
}