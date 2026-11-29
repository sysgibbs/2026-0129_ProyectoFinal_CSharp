using System.ComponentModel.DataAnnotations;

namespace CineMVC.ViewModels
{
    public class PersonaFormViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Cedula { get; set; }

        [EmailAddress, StringLength(120)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un rol")]
        [Display(Name = "Rol en el sistema")]
        public string Rol { get; set; } = "Cliente"; // "Cliente" o "Cajero"
    }
}