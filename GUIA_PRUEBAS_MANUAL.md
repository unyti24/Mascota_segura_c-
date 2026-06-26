# 🧪 GUÍA DE PRUEBAS MANUAL

## Requisitos Previos

### ✅ Base de Datos Poblada
```sql
USE mascota_segura;

-- Verificar que existe la tabla usuarios
SELECT * FROM usuarios;

-- Si está vacía, insertar datos:
INSERT INTO usuarios (nombre, correo, contrasena, rol)
VALUES 
	('Admin', 'admin@mascotasegura.com', 'admin123', 'Administrador'),
	('Usuario Prueba', 'usuario@mascotasegura.com', 'usuario123', 'Usuario');

SELECT * FROM usuarios;
```

### ✅ Aplicación Compila
```powershell
dotnet build
# Resultado esperado: "Compilación correcta"
```

---

## 🚀 EJECUTAR LA APLICACIÓN

```powershell
# En la carpeta raíz de la solución
dotnet run

# Salida esperada:
# info: Microsoft.Hosting.Lifetime[14]
#       Now listening on: https://localhost:7XXX
#       Now listening on: http://localhost:5XXX
```

Luego abre:
```
https://localhost:7XXX
```

---

## 📋 PLAN DE PRUEBAS

### ✅ TEST 1: Navegar sin Login

**Pasos:**
1. Abre https://localhost:7XXX
2. Verifica que ves:
   - Logo "🐾 Mascota Segura"
   - Menú: Inicio, Adopción, Tienda, Citas
   - Botón amarillo "Iniciar Sesión"

**Resultado esperado:**
- ✅ Ves menú completo
- ✅ Ves botón "Iniciar Sesión"
- ✅ NO ves carrito ni nombre

**Si falla:**
- Verifica que Layout.cshtml está actualizado
- Ejecuta `dotnet clean` y `dotnet build`

---

### ✅ TEST 2: Intentar Acceder a Citas sin Login

**Pasos:**
1. Click en "Agendar Cita"

**Resultado esperado:**
- ⏩ Redirige automáticamen a /Usuario/Login
- ✅ Ves formulario de login

**Si falla:**
- Verifica `CitasController.cs` tiene protección
- Reinicia la aplicación

---

### ✅ TEST 3: Login Exitoso

**Pasos:**
1. Formulario de login debe estar visible
2. Ingresa:
   - Correo: `admin@mascotasegura.com`
   - Contraseña: `admin123`
3. Click "Validar"

**Resultado esperado:**
- ✅ Login exitoso
- ✅ Redirige a /Home/Index
- ✅ En la barra de navegación ves: "¡Hola, Admin!"
- ✅ Aparecen botones: "🛒 Carrito" y "Cerrar Sesión"

**Si falla:**
- Verifica que los datos en BD existen
- Revisa que el correo y contraseña coinciden
- Revisa sesión en UsuarioController.cs

---

### ✅ TEST 4: Navegación Después de Login

**Pasos:**
1. Estando logueado
2. Click en "Adopción"

**Resultado esperado:**
- ✅ Ves listado de 4 mascotas
- ✅ Cada mascota tiene botón "Solicitar Adopción"
- ✅ Las tarjetas tienen efectos hover

**Si falla:**
- Verifica `AdopcionController.cs` tiene acción `Index()`
- Verifica `Views/Adopcion/Index.cshtml` existe

---

### ✅ TEST 5: Solicitar Adopción

**Pasos:**
1. Click "Solicitar Adopción" en cualquier mascota

**Resultado esperado:**
- ✅ Redirige a formulario en `/Adopcion/Solicitar/[id]`
- ✅ Ves campos: Nombre, Tipo, Raza, Vivienda, Experiencia, Referencias
- ✅ Hay botón "Enviar Solicitud"

**Completar y enviar:**
1. Completa los campos con datos de prueba
2. Click "Enviar Solicitud"

**Resultado esperado:**
- ✅ Vuelve a `/Adopcion/Index`
- ✅ Ves mensaje de confirmación

**Si falla:**
- Verifica `AdopcionController.cs` tiene acciones
- Verifica vistas existen

---

### ✅ TEST 6: Navegar a Tienda

**Pasos:**
1. Click "Tienda"

**Resultado esperado:**
- ✅ Ves listado de 4 productos
- ✅ Cada producto muestra: Nombre, Descripción, Precio
- ✅ Hay botón "🛒 Agregar" en cada producto

**Si falla:**
- Verifica `TiendaController.cs` método `Index()`
- Verifica datos de productos en el controller

---

### ✅ TEST 7: Agregar al Carrito

**Pasos:**
1. Click "Agregar" en "Comida Premium Perros"
2. Click "Agregar" en "Juguete para Perros"

**Resultado esperado:**
- ✅ Después de cada click → Redirige a `/Tienda/VerCarrito`
- ✅ En la barra aparece "🛒 Carrito"
- ✅ Ves tabla con los productos agregados
- ✅ Muestra: Nombre, Precio, Cantidad, Subtotal

**Si falla:**
- Verifica `TiendaController.cs` método `AgregarAlCarrito()`
- Verifica sesión se abre correctamente
- Revisa `SessionExtensions` en el controller

---

### ✅ TEST 8: Modificar Carrito

**Pasos - Actualizar Cantidad:**
1. En el carrito, cambia cantidad de un producto a 3
2. Click botón "↻"

**Resultado esperado:**
- ✅ Se actualiza la cantidad
- ✅ Se recalcula subtotal
- ✅ Se recalcula total

**Pasos - Eliminar Producto:**
1. Click botón rojo "❌" en un producto

**Resultado esperado:**
- ✅ Producto se borra del carrito
- ✅ Se recalcula total
- ✅ Si carrito queda vacío, muestra mensaje

**Si falla:**
- Verifica `ActualizarCarrito()` en controller
- Verifica lógica de eliminación

---

### ✅ TEST 9: Checkout

**Pasos:**
1. Teniendo productos en carrito
2. Click "Proceder al Pago"

**Resultado esperado:**
- ✅ Redirige a `/Tienda/Checkout`
- ✅ Ves formulario con campos:
  - Dirección
  - Ciudad
  - Método de Pago (select)
  - Nombre
  - Correo
  - Teléfono
- ✅ A la derecha: Resumen con productos y total
- ✅ Total incluye: Precio de productos + Impuesto 8% + Envío $5

**Si falla:**
- Verifica que user está logueado
- Verifica que hay productos en carrito
- Verifica `Checkout()` en controller

---

### ✅ TEST 10: Confirmar Pedido

**Pasos:**
1. Completa el formulario con datos:
   - Dirección: Calle 123, Apto 5
   - Ciudad: Mi Ciudad
   - Método: Tarjeta de Crédito
   - Nombre: Admin
   - Correo: admin@test.com
   - Teléfono: 1234567890
2. Marca checkbox "Acepto términos"
3. Click "Confirmar Pedido"

**Resultado esperado:**
- ✅ Redirige a `/Tienda/PedidoConfirmado`
- ✅ Ves página con:
  - Ícono ✅ grande
  - Mensaje "¡Pedido Confirmado!"
  - Detalles del envío
  - Método de pago
  - Botones: "Continuar Comprando" e "Ir al Inicio"
- ✅ **Carrito se vacía** (puedes volver a tienda y ver que está vacío)

**Si falla:**
- Verifica `ConfirmarPedido()` en controller
- Verifica `HttpContext.Session.Remove("Carrito")`

---

### ✅ TEST 11: Navegar a Citas

**Pasos:**
1. Click "Agendar Cita"

**Resultado esperado:**
- ✅ Redirige a `/Citas/Index`
- ✅ Ves listado vacío (no hay citas)
- ✅ Botón "+ Nueva Cita"

**Si falla:**
- Verifica que estás logueado
- Verifica `CitasController.cs` método `Index()`

---

### ✅ TEST 12: Agendar Nueva Cita

**Pasos:**
1. Click "+ Nueva Cita"

**Resultado esperado:**
- ✅ Redirige a `/Citas/Agendar`
- ✅ Ves formulario con:
  - Veterinario (select con 4 opciones)
  - Fecha (date picker, no permite fechas pasadas)
  - Hora (time picker)
  - Motivo (select con opciones)
  - Observaciones (textarea)
  - Botón "Agendar Cita"

**Completar y agendar:**
1. Selecciona: Dr. Carlos Pérez
2. Fecha: Selecciona una fecha futura
3. Hora: 14:30
4. Motivo: Check-up General
5. Observaciones: Mi mascota tiene pulgas
6. Click "Agendar Cita"

**Resultado esperado:**
- ✅ Redirige a `/Citas/Index`
- ✅ Ves la cita en el listado
- ✅ Muestra: Veterinario, Fecha, Hora, Motivo
- ✅ Hay botón "Cancelar Cita"

**Si falla:**
- Verifica `CitasController.cs` acciones
- Verifica que estás logueado
- Verifica validación de fecha

---

### ✅ TEST 13: Cancelar Cita

**Pasos:**
1. En el listado de citas
2. Click "Cancelar Cita"

**Resultado esperado:**
- ✅ Aparece confirmación "¿Deseas cancelar esta cita?"
- Si confirmas:
  - ✅ Cita se elimina del listado
  - ✅ Ves mensaje de confirmación

**Si falla:**
- Verifica `Cancelar()` en controller
- Verifica que la cita se borra de sesión

---

### ✅ TEST 14: Carrito Desaparece Después de Compra

**Pasos:**
1. (Asumiendo ya hiciste la compra)
2. Intenta click en "🛒 Carrito"

**Resultado esperado:**
- ✅ Carrito está vacío
- ✅ Mensaje: "El carrito está vacío"

---

### ✅ TEST 15: Logout

**Pasos:**
1. Click "Cerrar Sesión"

**Resultado esperado:**
- ✅ Redirige a `/Home/Index`
- ✅ En la barra:
  - ❌ Desaparece tu nombre
  - ❌ Desaparece "🛒 Carrito"
  - ❌ Desaparece "Cerrar Sesión"
  - ✅ Aparece botón "Iniciar Sesión"

**Si falla:**
- Verifica `Logout()` en `UsuarioController.cs`
- Verifica que `HttpContext.Session.Clear()` se ejecuta

---

## 🔍 Verificaciones Finales

### Compilación
```powershell
dotnet clean
dotnet build
# Esperado: "Compilación correcta"
```

### Sin Errores en Consola
La consola no debe mostrar:
- ❌ Excepciones
- ❌ 404 errors
- ❌ 500 errors
- ✅ Solo info de iniciación

### Base de Datos
```sql
-- Verifica que la tabla de usuarios tiene datos
USE mascota_segura;
SELECT * FROM usuarios;
-- Esperado: Al menos 2 registros
```

---

## 📝 Checklist de Validación

```
[ ] ✅ Compilación sin errores
[ ] ✅ TEST 1: Navegar sin login
[ ] ✅ TEST 2: Redirige a login en citas
[ ] ✅ TEST 3: Login exitoso
[ ] ✅ TEST 4: Ver adopción
[ ] ✅ TEST 5: Solicitar adopción
[ ] ✅ TEST 6: Ver tienda
[ ] ✅ TEST 7: Agregar carrito
[ ] ✅ TEST 8: Modificar carrito
[ ] ✅ TEST 9: Ir a checkout
[ ] ✅ TEST 10: Confirmar pedido
[ ] ✅ TEST 11: Ver citas
[ ] ✅ TEST 12: Agendar cita
[ ] ✅ TEST 13: Cancelar cita
[ ] ✅ TEST 14: Carrito vacío
[ ] ✅ TEST 15: Logout
```

---

## 🆘 Si Algo Falla

### Error 404
- Verifica que la ruta existe en el controlador
- Verifica que la vista existe en la carpeta correcta
- Ejecuta `dotnet clean` y `dotnet build`

### Error 500
- Revisa la consola de Visual Studio
- Busca la línea de error exacta
- Verifica que las propiedades del modelo existen

### Carrito No Funciona
- Verifica que `AddSession(...)` está en `Program.cs`
- Verifica que `app.UseSession()` está en el middleware
- Verifica las extensiones `SetObjectAsJson` y `GetObjectFromJson`

### Sesión No se Guarda
- Verifica que `HttpContext.Session.SetString(...)` se ejecuta
- Verifica que no hay `HttpContext.Session.Remove(...)` antes
- Revisa consola para errores de sesión

### Logout No Funciona
- Verifica que `HttpContext.Session.Clear()` está en `Logout()`
- Verifica que redirige a Inicio después
- Limpia cookies del navegador e intenta de nuevo

---

## 🎯 Conclusión

Si todos los tests pasan ✅, **tu aplicación está completamente funcional**.

¡Felicidades! 🎉

