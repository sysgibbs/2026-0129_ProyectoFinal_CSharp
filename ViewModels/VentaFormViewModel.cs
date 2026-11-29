using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CineMVC.ViewModels
{
    public class VentaFormViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una función")]
        [Display(Name = "Función / Cartelera")]
        public int FuncionId { get; set; }

        [Required(ErrorMessage = "Debe ingresar los asientos")]
        [Display(Name = "Asientos (separados por coma, ej: A1, A2)")]
        public string AsientosTexto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione un método de pago")]
        [Display(Name = "Método de Pago")]
        public string MetodoPago { get; set; } = "Efectivo"; 

        public IEnumerable<SelectListItem>? ClientesDisponibles { get; set; }
        public IEnumerable<SelectListItem>? FuncionesDisponibles { get; set; }
    }
}