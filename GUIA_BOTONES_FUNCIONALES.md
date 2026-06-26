# 🎯 GUÍA RÁPIDA: QUÉ HACE CADA BOTÓN AHORA

## Antes (Diseño sin funcionalidad)
❌ Los botones no hacían nada
❌ El menú era estático
❌ No había interacción con BD

## Ahora (Diseño completamente funcional) ✅

---

## 📊 NAVEGACIÓN PRINCIPAL

### Botón "Inicio"
```
Click → /
Resultado → Vuelve a la página de inicio
```

### Botón "Adopción"
```
Click → /Adopcion
Resultado → Muestra 4 mascotas disponibles
		   Cada mascota tiene botón "Solicitar Adopción"
```

### Botón "Tienda"
```
Click → /Tienda
Resultado → Muestra 4 productos de demostración
		   Cada producto tiene botón "Agregar al Carrito"
```

### Botón "Agendar Cita"
```
Click → /Citas/Agendar
Resultado → Si NO estás logueado → Redirige a Login
		   Si SÍ estás logueado → Abre formulario para agendar
```

---

## 🔑 SISTEMA DE LOGIN

### Botón "Iniciar Sesión" (No logueado)
```
Click → /Usuario/Login
Resultado → Formulario de login
		   Ingresa: correo y contraseña
		   Click "Validar" → Valida en BD
		   Si correcto → Redirige a Inicio + guarda sesión
		   Si incorrecto → Muestra error
```

### Menu de Usuario (Estando logueado)
```
Se muestra:
  - Tu nombre (amarillo)
  - Botón "🛒 Carrito" (si hay productos)
  - Botón "Cerrar Sesión"
```

### Botón "Cerrar Sesión"
```
Click → /Usuario/Logout
Resultado → Borra sesión
		   Redirige a Inicio
		   Menú vuelve al estado de "No logueado"
```

---

## 🐾 EN LA SECCIÓN ADOPCIÓN

### Botón "Solicitar Adopción"
```
Click → /Adopcion/Solicitar/[id]
Resultado → Abre formulario con campos:
			- Nombre de la Mascota
			- Tipo de Mascota
			- Raza
			- Tipo de Vivienda
			- ¿Has tenido mascotas antes?
			- Referencias/Comentarios
			Click "Enviar Solicitud" → Confirma y vuelve a listado
```

---

## 🛒 EN LA SECCIÓN TIENDA

### Botón "Agregar" (En cada producto)
```
Click → POST /Tienda/AgregarAlCarrito
Resultado → Producto se agrega a carrito (en sesión)
		   El botón "🛒 Carrito" aparece en la barra con contador
		   Redirige automáticamente a VerCarrito
```

### En el Carrito

#### Botón "↻" (Actualizar cantidad)
```
Cambias el número
Click ↻ → POST /Tienda/ActualizarCarrito
Resultado → Se actualiza la cantidad
		   Se recalcula el total
```

#### Botón "❌" (Eliminar)
```
Click → POST /Tienda/ActualizarCarrito (cantidad=0)
Resultado → Producto se borra del carrito
		   Se recalcula el total
```

#### Botón "Proceder al Pago"
```
Click → /Tienda/Checkout
Resultado → Si NO estás logueado → Redirige a Login
		   Si SÍ estás logueado → Abre formulario con:
							   - Dirección
							   - Ciudad
							   - Método de Pago
							   - Datos de Facturación
		   Resumen del pedido a la derecha con total
```

#### Botón "Confirmar Pedido"
```
Click → POST /Tienda/ConfirmarPedido
Resultado → Se procesa el pedido
		   Se borra el carrito
		   Muestra página de confirmación
		   Botones: "Continuar Comprando" o "Ir al Inicio"
```

---

## 📅 EN LA SECCIÓN CITAS

### Ver Mis Citas
```
Click "Agendar Cita" (logueado) → /Citas
Resultado → Listado de citas del usuario
		   Cada cita muestra:
		   - Veterinario
		   - Fecha
		   - Hora
		   - Motivo
		   - Botón "Cancelar Cita"
```

### Botón "+ Nueva Cita"
```
Click → /Citas/Agendar
Resultado → Formulario con campos:
		   - Veterinario (select con 4 opciones)
		   - Fecha (date picker, no pasadas)
		   - Hora (time picker)
		   - Motivo (select con opciones)
		   - Observaciones (textarea)
		   Click "Agendar Cita" → Se guarda en sesión y redirige
```

### Botón "Cancelar Cita"
```
Click → POST /Citas/Cancelar/[id]
Resultado → Pide confirmación
		   Si confirmas → Borra la cita y actualiza listado
```

---

## 🔄 FLUJO COMPLETO DE UN USUARIO

```
1. Entra a www.mascotasegura.local
2. Ve menú sin "Carrito" ni nombre
3. Click en "Adopción" → Ve mascotas
4. Intenta click en "Agendar Cita" → Redirige a Login
5. Completa login con: admin@test.com / admin123
6. Aparece "¡Hola, admin!" en la barra
7. Click en "Tienda" → Ve productos
8. Agrega 2 productos → Botón "Carrito" aparece
9. Click "Carrito" → Ve carrito con productos
10. Click "Proceder al Pago" → Checkout
11. Llena formulario y Click "Confirmar Pedido"
12. Ve página de confirmación
13. Click "Ir al Inicio"
14. Click en "Agendar Cita" → Ahora sí funciona (está logueado)
15. Completa formulario y "Agendar Cita"
16. Ve "Mis Citas" con la cita creada
17. Click "Cerrar Sesión"
18. Menú vuelve a estado inicial (sin nombre, sin carrito)
```

---

## ✅ TODO FUNCIONA

| Sección | Estado |
|---------|--------|
| **Navegación** | ✅ Dinámica según login |
| **Login/Logout** | ✅ Funcional |
| **Adopción** | ✅ Listado + Solicitud |
| **Tienda** | ✅ Catálogo + Carrito + Checkout |
| **Citas** | ✅ Listado + Agendar + Cancelar |
| **Carrito** | ✅ En sesión (actualizar/eliminar) |
| **Sesión de Usuario** | ✅ Guarda nombre, correo, rol |

---

## 🚀 LISTO PARA PROBAR

¡Ahora mismo puedes ejecutar la aplicación y todo funciona!

```powershell
dotnet run
```

Luego navega a `https://localhost:7XXX` y comienza a explorar.

**¡El diseño está conectado! 🎉**

