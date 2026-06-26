# Guía de Implementación SQL - Mascota Segura

## 📋 Script SQL para la Base de Datos

### 1. Crear la Base de Datos (si no existe)

```sql
CREATE DATABASE mascota_segura;
USE mascota_segura;
```

### 2. Crear Tabla de Usuarios

```sql
CREATE TABLE Usuarios (
	id_usuario INT PRIMARY KEY IDENTITY(1,1),
	nombre NVARCHAR(100) NOT NULL,
	correo NVARCHAR(100) NOT NULL UNIQUE,
	contrasena NVARCHAR(255) NOT NULL,
	rol NVARCHAR(50) NOT NULL DEFAULT 'Usuario',
	fecha_creacion DATETIME DEFAULT GETDATE(),
	activo BIT DEFAULT 1
);
```

### 3. Insertar Valores de Prueba

```sql
INSERT INTO Usuarios (nombre, correo, contrasena, rol)
VALUES 
	('Admin', 'admin@mascotasegura.com', 'admin123', 'Administrador'),
	('Usuario Prueba', 'usuario@mascotasegura.com', 'usuario123', 'Usuario');
```

---

## 🔧 Implementación Final de UsuarioRepository.cs

Reemplaza el contenido actual con este código completo:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using MascotaSegura.Entities.Usuarios;
using MascotaSegura.DAL.Conexion;

namespace MascotaSegura.DAL.Repositories
{
	public class UsuarioRepository
	{
		private readonly ConexionDB _conexion;

		public UsuarioRepository()
		{
			_conexion = new ConexionDB();
		}

		/// <summary>
		/// Obtiene un usuario por su correo electrónico
		/// </summary>
		public Usuario ObtenerPorCorreo(string correo)
		{
			try
			{
				using (SqlConnection conexion = _conexion.ObtenerConexion())
				{
					string query = @"
						SELECT id_usuario, nombre, correo, contrasena, rol 
						FROM Usuarios 
						WHERE correo = @correo AND activo = 1";

					SqlCommand cmd = new SqlCommand(query, conexion);
					cmd.Parameters.AddWithValue("@correo", correo);

					conexion.Open();
					SqlDataReader reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						return new Usuario
						{
							Id_usuario = reader["id_usuario"].ToString(),
							Nombre = reader["nombre"].ToString(),
							Correo = reader["correo"].ToString(),
							Contrasena = reader["contrasena"].ToString(),
							Rol = reader["rol"].ToString()
						};
					}
				}
				return null;
			}
			catch (SqlException sqlEx)
			{
				System.Diagnostics.Debug.WriteLine($"Error SQL en ObtenerPorCorreo: {sqlEx.Message}");
				throw new Exception($"Error al consultar usuario: {sqlEx.Message}", sqlEx);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error en ObtenerPorCorreo: {ex.Message}");
				throw;
			}
		}

		/// <summary>
		/// Obtiene un usuario por su ID
		/// </summary>
		public Usuario ObtenerPorId(string idUsuario)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(idUsuario))
					return null;

				using (SqlConnection conexion = _conexion.ObtenerConexion())
				{
					string query = @"
						SELECT id_usuario, nombre, correo, contrasena, rol 
						FROM Usuarios 
						WHERE id_usuario = @id_usuario AND activo = 1";

					SqlCommand cmd = new SqlCommand(query, conexion);

					if (int.TryParse(idUsuario, out int id))
					{
						cmd.Parameters.AddWithValue("@id_usuario", id);
					}
					else
					{
						return null;
					}

					conexion.Open();
					SqlDataReader reader = cmd.ExecuteReader();

					if (reader.Read())
					{
						return new Usuario
						{
							Id_usuario = reader["id_usuario"].ToString(),
							Nombre = reader["nombre"].ToString(),
							Correo = reader["correo"].ToString(),
							Contrasena = reader["contrasena"].ToString(),
							Rol = reader["rol"].ToString()
						};
					}
				}
				return null;
			}
			catch (SqlException sqlEx)
			{
				System.Diagnostics.Debug.WriteLine($"Error SQL en ObtenerPorId: {sqlEx.Message}");
				throw new Exception($"Error al consultar usuario: {sqlEx.Message}", sqlEx);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error en ObtenerPorId: {ex.Message}");
				throw;
			}
		}

		/// <summary>
		/// Obtiene todos los usuarios activos de la base de datos
		/// </summary>
		public List<Usuario> ObtenerTodos()
		{
			List<Usuario> usuarios = new List<Usuario>();
			try
			{
				using (SqlConnection conexion = _conexion.ObtenerConexion())
				{
					string query = @"
						SELECT id_usuario, nombre, correo, contrasena, rol 
						FROM Usuarios 
						WHERE activo = 1
						ORDER BY nombre";

					SqlCommand cmd = new SqlCommand(query, conexion);
					conexion.Open();
					SqlDataReader reader = cmd.ExecuteReader();

					while (reader.Read())
					{
						usuarios.Add(new Usuario
						{
							Id_usuario = reader["id_usuario"].ToString(),
							Nombre = reader["nombre"].ToString(),
							Correo = reader["correo"].ToString(),
							Contrasena = reader["contrasena"].ToString(),
							Rol = reader["rol"].ToString()
						});
					}
				}
				return usuarios;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error en ObtenerTodos: {ex.Message}");
				throw;
			}
		}

		/// <summary>
		/// Inserta un nuevo usuario en la base de datos
		/// </summary>
		public bool Insertar(Usuario usuario)
		{
			try
			{
				if (usuario == null || string.IsNullOrWhiteSpace(usuario.Correo))
					return false;

				using (SqlConnection conexion = _conexion.ObtenerConexion())
				{
					string query = @"
						INSERT INTO Usuarios (nombre, correo, contrasena, rol, activo)
						VALUES (@nombre, @correo, @contrasena, @rol, 1)";

					SqlCommand cmd = new SqlCommand(query, conexion);
					cmd.Parameters.AddWithValue("@nombre", usuario.Nombre ?? "");
					cmd.Parameters.AddWithValue("@correo", usuario.Correo);
					cmd.Parameters.AddWithValue("@contrasena", usuario.Contrasena ?? "");
					cmd.Parameters.AddWithValue("@rol", usuario.Rol ?? "Usuario");

					conexion.Open();
					int result = cmd.ExecuteNonQuery();

					return result > 0;
				}
			}
			catch (SqlException sqlEx)
			{
				System.Diagnostics.Debug.WriteLine($"Error SQL en Insertar: {sqlEx.Message}");
				throw new Exception($"Error al insertar usuario: {sqlEx.Message}", sqlEx);
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error en Insertar: {ex.Message}");
				throw;
			}
		}

		/// <summary>
		/// Actualiza un usuario existente
		/// </summary>
		public bool Actualizar(Usuario usuario)
		{
			try
			{
				if (usuario == null || string.IsNullOrWhiteSpace(usuario.Id_usuario))
					return false;

				using (SqlConnection conexion = _conexion.ObtenerConexion())
				{
					string query = @"
						UPDATE Usuarios 
						SET nombre = @nombre, correo = @correo, contrasena = @contrasena, rol = @rol
						WHERE id_usuario = @id_usuario";

					SqlCommand cmd = new SqlCommand(query, conexion);
					cmd.Parameters.AddWithValue("@nombre", usuario.Nombre ?? "");
					cmd.Parameters.AddWithValue("@correo", usuario.Correo ?? "");
					cmd.Parameters.AddWithValue("@contrasena", usuario.Contrasena ?? "");
					cmd.Parameters.AddWithValue("@rol", usuario.Rol ?? "Usuario");
					cmd.Parameters.AddWithValue("@id_usuario", int.Parse(usuario.Id_usuario));

					conexion.Open();
					int result = cmd.ExecuteNonQuery();

					return result > 0;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error en Actualizar: {ex.Message}");
				throw;
			}
		}

		/// <summary>
		/// Desactiva un usuario (borrado lógico)
		/// </summary>
		public bool Eliminar(string idUsuario)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(idUsuario))
					return false;

				using (SqlConnection conexion = _conexion.ObtenerConexion())
				{
					string query = "UPDATE Usuarios SET activo = 0 WHERE id_usuario = @id_usuario";

					SqlCommand cmd = new SqlCommand(query, conexion);
					cmd.Parameters.AddWithValue("@id_usuario", int.Parse(idUsuario));

					conexion.Open();
					int result = cmd.ExecuteNonQuery();

					return result > 0;
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error en Eliminar: {ex.Message}");
				throw;
			}
		}
	}
}
```

---

## 🔐 IMPORTANTE: Seguridad

### ⚠️ El código actual compara contraseñas en texto plano

**NUNCA** hagas esto en producción. Debes implementar hash de contraseñas.

#### Opción 1: Usar BCrypt (Recomendado)

1. Instala el paquete NuGet:
   ```
   Install-Package BCrypt.Net-Next
   ```

2. Actualiza el método en UsuarioService:
   ```csharp
   public Usuario Loguear(string correo, string contrasena)
   {
	   try
	   {
		   if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(contrasena))
			   return null;

		   Usuario usuario = _usuarioRepository.ObtenerPorCorreo(correo);

		   if (usuario != null && BCrypt.Net.BCrypt.Verify(contrasena, usuario.Contrasena))
		   {
			   return usuario;
		   }

		   return null;
	   }
	   catch (Exception ex)
	   {
		   System.Diagnostics.Debug.WriteLine($"Error en Loguear: {ex.Message}");
		   return null;
	   }
   }
   ```

3. Al guardar contraseña (en un futuro método de registro):
   ```csharp
   usuario.Contrasena = BCrypt.Net.BCrypt.HashPassword(contrasenaPlana);
   ```

---

## 🧪 Pruebas

### Prueba 1: Verificar Conexión a Base de Datos

En Program.cs, agrega temporalmente (para debugging):
```csharp
var conexion = new ConexionDB();
var resultado = conexion.ProbarConexion();
Console.WriteLine(resultado);
```

### Prueba 2: Probar Login

1. Navega a: `http://localhost:5000/Usuario/Login`
2. Ingresa:
   - Correo: `admin@mascotasegura.com`
   - Contraseña: `admin123`
3. Deberías ser redirigido a Home si funciona correctamente

---

## 📝 Checklist de Implementación

- [ ] Crear base de datos SQL Server
- [ ] Ejecutar script SQL para crear tabla Usuarios
- [ ] Insertar datos de prueba
- [ ] Reemplazar código de UsuarioRepository.cs
- [ ] Probar conexión a BD
- [ ] Probar login funcional
- [ ] Implementar encriptación de contraseñas (BCrypt)
- [ ] Agregar pruebas unitarias
- [ ] Revisar logs de errores

