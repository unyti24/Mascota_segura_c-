# 🎯 PLAN DE IMPLEMENTACIÓN: Conectar Diseños con Funcionalidad

## Objetivo General
Convertir el layout HTML estático en una aplicación web completamente funcional con:
- Navegación dinámica según estado de usuario (logueado/no logueado)
- Secciones de Adopción, Tienda y Citas con funcionalidad
- Integración de datos desde BD
- Gestión de carrito y checkout

---

## FASE 1: Estructura Base (4 controladores nuevos)

### 1.1 Crear Controlador de Adopción
**Archivo**: `Controllers/AdopcionController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using MascotaSegura.BLL.Services;

namespace Mascota_Segura.Controllers
{
	public class AdopcionController : Controller
	{
		private readonly AdopcionService _adopcionService;

		public AdopcionController(AdopcionService adopcionService)
		{
			_adopcionService = adopcionService;
		}

		// GET: Adopcion/Listado
		public ActionResult Index()
		{
			var mascotas = _adopcionService.ObtenerMascotasDisponibles();
			return View(mascotas);
		}

		// GET: Adopcion/Detalle/5
		public ActionResult Detalle(int id)
		{
			var mascota = _adopcionService.ObtenerMascotaPorId(id);
			if (mascota == null)
				return NotFound();
			return View(mascota);
		}

		// GET: Adopcion/Solicitar/5
		[HttpGet]
		public ActionResult Solicitar(int idMascota)
		{
			var mascota = _adopcionService.ObtenerMascotaPorId(idMascota);
			if (mascota == null)
				return NotFound();
			return View(mascota);
		}

		// POST: Adopcion/Solicitar
		[HttpPost]
		public ActionResult SolicitarAdopcion(int idMascota, string nombreAdoptante, string correoAdoptante, string telefonoAdoptante)
		{
			if (!User.Identity.IsAuthenticated)
			{
				return RedirectToAction("Login", "Usuario");
			}

			var resultado = _adopcionService.CrearSolicitudAdopcion(idMascota, nombreAdoptante, correoAdoptante, telefonoAdoptante);

			if (resultado)
			{
				ViewBag.Mensaje = "Solicitud de adopción registrada correctamente.";
				return RedirectToAction("Index");
			}

			ViewBag.Error = "Error al procesar la solicitud.";
			return View("Solicitar");
		}
	}
}
```

### 1.2 Crear Controlador de Tienda
**Archivo**: `Controllers/TiendaController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using MascotaSegura.BLL.Services;

namespace Mascota_Segura.Controllers
{
	public class TiendaController : Controller
	{
		private readonly ProductoService _productoService;

		public TiendaController(ProductoService productoService)
		{
			_productoService = productoService;
		}

		// GET: Tienda/Productos
		public ActionResult Index()
		{
			var productos = _productoService.ObtenerTodosLosProductos();
			return View(productos);
		}

		// GET: Tienda/Detalle/5
		public ActionResult Detalle(int id)
		{
			var producto = _productoService.ObtenerProductoPorId(id);
			if (producto == null)
				return NotFound();
			return View(producto);
		}

		// POST: Tienda/AgregarAlCarrito
		[HttpPost]
		public ActionResult AgregarAlCarrito(int idProducto, int cantidad)
		{
			var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito");

			if (carrito == null)
				carrito = new List<ItemCarrito>();

			var item = carrito.FirstOrDefault(x => x.IdProducto == idProducto);

			if (item != null)
			{
				item.Cantidad += cantidad;
			}
			else
			{
				var producto = _productoService.ObtenerProductoPorId(idProducto);
				carrito.Add(new ItemCarrito
				{
					IdProducto = idProducto,
					Nombre = producto.Nombre,
					Precio = producto.Precio,
					Cantidad = cantidad
				});
			}

			HttpContext.Session.SetObjectAsJson("Carrito", carrito);
			return RedirectToAction("VerCarrito");
		}

		// GET: Tienda/VerCarrito
		public ActionResult VerCarrito()
		{
			var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito") ?? new List<ItemCarrito>();
			return View(carrito);
		}

		// POST: Tienda/Checkout
		[HttpPost]
		public ActionResult Checkout(string direccion, string metodoPago)
		{
			if (!User.Identity.IsAuthenticated)
			{
				return RedirectToAction("Login", "Usuario");
			}

			var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito");

			if (carrito == null || carrito.Count == 0)
			{
				ViewBag.Error = "El carrito está vacío.";
				return RedirectToAction("VerCarrito");
			}

			var pedido = _productoService.CrearPedido(HttpContext.Session.GetString("UsuarioCorreo"), direccion, metodoPago, carrito);

			if (pedido != null)
			{
				HttpContext.Session.Remove("Carrito");
				ViewBag.Mensaje = $"Pedido #{pedido.IdPedido} creado correctamente.";
				return View("PedidoConfirmado", pedido);
			}

			ViewBag.Error = "Error al procesar el pedido.";
			return RedirectToAction("VerCarrito");
		}
	}
}
```

### 1.3 Crear Controlador de Citas
**Archivo**: `Controllers/CitasController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using MascotaSegura.BLL.Services;

namespace Mascota_Segura.Controllers
{
	public class CitasController : Controller
	{
		private readonly CitasService _citasService;

		public CitasController(CitasService citasService)
		{
			_citasService = citasService;
		}

		// GET: Citas/Listado
		public ActionResult Index()
		{
			if (!User.Identity.IsAuthenticated)
			{
				return RedirectToAction("Login", "Usuario");
			}

			var correoUsuario = HttpContext.Session.GetString("UsuarioCorreo");
			var citas = _citasService.ObtenerCitasDelUsuario(correoUsuario);
			return View(citas);
		}

		// GET: Citas/Agendar
		public ActionResult Agendar()
		{
			if (!User.Identity.IsAuthenticated)
			{
				return RedirectToAction("Login", "Usuario");
			}

			return View();
		}

		// POST: Citas/Agendar
		[HttpPost]
		public ActionResult CrearCita(DateTime fecha, string hora, string motivo, string observaciones)
		{
			if (!User.Identity.IsAuthenticated)
			{
				return RedirectToAction("Login", "Usuario");
			}

			var correoUsuario = HttpContext.Session.GetString("UsuarioCorreo");
			var nombreUsuario = HttpContext.Session.GetString("UsuarioNombre");

			var cita = _citasService.CrearCita(correoUsuario, nombreUsuario, fecha, hora, motivo, observaciones);

			if (cita != null)
			{
				ViewBag.Mensaje = $"Cita agendada para el {fecha:dd/MM/yyyy} a las {hora}";
				return RedirectToAction("Index");
			}

			ViewBag.Error = "Error al agendar la cita.";
			return View("Agendar");
		}

		// POST: Citas/Cancelar/5
		[HttpPost]
		public ActionResult Cancelar(int idCita)
		{
			var resultado = _citasService.CancelarCita(idCita);

			if (resultado)
			{
				ViewBag.Mensaje = "Cita cancelada correctamente.";
				return RedirectToAction("Index");
			}

			ViewBag.Error = "Error al cancelar la cita.";
			return RedirectToAction("Index");
		}
	}
}
```

---

## FASE 2: Crear Servicios en BLL

### 2.1 AdopcionService.cs
### 2.2 ProductoService.cs
### 2.3 CitasService.cs

---

## FASE 3: Actualizar Layout para Usuario Logueado

- Mostrar nombre de usuario
- Mostrar botón "Logout"
- Mostrar enlace a "Mis Citas"
- Mostrar enlace a "Mi Carrito"

---

## FASE 4: Crear Vistas

### Adopción
- `Views/Adopcion/Index.cshtml` - Listado de mascotas
- `Views/Adopcion/Detalle.cshtml` - Detalles de mascota
- `Views/Adopcion/Solicitar.cshtml` - Formulario de adopción

### Tienda
- `Views/Tienda/Index.cshtml` - Catálogo de productos
- `Views/Tienda/Detalle.cshtml` - Detalle de producto
- `Views/Tienda/VerCarrito.cshtml` - Carrito de compras
- `Views/Tienda/Checkout.cshtml` - Confirmación de compra

### Citas
- `Views/Citas/Index.cshtml` - Listado de citas
- `Views/Citas/Agendar.cshtml` - Formulario para agendar

---

## FASE 5: Entidades Faltantes

- `Mascota.cs` - Para adopciones
- `Producto.cs` - Para tienda
- `Cita.cs` - Para agenda
- `ItemCarrito.cs` - Para carrito

---

## PRÓXIMOS PASOS

1. ✅ Crear controladoras
2. ✅ Crear servicios BLL
3. ✅ Crear entidades
4. ✅ Crear vistas
5. ✅ Actualizar Layout para menú dinámico
6. ✅ Conectar todo en Program.cs (DI)
7. ✅ Insertar datos de prueba en BD

