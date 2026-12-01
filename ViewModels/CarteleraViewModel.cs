using CineMVC.Models;

namespace CineMVC.ViewModels
{
    public class CarteleraViewModel
    {
        public Pelicula Pelicula { get; set; } = null!;
        public List<Funcion> Funciones { get; set; } = new List<Funcion>();
    }
}