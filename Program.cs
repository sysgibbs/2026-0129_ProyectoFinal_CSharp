// Importamos los espacios de nombres necesarios para la base de datos, seguridad (Identity) y nuestros servicios
using CineMVC.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CineMVC.Services.Interfaces;
using CineMVC.Services.Implementations;

// Inicializamos el constructor de la aplicación web, que se encarga de configurar los servicios y el entorno
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Obtenemos la cadena de conexión desde appsettings.json; si no existe, lanzamos un error para evitar fallos silenciosos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Registramos nuestro ApplicationDbContext en el contenedor de dependencias usando SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Agregamos un filtro para mostrar páginas de error detalladas sobre migraciones cuando estamos en desarrollo
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configuramos el sistema de autenticación y autorización (Identity) con nuestra clase personalizada ApplicationUser
builder.Services.AddDefaultIdentity<ApplicationUser>(options
=> options.SignIn.RequireConfirmedAccount = true) // Exigimos que el usuario confirme su cuenta para poder iniciar sesión
    .AddRoles<IdentityRole>() // Habilitamos el manejo de roles (ej. Admin, Empleado)
    .AddEntityFrameworkStores<ApplicationDbContext>(); // Indicamos que los usuarios y roles se guarden en nuestra base de datos

// Registramos nuestros servicios con ciclo de vida "Scoped" (se crea una instancia nueva por cada petición HTTP).
// Al usar interfaces (IPeliculaService, etc.), aplicamos el principio de Inversión de Dependencias (DIP)
// para mantener los controladores desacoplados de la lógica de negocio y del DbContext.
builder.Services.AddScoped<IPeliculaService, PeliculaService>();
builder.Services.AddScoped<IPersonaService, PersonaService>();
builder.Services.AddScoped<ISalaService, SalaService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IFuncionService, FuncionService>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

// Construimos la aplicación con todas las configuraciones y servicios ya registrados
var app = builder.Build();

// Creamos un alcance (scope) temporal al iniciar la app para ejecutar el sembrado de datos iniciales (roles, usuario admin, etc.)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedData.InitializeAsync(services);
}

// Configure the HTTP request pipeline.
// Configuramos cómo la aplicación va a responder a las peticiones HTTP dependiendo del entorno
if (app.Environment.IsDevelopment())
{
    // En desarrollo, habilitamos el endpoint para aplicar migraciones desde el navegador si hace falta
    app.UseMigrationsEndPoint();
}
else
{
    // En producción, redirigimos a una vista genérica de error para no exponer detalles técnicos al usuario
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    // Agregamos la cabecera HSTS para indicar a los navegadores que solo se conecten mediante HTTPS por seguridad
    app.UseHsts();
}

// Redirigimos automáticamente cualquier petición HTTP insegura hacia HTTPS
app.UseHttpsRedirection();

// Habilitamos el sistema de enrutamiento para dirigir las URLs hacia los controladores correspondientes
app.UseRouting();

// Habilitamos el middleware de autorización para validar los permisos y roles del usuario en cada ruta
app.UseAuthorization();

// Mapeamos y optimizamos los archivos estáticos (CSS, JS, imágenes en wwwroot)
app.MapStaticAssets();

// Definimos la ruta por defecto de MVC: si no se especifica nada en la URL, carga HomeController y su acción Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Mapeamos las Razor Pages (necesarias para las vistas predeterminadas de Identity como Login y Registro)
app.MapRazorPages()
   .WithStaticAssets();

// Arrancamos la aplicación y la dejamos escuchando peticiones entrantes
app.Run();
