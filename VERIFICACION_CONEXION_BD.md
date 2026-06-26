# 🔍 ANÁLISIS DE CONEXIÓN A BASE DE DATOS - Mascota Segura

## ⚠️ PROBLEMAS ENCONTRADOS

### **PROBLEMA 1: Cadena de Conexión Hardcodeada (CRÍTICO)**
```csharp
private readonly string cadenaConexion =
"Server=localhost\\SQLEXPRESS;Database=mascota_segura;Trusted_Connection=True;TrustServerCertificate=True;";
```

**Problemas:**
- ❌ Está hardcodeada en el código
- ❌ No se puede cambiar sin recompilar
- ❌ Expone detalles de infraestructura
- ❌ Imposible tener diferentes connection strings por ambiente (Dev, Test, Prod)
- ❌ Difícil de mantener

---

### **PROBLEMA 2: Sin appsettings en DAL/BLL**
- ❌ Los archivos `appsettings.json` NO están en los proyectos `.NET Framework 4.8`
- ❌ Solo existen en el proyecto principal (Mascota_Segura)
- ❌ No hay forma de leer configuración desde appsettings

---

### **PROBLEMA 3: Asunciones sobre el Servidor**
La cadena asume:
- ✓ Servidor SQL Server Express llamado `SQLEXPRESS` en localhost
- ✓ Autenticación Windows integrada
- ✓ Base de datos llamada exactamente `mascota_segura` (minúsculas)

**¿Qué pasa si?**
- ❌ No tienes SQL Express instalado
- ❌ Tu instancia se llama diferente
- ❌ Usas SQL Server Standard en otra máquina
- ❌ SQL Server no está en localhost

---

## ✅ SOLUCIÓN RECOMENDADA

### **Opción A: Leer desde appsettings.json (RECOMENDADO)**

#### Paso 1: Agregar Connection String en `appsettings.json`
```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=mascota_segura;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Logging": {
	"LogLevel": {
	  "Default": "Information",
	  "Microsoft.AspNetCore": "Warning"
	}
  },
  "AllowedHosts": "*"
}
```

#### Paso 2: Actualizar Program.cs para pasar la configuration
```csharp
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using MascotaSegura.BLL.Services;

var builder = WebApplication.CreateBuilder(args);

// Obtener la configuration
var configuration = builder.Configuration;
var connectionString = configuration.GetConnectionString("DefaultConnection");

// Agregar ConexionDB con la cadena de conexión
builder.Services.AddSingleton(new MascotaSegura.DAL.Conexion.ConexionDB(connectionString));

// ... resto del código
```

#### Paso 3: Actualizar ConexionDB.cs para recibir la cadena
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace MascotaSegura.DAL.Conexion
{
	public class ConexionDB
	{
		private readonly string _cadenaConexion;

		// Constructor con inyección de cadena de conexión
		public ConexionDB(string cadenaConexion)
		{
			if (string.IsNullOrWhiteSpace(cadenaConexion))
				throw new ArgumentException("La cadena de conexión no puede estar vacía", nameof(cadenaConexion));

			_cadenaConexion = cadenaConexion;
		}

		public SqlConnection ObtenerConexion()
		{
			return new SqlConnection(_cadenaConexion);
		}

		public string ProbarConexion()
		{
			try
			{
				using (SqlConnection cn = ObtenerConexion())
				{
					cn.Open();
					return "✅ Conexión exitosa";
				}
			}
			catch (SqlException sqlEx)
			{
				return $"❌ Error de SQL: {sqlEx.Message}\nNúmero: {sqlEx.Number}";
			}
			catch (Exception ex)
			{
				return $"❌ Error: {ex.Message}";
			}
		}
	}
}
```

#### Paso 4: Actualizar UsuarioRepository.cs
```csharp
public UsuarioRepository(ConexionDB conexion)
{
	if (conexion == null)
		throw new ArgumentNullException(nameof(conexion));

	_conexion = conexion;
}
```

#### Paso 5: Actualizar UsuarioService.cs
```csharp
public class UsuarioService
{
	private readonly UsuarioRepository _usuarioRepository;

	public UsuarioService(UsuarioRepository usuarioRepository)
	{
		if (usuarioRepository == null)
			throw new ArgumentNullException(nameof(usuarioRepository));

		_usuarioRepository = usuarioRepository;
	}

	// ... resto del código
}
```

#### Paso 6: Registrar en Program.cs
```csharp
// Registrar repositorio
builder.Services.AddScoped<UsuarioRepository>();  // Necesita ConexionDB inyectado
builder.Services.AddScoped<UsuarioService>();      // Necesita UsuarioRepository inyectado
```

---

### **Opción B: Verificar la Conexión Actual (Sin Cambios)**

Si solo quieres verificar que funciona la cadena actual:

1. **Verifica que SQL Server Express esté corriendo:**
```powershell
# En PowerShell
Get-Service -Name MSSQL* | Select-Object Name, Status
```

2. **Verifica que la instancia sea SQLEXPRESS:**
```powershell
# Conectar desde SQL Server Management Studio (SSMS)
# Server: localhost\SQLEXPRESS
```

3. **Verifica que la BD existe:**
```sql
SELECT name FROM sys.databases WHERE name = 'mascota_segura';
```

4. **Prueba la conexión desde C#:**

Crea un pequeño programa de prueba en Program.cs:
```csharp
// Agregar esto temporalmente en Program.cs antes de app.Run();
using (var scope = app.Services.CreateScope())
{
	var conexion = new MascotaSegura.DAL.Conexion.ConexionDB("Server=localhost\\SQLEXPRESS;Database=mascota_segura;Trusted_Connection=True;TrustServerCertificate=True;");
	var resultado = conexion.ProbarConexion();
	Console.WriteLine(resultado);
}
```

---

## 🔴 VERIFICACIÓN ACTUAL

### Análisis de la cadena de conexión actual:
```
Server=localhost\SQLEXPRESS
├── localhost: ✓ Tu computadora local
├── \SQLEXPRESS: ✓ Instancia de SQL Server Express
│
Database=mascota_segura
├── ✓ Nombre de la base de datos
│
Trusted_Connection=True
├── ✓ Usa autenticación Windows (no usuario/contraseña)
│
TrustServerCertificate=True
└── ✓ Acepta certificados autofirmados (OK para desarrollo)
```

---

## ⚠️ PROBLEMAS POTENCIALES

| Problema | Síntoma | Solución |
|----------|---------|----------|
| SQL Server no instalado | "Cannot connect to localhost" | Instala SQL Server Express |
| Instancia diferente | "Named Pipes Provider, error 40" | Cambia `SQLEXPRESS` por tu nombre |
| BD no existe | "Database 'mascota_segura' cannot be opened" | Crea la base de datos |
| No hay permisos | "Login failed for user" | Verifica permisos Windows |
| SQL Server no corriendo | "Connection refused" | Inicia el servicio MSSQL |

---

## 🛠️ SOLUCIONES RÁPIDAS

### Si SQL Server no está corriendo:
```powershell
# En PowerShell (como Administrador)
Start-Service -Name "MSSQL$SQLEXPRESS"
```

### Si no sabes el nombre de tu instancia:
```powershell
# Ver instancias instaladas
Get-ItemProperty 'HKLM:\Software\Microsoft\Microsoft SQL Server' | 
	Select-Object -ExpandProperty InstalledInstances
```

### Si quieres cambiar el servidor:
```csharp
// Cambiar de:
"Server=localhost\\SQLEXPRESS;Database=mascota_segura;..."

// A (ejemplo con SQL Server en red):
"Server=192.168.1.100\\SQLEXPRESS;Database=mascota_segura;..."

// O (ejemplo con SQL Server local con usuario):
"Server=.\\SQLEXPRESS;Database=mascota_segura;User Id=sa;Password=tuContraseña;"
```

---

## ✅ CHECKLIST: ¿Es la Conexión Correcta?

- [ ] ¿SQL Server Express instalado y corriendo?
- [ ] ¿La instancia se llama `SQLEXPRESS`?
- [ ] ¿Existe la base de datos `mascota_segura`?
- [ ] ¿Tienes permisos Windows para SQL Server?
- [ ] ¿La tabla `Usuarios` existe en la BD?
- [ ] ¿Puedes conectar desde SQL Server Management Studio?

---

## 🚀 RECOMENDACIÓN FINAL

**Para producción inmediata:**
1. Implementa la **Opción A** (appsettings)
2. Verifica todos los ítems del checklist
3. Prueba la conexión

**Beneficios:**
- ✅ Connection string no hardcodeada
- ✅ Diferentes configs por ambiente
- ✅ Más seguro
- ✅ Más mantenible
- ✅ Sigue mejores prácticas

---

## 📝 Resumen

| Aspecto | Estado | Acción |
|---------|--------|--------|
| **Cadena de conexión** | ⚠️ Hardcodeada | Mover a appsettings |
| **SQL Server** | ❓ Desconocido | Verificar |
| **Base de datos** | ❓ Desconocido | Verificar |
| **Tabla Usuarios** | ❓ Desconocido | Verificar |
| **Permisos** | ✓ Autenticación Windows | ✅ OK |

**Necesitas verificar tu SQL Server para dar un veredicto final sobre si la conexión está bien.**

