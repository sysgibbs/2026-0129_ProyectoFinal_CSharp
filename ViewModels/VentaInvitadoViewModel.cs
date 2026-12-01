using System.ComponentModel.DataAnnotations;

namespace CineMVC.ViewModels
{
    public class VentaInvitadoViewModel
    {
        public int FuncionId { get; set; }
        public string PeliculaTitulo { get; set; } = string.Empty;
        public decimal PrecioBase { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        [Required(ErrorMessage = "Debe ingresar los asientos (ej. A1, A2)")]
        public string AsientosTexto { get; set; } = string.Empty;

        // Simulación de tarjeta
        [Required(ErrorMessage = "Ingrese un número de tarjeta simulado")]
        [Display(Name = "Número de Tarjeta")]
        public string TarjetaSimulada { get; set; } = string.Empty;
    }
}