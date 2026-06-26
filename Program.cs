using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MascotaSegura.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Activa el soporte para los Controladores y las Vistas (MVC)
builder.Services.AddControllersWithViews();

// 2. Configurar sesiones
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. Registrar servicios para inyección de dependencias
builder.Services.AddScoped<UsuarioService>();

var app = builder.Build();

// 4. Permite que el navegador lea los archivos de la carpeta wwwroot (CSS y JS)
app.UseStaticFiles();

// 5. Habilitar sesiones
app.UseSession();

app.UseRouting();
app.UseAuthorization();

// 6. Configura que la página de inicio por defecto sea el Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuario}/{action=Login}/{id?}");

app.Run();