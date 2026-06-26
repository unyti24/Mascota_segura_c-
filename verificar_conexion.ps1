#!/usr/bin/env powershell

# Script para verificar la conexión a SQL Server
# Ejecutar en PowerShell

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "VERIFICACIÓN DE CONEXIÓN A SQL SERVER" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Paso 1: Verificar si SQL Server está corriendo
Write-Host "[1/5] Verificando si SQL Server está corriendo..." -ForegroundColor Yellow
$sqlService = Get-Service -Name "MSSQL`$SQLEXPRESS" -ErrorAction SilentlyContinue

if ($null -eq $sqlService) {
	Write-Host "❌ SQL Server Express no encontrado" -ForegroundColor Red
	Write-Host "   Instancia esperada: MSSQL$SQLEXPRESS" -ForegroundColor Red
	Write-Host ""
	Write-Host "Instancias disponibles:" -ForegroundColor Yellow
	Get-Service -Name "MSSQL*" | Select-Object Name, Status | Format-Table
} else {
	Write-Host "✅ Servicio encontrado: $($sqlService.Name)" -ForegroundColor Green
	Write-Host "   Estado: $($sqlService.Status)" -ForegroundColor Green

	if ($sqlService.Status -ne "Running") {
		Write-Host "⚠️  El servicio NO está corriendo" -ForegroundColor Red
		Write-Host "   Iniciando servicio..." -ForegroundColor Yellow
		Start-Service -Name "MSSQL`$SQLEXPRESS" -ErrorAction SilentlyContinue
		Start-Sleep -Seconds 3
	} else {
		Write-Host "✅ Servicio está CORRIENDO" -ForegroundColor Green
	}
}

Write-Host ""

# Paso 2: Verificar conectividad básica con SQL Server
Write-Host "[2/5] Verificando conectividad a SQL Server..." -ForegroundColor Yellow

try {
	$connectionString = "Server=localhost\SQLEXPRESS;Integrated Security=true;Connect Timeout=5;"
	$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
	$connection.Open()

	if ($connection.State -eq "Open") {
		Write-Host "✅ Conexión exitosa a SQL Server" -ForegroundColor Green
		Write-Host "   Servidor: $($connection.DataSource)" -ForegroundColor Green
		Write-Host "   DB actual: $($connection.Database)" -ForegroundColor Green

		# Paso 3: Verificar si la base de datos existe
		Write-Host ""
		Write-Host "[3/5] Verificando base de datos 'mascota_segura'..." -ForegroundColor Yellow

		$command = $connection.CreateCommand()
		$command.CommandText = "SELECT name FROM sys.databases WHERE name = 'mascota_segura'"
		$result = $command.ExecuteScalar()

		if ($null -ne $result) {
			Write-Host "✅ Base de datos 'mascota_segura' encontrada" -ForegroundColor Green

			# Paso 4: Verificar si la tabla Usuarios existe
			Write-Host ""
			Write-Host "[4/5] Verificando tabla 'Usuarios'..." -ForegroundColor Yellow

			$command.CommandText = @"
			SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
			WHERE TABLE_SCHEMA = 'dbo' 
			AND TABLE_NAME = 'Usuarios'
			AND TABLE_CATALOG = 'mascota_segura'
"@
			$result = $command.ExecuteScalar()

			if ($null -ne $result) {
				Write-Host "✅ Tabla 'Usuarios' encontrada" -ForegroundColor Green

				# Paso 5: Contar registros
				Write-Host ""
				Write-Host "[5/5] Contando registros en tabla 'Usuarios'..." -ForegroundColor Yellow

				$command.CommandText = "SELECT COUNT(*) FROM [mascota_segura].[dbo].[Usuarios]"
				$count = $command.ExecuteScalar()

				Write-Host "✅ Tabla contiene $count registro(s)" -ForegroundColor Green

				# Mostrar estructura de la tabla
				Write-Host ""
				Write-Host "Estructura de la tabla Usuarios:" -ForegroundColor Cyan
				$command.CommandText = @"
				SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE 
				FROM INFORMATION_SCHEMA.COLUMNS 
				WHERE TABLE_SCHEMA = 'dbo' 
				AND TABLE_NAME = 'Usuarios'
				AND TABLE_CATALOG = 'mascota_segura'
				ORDER BY ORDINAL_POSITION
"@
				$dataTable = New-Object System.Data.DataTable
				$adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
				$adapter.Fill($dataTable) | Out-Null

				$dataTable | Format-Table -AutoSize

			} else {
				Write-Host "❌ La tabla 'Usuarios' NO existe" -ForegroundColor Red
				Write-Host "   Ejecuta el script SQL para crearla:" -ForegroundColor Yellow
				Write-Host ""
				Write-Host "   CREATE TABLE Usuarios (" -ForegroundColor Gray
				Write-Host "       id_usuario INT PRIMARY KEY IDENTITY(1,1)," -ForegroundColor Gray
				Write-Host "       nombre NVARCHAR(100) NOT NULL," -ForegroundColor Gray
				Write-Host "       correo NVARCHAR(100) NOT NULL UNIQUE," -ForegroundColor Gray
				Write-Host "       contrasena NVARCHAR(255) NOT NULL," -ForegroundColor Gray
				Write-Host "       rol NVARCHAR(50) NOT NULL DEFAULT 'Usuario'," -ForegroundColor Gray
				Write-Host "       activo BIT DEFAULT 1" -ForegroundColor Gray
				Write-Host "   );" -ForegroundColor Gray
			}
		} else {
			Write-Host "❌ La base de datos 'mascota_segura' NO existe" -ForegroundColor Red
			Write-Host "   Se encontraron estas bases de datos:" -ForegroundColor Yellow

			$command.CommandText = "SELECT name FROM sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')"
			$dataTable = New-Object System.Data.DataTable
			$adapter = New-Object System.Data.SqlClient.SqlDataAdapter($command)
			$adapter.Fill($dataTable) | Out-Null

			if ($dataTable.Rows.Count -gt 0) {
				$dataTable | Format-Table -AutoSize
			} else {
				Write-Host "   (No se encontraron otras bases de datos)" -ForegroundColor Gray
			}
		}

		$connection.Close()
	}
} catch {
	Write-Host "❌ Error de conexión: $($_.Exception.Message)" -ForegroundColor Red

	# Sugerencias
	Write-Host ""
	Write-Host "Soluciones posibles:" -ForegroundColor Yellow
	Write-Host "1. Verificar que SQL Server Express esté instalado" -ForegroundColor Gray
	Write-Host "2. Iniciar el servicio: Start-Service -Name 'MSSQL$SQLEXPRESS'" -ForegroundColor Gray
	Write-Host "3. Verificar el nombre de la instancia" -ForegroundColor Gray
	Write-Host "4. Verificar permisos de autenticación Windows" -ForegroundColor Gray
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "FIN DE VERIFICACIÓN" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
