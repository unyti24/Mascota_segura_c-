using Microsoft.AspNetCore.Mvc;

namespace Mascota_Segura.Controllers
{
    public class CitasController : Controller
    {
        // GET: Citas
        public ActionResult Index()
        {
            // if (!User.Identity.IsAuthenticated)
            // {
            //     return RedirectToAction("Login", "Usuario");
            // }

            // Por ahora, lista vacía
            var citas = new List<Cita>();
            return View(citas);
        }

        // GET: Citas/Agendar
        public ActionResult Agendar()
        {
            // if (!User.Identity.IsAuthenticated)
            // {
            //     return RedirectToAction("Login", "Usuario");
            // }

            return View();
        }

        // POST: Citas/Agendar
        [HttpPost]
        public ActionResult CrearCita(DateTime fecha, string hora, string motivo, string veterinario, string observaciones)
        {
            if (fecha < DateTime.Now.Date)
            {
                ViewBag.Error = "La fecha debe ser futura.";
                return View("Agendar");
            }

            string telefonoEmpresa = "573233328409"; // Número de la veterinaria
            string mensaje = $"🐾 *Nueva Solicitud de Cita - Mascota Segura* 🐾\n\n" +
                             $"👨‍⚕️ *Veterinario:* {veterinario}\n" +
                             $"📅 *Fecha:* {fecha:dd/MM/yyyy}\n" +
                             $"⏰ *Hora:* {hora}\n" +
                             $"🩺 *Motivo:* {motivo}\n";
                             
            if (!string.IsNullOrEmpty(observaciones))
            {
                mensaje += $"📝 *Observaciones:* {observaciones}\n";
            }
                             
            mensaje += $"\nHola, me gustaría agendar esta cita.";

            string urlWhatsApp = $"https://wa.me/{telefonoEmpresa}?text={Uri.EscapeDataString(mensaje)}";

            return Redirect(urlWhatsApp);
        }

        // POST: Citas/Cancelar/5
        [HttpPost]
        public ActionResult Cancelar(int idCita)
        {
            // if (!User.Identity.IsAuthenticated)
            // {
            //     return RedirectToAction("Login", "Usuario");
            // }

            ViewBag.Mensaje = "Cita cancelada correctamente.";
            return RedirectToAction("Index");
        }
    }

    // Modelo auxiliar
    public class Cita
    {
        public int IdCita { get; set; }
        public string NombreUsuario { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; }
        public string Motivo { get; set; }
        public string Veterinario { get; set; }
        public string Estado { get; set; }
    }
}
