using Microsoft.AspNetCore.Identity;

namespace CineMVC.Data
{
    /// <summary>
    
    /// Representa la entidad de usuario del sistema, 
    /// heredando de IdentityUser para incluir propiedades 
    /// para la validacion de inicio de sesion ej (Email, UserName, etc)
    /// Tambien permite agregar campos personalizados en el futuro. 
    /// </summary>
    public class ApplicationUser : IdentityUser
    {

    }
}
