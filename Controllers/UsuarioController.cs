using Microsoft.AspNetCore.Mvc;
using MascotaSegura.BLL.Services;
using MascotaSegura.Entities.Usuarios;

namespace Mascota_Segura.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UsuarioService _usuarioService;

        public UsuarioController()
        {
            _usuarioService = new UsuarioService();
        }

        // Pantalla de Login y Registro
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ProcesarLogin([FromBody] Usuario credenciales)
        {
            if (credenciales == null || string.IsNullOrEmpty(credenciales.Correo) || string.IsNullOrEmpty(credenciales.Contrasena))
            {
                return Json(new { success = false, message = "Credenciales nulas o vacías enviadas al servidor." });
            }
            var usuario = _usuarioService.Loguear(credenciales.Correo, credenciales.Contrasena);
            if (usuario != null)
            {
                return Json(new { success = true, usuario = new { correo = usuario.Correo, nombre = usuario.Nombre, rol = usuario.Rol } });
            }
            return Json(new { success = false, message = "Correo o contraseña incorrectos." });
        }

        [HttpPost]
        public IActionResult Registrar([FromBody] Usuario nuevoUsuario)
        {
            if (nuevoUsuario == null) 
                return Json(new { success = false, message = "El objeto recibido es nulo." });
            if (string.IsNullOrWhiteSpace(nuevoUsuario.Correo))
                return Json(new { success = false, message = "El correo está vacío." });
            if (string.IsNullOrWhiteSpace(nuevoUsuario.Contrasena))
                return Json(new { success = false, message = "La contraseña está vacía." });
            
            bool exito = _usuarioService.RegistrarUsuario(nuevoUsuario);
            if (exito)
            {
                return Json(new { success = true, message = "Usuario registrado exitosamente" });
            }
            return Json(new { success = false, message = "Falló al insertar en base de datos o el correo ya existe. (Puede ser un error de SQL)" });
        }
    }
}