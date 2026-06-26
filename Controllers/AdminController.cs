using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MascotaSegura.Entities.Productos;
using MascotaSegura.Entities.Mascotas;
using System.Data;

namespace Mascota_Segura.Controllers
{
    [Route("Admin")] // 🌟 ATRIBUTO CLAVE: Fuerza a que el controlador responda a /Admin
    public class AdminController : Controller
    {
        private readonly string _cadenaSQL;

        public AdminController(IConfiguration configuration)
        {
            _cadenaSQL = configuration.GetConnectionString("CadenaSQL")!;
        }

        // ==========================================
        // 📋 VISTA PRINCIPAL: CARGA AMBOS INVENTARIOS
        // ==========================================
        [HttpGet]
        [Route("")]         // Responde a: /Admin
        [Route("Index")]    // Responde a: /Admin/Index
        public IActionResult Index()
        {
            List<Productos> listaProductos = new List<Productos>();
            List<Mascotas> listaMascotas = new List<Mascotas>();
            List<CitaAdmin> listaCitas = new List<CitaAdmin>();

            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                con.Open();

                // 1. CARGAR PRODUCTOS DESDE SQL SERVER
                string queryProd = "SELECT id_producto, nombre, precio, stock, imagen_url FROM productos";
                using (SqlCommand cmd = new SqlCommand(queryProd, con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listaProductos.Add(new Productos
                            {
                                Id_producto = Convert.ToInt32(dr["id_producto"]),
                                Nombre = dr["nombre"].ToString()!,
                                Precio = Convert.ToDecimal(dr["precio"]),
                                Stock = Convert.ToInt32(dr["stock"]),
                                Imagen_url = dr["imagen_url"].ToString()!
                            });
                        }
                    }
                }

                // 2. CARGAR MASCOTAS DESDE SQL SERVER (id_mascotas en plural de su DB)
                string queryMasc = "SELECT id_mascotas, nombre, edad, sexo, descripcion, imagen_url, estado FROM mascotas";
                using (SqlCommand cmd = new SqlCommand(queryMasc, con))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            listaMascotas.Add(new Mascotas
                            {
                                Id_mascotas = Convert.ToInt32(dr["id_mascotas"]),
                                Nombre = dr["nombre"].ToString()!,
                                Edad = dr["edad"].ToString()!,
                                Sexo = dr["sexo"].ToString()!,
                                Descripcion = dr["descripcion"].ToString()!,
                                Imagen_url = dr["imagen_url"].ToString()!,
                                Estado = dr["estado"].ToString()!
                            });
                        }
                    }
                }

                // 3. CARGAR CITAS DESDE SQL SERVER
                try 
                {
                    string queryCitas = "SELECT id_cita, responsable, tipo_mascota, objetivo, fecha, hora FROM citas";
                    using (SqlCommand cmd = new SqlCommand(queryCitas, con))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                listaCitas.Add(new CitaAdmin
                                {
                                    IdCita = Convert.ToInt32(dr["id_cita"]),
                                    Responsable = dr["responsable"].ToString()!,
                                    TipoMascota = dr["tipo_mascota"].ToString()!,
                                    Objetivo = dr["objetivo"].ToString()!,
                                    Fecha = Convert.ToDateTime(dr["fecha"]),
                                    Hora = dr["hora"].ToString()!
                                });
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    ViewBag.CitasError = "Error en base de datos de Citas: Faltan las columnas nuevas (responsable, tipo_mascota, etc).";
                }
            }

            // Enviamos los productos por el Modelo, y las mascotas y citas por el ViewBag
            ViewBag.Mascotas = listaMascotas;
            ViewBag.Citas = listaCitas;
            return View(listaProductos);
        }

        // ==========================================
        // 💾 ACCIÓN POST: REGISTRAR PRODUCTO
        // ==========================================
        [HttpPost]
        [Route("GuardarProducto")] // Responde exactamente a /Admin/GuardarProducto
        public IActionResult GuardarProducto(string nombre, decimal precio, int stock, IFormFile foto)
        {
            string rutaRelativa = "/Imagenes/productos/default.jpg";

            if (foto != null && foto.Length > 0)
            {
                string nombreArchivo = Guid.NewGuid().ToString() + "_" + Path.GetFileName(foto.FileName);
                string rutaServidor = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Imagenes/productos", nombreArchivo);

                using (var stream = new FileStream(rutaServidor, FileMode.Create))
                {
                    foto.CopyTo(stream);
                }
                rutaRelativa = "/Imagenes/productos/" + nombreArchivo;
            }

            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "INSERT INTO productos (nombre, precio, stock, imagen_url) VALUES (@nombre, @precio, @stock, @imagen_url)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@imagen_url", rutaRelativa);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // 💾 ACCIÓN POST: REGISTRAR MASCOTA
        // ==========================================
        [HttpPost]
        [Route("GuardarMascota")] // Responde exactamente a /Admin/GuardarMascota
        public IActionResult GuardarMascota(string nombre, string edad, string sexo, string descripcion, string estado, IFormFile fotoMascota)
        {
            string rutaRelativa = "/Imagenes/mascotas/default.jpg";

            if (fotoMascota != null && fotoMascota.Length > 0)
            {
                string nombreArchivo = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fotoMascota.FileName);
                string rutaServidor = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Imagenes/mascotas", nombreArchivo);

                using (var stream = new FileStream(rutaServidor, FileMode.Create))
                {
                    fotoMascota.CopyTo(stream);
                }
                rutaRelativa = "/Imagenes/mascotas/" + nombreArchivo;
            }

            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "INSERT INTO mascotas (nombre, edad, sexo, descripcion, imagen_url, estado) VALUES (@nombre, @edad, @sexo, @descripcion, @imagen_url, @estado)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@edad", edad);
                    cmd.Parameters.AddWithValue("@sexo", sexo);
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@imagen_url", rutaRelativa);
                    cmd.Parameters.AddWithValue("@estado", estado);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // 🗑️ ACCIÓN POST: ELIMINAR PRODUCTO
        // ==========================================
        [HttpPost]
        [Route("EliminarProducto")]
        public IActionResult EliminarProducto(int id)
        {
            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "DELETE FROM productos WHERE id_producto = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // 🗑️ ACCIÓN POST: ELIMINAR MASCOTA
        // ==========================================
        [HttpPost]
        [Route("EliminarMascota")]
        public IActionResult EliminarMascota(int id)
        {
            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "DELETE FROM mascotas WHERE id_mascotas = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            // Retornamos al index pero con el hash para que se abra la pestaña de mascotas
            return Redirect("/Admin/Index#mascotas-pane");
        }

        // ==========================================
        // ✏️ ACCIÓN POST: ACTUALIZAR MASCOTA
        // ==========================================
        [HttpPost]
        [Route("ActualizarMascota")]
        public IActionResult ActualizarMascota(int id_mascotas, string nombre, string edad, string sexo, string descripcion, string estado, IFormFile? fotoMascota)
        {
            string query = "";
            string rutaRelativa = "";

            if (fotoMascota != null && fotoMascota.Length > 0)
            {
                // Si suben nueva foto, la guardamos
                string nombreArchivo = Guid.NewGuid().ToString() + "_" + Path.GetFileName(fotoMascota.FileName);
                string rutaServidor = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Imagenes/mascotas", nombreArchivo);

                using (var stream = new FileStream(rutaServidor, FileMode.Create))
                {
                    fotoMascota.CopyTo(stream);
                }
                rutaRelativa = "/Imagenes/mascotas/" + nombreArchivo;

                query = "UPDATE mascotas SET nombre=@nombre, edad=@edad, sexo=@sexo, descripcion=@descripcion, estado=@estado, imagen_url=@imagen_url WHERE id_mascotas=@id";
            }
            else
            {
                // Si no suben foto, actualizamos solo los datos de texto
                query = "UPDATE mascotas SET nombre=@nombre, edad=@edad, sexo=@sexo, descripcion=@descripcion, estado=@estado WHERE id_mascotas=@id";
            }

            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id_mascotas);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@edad", edad);
                    cmd.Parameters.AddWithValue("@sexo", sexo);
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@estado", estado);

                    if (!string.IsNullOrEmpty(rutaRelativa))
                    {
                        cmd.Parameters.AddWithValue("@imagen_url", rutaRelativa);
                    }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            // Volver a la pestaña de mascotas
            return Redirect("/Admin/Index#mascotas-pane");
        }

        // ==========================================
        // ✏️ ACCIÓN POST: ACTUALIZAR PRODUCTO
        // ==========================================
        [HttpPost]
        [Route("ActualizarProducto")]
        public IActionResult ActualizarProducto(int id_producto, string nombre, decimal precio, int stock, IFormFile? foto)
        {
            string query = "";
            string rutaRelativa = "";

            if (foto != null && foto.Length > 0)
            {
                string nombreArchivo = Guid.NewGuid().ToString() + "_" + Path.GetFileName(foto.FileName);
                string rutaServidor = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Imagenes/productos", nombreArchivo);

                using (var stream = new FileStream(rutaServidor, FileMode.Create))
                {
                    foto.CopyTo(stream);
                }
                rutaRelativa = "/Imagenes/productos/" + nombreArchivo;
                query = "UPDATE productos SET nombre=@nombre, precio=@precio, stock=@stock, imagen_url=@imagen_url WHERE id_producto=@id";
            }
            else
            {
                query = "UPDATE productos SET nombre=@nombre, precio=@precio, stock=@stock WHERE id_producto=@id";
            }

            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id_producto);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    if (!string.IsNullOrEmpty(rutaRelativa)) { cmd.Parameters.AddWithValue("@imagen_url", rutaRelativa); }

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Redirect("/Admin/Index#productos-pane");
        }

        // ==========================================
        // 📅 ACCIÓN POST: CREAR CITA (GUARDAR EN DB)
        // ==========================================
        [HttpPost]
        [Route("CrearCita")]
        public IActionResult CrearCita(string responsable, string tipoMascota, string objetivo, DateTime fecha, string hora)
        {
            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "INSERT INTO citas (responsable, tipo_mascota, objetivo, fecha, hora) VALUES (@responsable, @tipoMascota, @objetivo, @fecha, @hora)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@responsable", responsable);
                    cmd.Parameters.AddWithValue("@tipoMascota", tipoMascota);
                    cmd.Parameters.AddWithValue("@objetivo", objetivo);
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@hora", hora);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Redirect("/Admin/Index#citas-pane");
        }

        // ==========================================
        // ✏️ ACCIÓN POST: ACTUALIZAR CITA
        // ==========================================
        [HttpPost]
        [Route("ActualizarCita")]
        public IActionResult ActualizarCita(int id_cita, string responsable, string tipoMascota, string objetivo, DateTime fecha, string hora)
        {
            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "UPDATE citas SET responsable=@responsable, tipo_mascota=@tipoMascota, objetivo=@objetivo, fecha=@fecha, hora=@hora WHERE id_cita=@id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id_cita);
                    cmd.Parameters.AddWithValue("@responsable", responsable);
                    cmd.Parameters.AddWithValue("@tipoMascota", tipoMascota);
                    cmd.Parameters.AddWithValue("@objetivo", objetivo);
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@hora", hora);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Redirect("/Admin/Index#citas-pane");
        }

        // ==========================================
        // 🗑️ ACCIÓN POST: ELIMINAR CITA
        // ==========================================
        [HttpPost]
        [Route("EliminarCita")]
        public IActionResult EliminarCita(int id)
        {
            using (SqlConnection con = new SqlConnection(_cadenaSQL))
            {
                string query = "DELETE FROM citas WHERE id_cita = @id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            return Redirect("/Admin/Index#citas-pane");
        }
    }

    // Modelo auxiliar para Citas dentro del Admin
    public class CitaAdmin
    {
        public int IdCita { get; set; }
        public string Responsable { get; set; } = "";
        public string TipoMascota { get; set; } = "";
        public string Objetivo { get; set; } = "";
        public DateTime Fecha { get; set; }
        public string Hora { get; set; } = "";
    }
}