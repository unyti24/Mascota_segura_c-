using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MascotaSegura.Entities.Productos; 
using System.Data;

namespace Mascota_Segura.Controllers
{
    public class TiendaController : Controller
    {
        private readonly string _cadenaSQL;

        public TiendaController(IConfiguration configuration)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")!;
        }

        // 🛒 Vista principal de la Tienda
        public IActionResult Index()
        {
            List<Productos> listaProductos = new List<Productos>();

            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "SELECT id_producto, nombre, precio, stock, imagen_url FROM productos";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listaProductos.Add(new Productos
                            {
                                Id_producto = Convert.ToInt32(dr["id_producto"]),
                                Nombre = dr["nombre"].ToString()!, // 🌟 El '!' evita la advertencia de desreferencia NULL
                                Precio = Convert.ToDecimal(dr["precio"]),
                                Stock = Convert.ToInt32(dr["stock"]),
                                Imagen_url = dr["imagen_url"].ToString()!
                            });
                        }
                    }
                }
            }

            return View(listaProductos);
        }

        // GET: Tienda/Checkout
        [HttpGet]
        public IActionResult Checkout()
        {
            return View();
        }

        // POST: Tienda/ConfirmarPedido
        [HttpPost]
        public IActionResult ConfirmarPedido(string direccion, string ciudad, string metodoPago)
        {
            ViewBag.Direccion = direccion;
            ViewBag.Ciudad = ciudad;
            ViewBag.MetodoPago = metodoPago;
            ViewBag.Mensaje = "¡Gracias por tu compra! Tu mascota estará muy feliz.";
            return View("PedidoConfirmado");
        }
    }
}