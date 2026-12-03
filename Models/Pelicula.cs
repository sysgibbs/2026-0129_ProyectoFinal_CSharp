using System.ComponentModel.DataAnnotations;
// Aqui se define la estructura de los datos (tablas)
// y como se conectan con SQL SERVER con Entitiy FrameWork Core
namespace CineMVC.Models
{
    // En esta entidad de negocio de la peliculas que se encuentran en el sistema
    // y sus reglas de validacion y esta clase se convierte en una columa en SQL SERVER
    public class Pelicula
    {

        // Identificador primario para SQL SERVER (Primary KEY)
        // Es autoincremental 
        public int Id { get; set; }

        // Estos validan los datos desde el servidor hasta el formulario HTML
        // El titulo y se define como parametro obligatorio con un maximo
        // de 150 caracteres
        [Required, StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Sinopsis { get; set; }

        [StringLength(20)]
        public string? Clasificacion { get; set; }

        [StringLength(50)]
        public string? Genero { get; set; }

        [StringLength(300)]
        public string? ImagenUrl { get; set; }

        public bool Activa { get; set; } = true;

        [Range(1, 500)]
        public int DuracionMin { get; set; }

        // Esta es la relacion con otras tablas, especificamente de uno a muchos
        // Una pelicula puede contner muchas funciones (horarios/salas) asociadas
        // en la tabla Funciones.
        public ICollection<Funcion> Funciones { get; set; } = new List<Funcion>();
    }
}