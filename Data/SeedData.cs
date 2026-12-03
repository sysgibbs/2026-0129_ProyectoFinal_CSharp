
using System;
using System.Linq;
using System.Threading.Tasks;
using CineMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CineMVC.Data
{
    public static class SeedData
    {
        // Nombres de los roles que utiliza la aplicación.
        public const string RoleAdmin = "Admin";
        public const string RoleCajero = "Cajero";

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            // Obtenemos los servicios que necesitamos para trabajar
            // con la base de datos y con las cuentas de usuario.
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // --------------------------------------------------
            // 1. CREAR LOS ROLES SI NO EXISTEN
            // --------------------------------------------------

            // Recorremos los dos roles que utiliza el sistema.
            foreach (var role in new[] { RoleAdmin, RoleCajero })
            {
                // Comprobamos si el rol ya existe.
                if (!await roleManager.RoleExistsAsync(role))
                {
                    // Si no existe, lo creamos.
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    // Comprobamos que se haya creado correctamente.
                    if (!result.Succeeded)
                    {
                        throw new Exception(
                            "No se pudo crear el rol " + role + ": " +
                            string.Join("; ", result.Errors.Select(e => e.Description)));
                    }
                }
            }

            // --------------------------------------------------
            // 2. CREAR O BUSCAR LAS CUENTAS DE USUARIO
            // --------------------------------------------------

            // Cuenta del administrador.
            var adminUser = await ObtenerOCrearUsuarioAsync(
                userManager,
                "admin@cine.com",
                "Admin123!");

            // Cuenta del cajero.
            var cajeroUser = await ObtenerOCrearUsuarioAsync(
                userManager,
                "cajero@cine.com",
                "Cajero123!");

            // --------------------------------------------------
            // 3. ASIGNAR LOS ROLES CORRESPONDIENTES
            // --------------------------------------------------

            await AsignarRolAsync(userManager, adminUser, RoleAdmin);

            await AsignarRolAsync(userManager, cajeroUser, RoleCajero);

            // --------------------------------------------------
            // 4. CREAR O VINCULAR LOS EMPLEADOS
            // --------------------------------------------------

            // El administrador necesita un registro en Empleados
            // vinculado a su cuenta de Identity.
            await CrearOVincularEmpleadoAsync(
                context,
                "admin@cine.com",
                "Administrador",
                "Sistema",
                "Administrador",
                adminUser.Id);

            // El cajero también necesita su registro de Empleado
            // vinculado a su cuenta de Identity.
            await CrearOVincularEmpleadoAsync(
                context,
                "cajero@cine.com",
                "Cajero",
                "Sistema",
                "Cajero",
                cajeroUser.Id);

            // --------------------------------------------------
            // 5. CREAR EL EMPLEADO VIRTUAL PARA LAS VENTAS WEB
            // --------------------------------------------------

            // Este empleado representa las ventas realizadas
            // por visitantes desde la página web.
            //
            // No necesita una cuenta de Identity.
            // Por eso, ApplicationUserId se deja en null.
            await CrearOVincularEmpleadoAsync(
                context,
                "maquina@cine.com",
                "Cajero",
                "Web",
                "Cajero virtual",
                null);
        }

        // ==================================================
        // MÉTODO AUXILIAR: OBTENER O CREAR UN USUARIO
        // ==================================================

        private static async Task<ApplicationUser> ObtenerOCrearUsuarioAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password)
        {
            // Primero comprobamos si la cuenta ya existe.
            var user = await userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // Si no existe, creamos una nueva cuenta.
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);

                // Si Identity no puede crear la cuenta,
                // detenemos la inicialización y mostramos el motivo.
                if (!result.Succeeded)
                {
                    throw new Exception(
                        "No se pudo crear el usuario " + email + ": " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            // Si ya existía, simplemente devolvemos esa cuenta.
            return user;
        }

        // ==================================================
        // MÉTODO AUXILIAR: ASIGNAR UN ROL
        // ==================================================

        private static async Task AsignarRolAsync(
            UserManager<ApplicationUser> userManager,
            ApplicationUser user,
            string role)
        {
            // Comprobamos si el usuario ya tiene ese rol.
            if (!await userManager.IsInRoleAsync(user, role))
            {
                // Si no lo tiene, se lo asignamos.
                var result = await userManager.AddToRoleAsync(user, role);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        "No se pudo asignar el rol " + role + " al usuario " +
                        user.Email + ": " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        // ==================================================
        // MÉTODO AUXILIAR: CREAR O VINCULAR UN EMPLEADO
        // ==================================================

        private static async Task CrearOVincularEmpleadoAsync(
            ApplicationDbContext context,
            string email,
            string nombre,
            string apellido,
            string cargo,
            string? applicationUserId)
        {
            // Si tiene una cuenta de Identity, comprobamos primero
            // si ya existe un empleado vinculado a esa cuenta.
            if (applicationUserId != null)
            {
                var empleadoVinculado = await context.Empleados
                    .FirstOrDefaultAsync(e =>
                        e.ApplicationUserId == applicationUserId);

                // Si ya existe, no creamos otro empleado.
                if (empleadoVinculado != null)
                    return;
            }

            // Buscamos una Persona que tenga el mismo correo.
            var persona = await context.Personas
                .FirstOrDefaultAsync(p => p.Email == email);

            // Si no existe, creamos sus datos personales.
            if (persona == null)
            {
                persona = new Persona
                {
                    Nombre = nombre,
                    Apellido = apellido,
                    Email = email
                };

                context.Personas.Add(persona);

                // Guardamos para obtener el Id de la Persona.
                await context.SaveChangesAsync();
            }

            // Comprobamos si esa Persona ya tiene un registro
            // en la tabla Empleados.
            var empleadoExistente = await context.Empleados
                .FirstOrDefaultAsync(e => e.PersonaId == persona.Id);

            if (empleadoExistente != null)
            {
                // Si ya existe, podemos vincularlo a la cuenta
                // correspondiente cuando todavía no tenga una.
                if (applicationUserId != null)
                {
                    // No sobrescribimos la cuenta de otro usuario.
                    if (empleadoExistente.ApplicationUserId != null &&
                        empleadoExistente.ApplicationUserId != applicationUserId)
                    {
                        throw new Exception(
                            "La persona con correo " + email +
                            " ya está vinculada a otra cuenta.");
                    }

                    empleadoExistente.ApplicationUserId = applicationUserId;

                    await context.SaveChangesAsync();
                }

                // Si es el empleado virtual, o ya estaba vinculado,
                // no hace falta crear otro registro.
                return;
            }

            // Si no existe el empleado, creamos su registro.
            var empleado = new Empleado
            {
                PersonaId = persona.Id,
                Cargo = cargo,

                // Para Admin y Cajero será el Id de Identity.
                // Para el empleado virtual será null.
                ApplicationUserId = applicationUserId
            };

            context.Empleados.Add(empleado);

            await context.SaveChangesAsync();
        }
    }
}
