using Microsoft.AspNetCore.Mvc;

namespace Mascota_Segura.Controllers
{
    public class HomeController : Controller
    {
        // 🏠 Únicamente la Página de Inicio de la Web
        public IActionResult Index()
        {
            return View();
        }
    }
}