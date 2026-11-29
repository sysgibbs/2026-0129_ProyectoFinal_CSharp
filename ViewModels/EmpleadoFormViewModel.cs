using System.ComponentModel.DataAnnotations;

namespace CineMVC.ViewModels
{
    public class EmpleadoFormViewModel
    {
        public int Id { get; set; }

        // Datos Personales
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Cedula { get; set; }

        public string? Telefono { get; set; }

        // Datos Laborales
        [Required(ErrorMessage = "El cargo es obligatorio")]
        public string Cargo { get; set; } = string.Empty;

        // Datos de Acceso
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Rol { get; set; } = "Cajero";
    }
}