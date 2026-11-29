using System.ComponentModel.DataAnnotations;

namespace CineMVC.ViewModels
{
    public class ClienteFormViewModel
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Cedula { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Telefono { get; set; }
    }
}