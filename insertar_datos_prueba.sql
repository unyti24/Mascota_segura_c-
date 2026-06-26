-- ===================================================
-- SCRIPT: Insertar Datos de Prueba - Mascota Segura
-- Base de Datos: mascota_segura
-- Tabla: usuarios
-- ===================================================

USE mascota_segura;

-- Limpiar datos anteriores (opcional)
-- DELETE FROM usuarios;

-- Insertar usuarios de prueba
INSERT INTO usuarios (nombre, correo, contrasena, rol)
VALUES 
	('Administrador', 'admin@mascotasegura.com', 'admin123', 'Administrador'),
	('Usuario Prueba', 'usuario@mascotasegura.com', 'usuario123', 'Usuario'),
	('Veterinario', 'vet@mascotasegura.com', 'vet123', 'Veterinario'),
	('Recepcionista', 'recepcion@mascotasegura.com', 'recepcion123', 'Recepcionista');

-- Verificar que los datos se insertaron correctamente
SELECT 
	id_usuario,
	nombre,
	correo,
	contrasena,
	rol
FROM usuarios
ORDER BY id_usuario;

-- Contar registros
SELECT COUNT(*) AS 'Total de Usuarios' FROM usuarios;

-- ===================================================
-- NOTA: Estos datos están en TEXTO PLANO por pruebas
-- EN PRODUCCIÓN, DEBE ENCRIPTARSE CON BCRYPT
-- ===================================================
