using Microsoft.AspNetCore.Mvc;
using MascotaSegura.BLL.Services; // Capa de lógica de negocio
using MascotaSegura.Entities.Mascotas; // Sus entidades
using System.Collections.Generic;

namespace Mascota_Segura.Controllers
{
    public class AdopcionController : Controller
    {
        // 1. Instanciamos el servicio que va a la base de datos
        // NOTA: Si en su carpeta BLL el servicio se llama diferente (ej. MascotasService), cambien el nombre aquí.
        private readonly MascotaService _mascotaService = new MascotaService();

        // GET: Adopcion
        public ActionResult Index()
        {
            // 2. 🚀 Conectamos con SQL Server a través de la BLL
            // NOTA: Verifiquen que en su servicio el método se llame exactamente ObtenerMascotasDisponibles()
            List<Mascotas> mascotas = _mascotaService.ObtenerMascotasDisponibles();

            // 3. 🌟 Le pasamos la lista real a la vista Index.cshtml
            return View(mascotas);
        }

        // GET: Adopcion/Detalle/5
        public ActionResult Detalle(int id)
        {
            var mascota = _mascotaService.ObtenerMascotaPorId(id);
            return View(mascota);
        }

        // GET: Adopcion/Solicitar/5
        [HttpGet]
        public ActionResult Solicitar(int id)
        {
            var mascota = _mascotaService.ObtenerMascotaPorId(id);
            if (mascota != null)
            {
                ViewBag.NombreMascota = mascota.Nombre;
            }
            return View();
        }

        // POST: Adopcion/Solicitar
        [HttpPost]
        public ActionResult SolicitarAdopcion(string nombreMascota, string nombreUsuario, string vivienda, string experiencia, string motivo)
        {
            string telefonoEmpresa = "573233328409"; // Reemplaza con tu número real
            
            string mensaje = $"🐾 *Solicitud de Adopción - Mascota Segura* 🐾\n\n" +
                             $"🐶 *Mascota de interés:* {nombreMascota}\n" +
                             $"👤 *Interesado(a):* {nombreUsuario}\n" +
                             $"🏠 *Tipo de Vivienda:* {vivienda}\n" +
                             $"🐕 *¿Ha tenido mascota?:* {experiencia}\n\n" +
                             $"💡 *¿Por qué quiere adoptar?*\n{motivo}\n\n" +
                             $"¡Hola! Me encantaría adoptar a esta mascota y darle un hogar.";

            string urlWhatsApp = $"https://wa.me/{telefonoEmpresa}?text={Uri.EscapeDataString(mensaje)}";

            return Redirect(urlWhatsApp);
        }
    }
}