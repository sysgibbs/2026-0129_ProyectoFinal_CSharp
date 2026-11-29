using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CineMVC.ViewModels
{
    public class FuncionFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una película")]
        [Display(Name = "Película")]
        public int PeliculaId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una sala")]
        [Display(Name = "Sala")]
        public int SalaId { get; set; }

        [Required(ErrorMessage = "La fecha y hora son obligatorias")]
        [Display(Name = "Fecha y Hora")]
        public DateTime FechaHora { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(typeof(decimal), "0.01", "999999")]
        [Display(Name = "Precio Base")]
        public decimal PrecioBase { get; set; }

        public bool Activa { get; set; } = true;

        public IEnumerable<SelectListItem>? PeliculasDisponibles { get; set; }
        public IEnumerable<SelectListItem>? SalasDisponibles { get; set; }
    }
}