# Script de prueba para el API REST de Clientes
# Asegúrese de que el API esté ejecutándose en https://localhost:7265

$baseUrl = "https://localhost:7265/api/clientes"

# Ignorar certificados SSL para pruebas locales
if (-not ([System.Management.Automation.PSTypeName]'ServerCertificateValidationCallback').Type) {
    $certCallback = @"
    using System;
    using System.Net;
    using System.Net.Security;
    using System.Security.Cryptography.X509Certificates;
    public class ServerCertificateValidationCallback
    {
        public static void Ignore()
        {
            if(ServicePointManager.ServerCertificateValidationCallback ==null)
            {
                ServicePointManager.ServerCertificateValidationCallback += 
                    delegate
                    (
                        Object obj, 
                        X509Certificate certificate, 
                        X509Chain chain, 
                        SslPolicyErrors errors
                    )
                    {
                        return true;
                    };
            }
        }
    }
"@
    Add-Type $certCallback
}

[ServerCertificateValidationCallback]::Ignore()

Write-Host "=== PRUEBAS DEL API REST DE CLIENTES ===" -ForegroundColor Green
Write-Host ""

# Función para hacer requests HTTP
function Invoke-ApiRequest {
    param(
        [string]$Method,
        [string]$Uri,
        [object]$Body = $null
    )
    
    try {
        $headers = @{
            'Content-Type' = 'application/json'
        }
        
        if ($Body) {
            $jsonBody = $Body | ConvertTo-Json
            $response = Invoke-RestMethod -Uri $Uri -Method $Method -Headers $headers -Body $jsonBody
        } else {
            $response = Invoke-RestMethod -Uri $Uri -Method $Method -Headers $headers
        }
        
        return $response
    }
    catch {
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
        return $null
    }
}

# Test 1: Obtener todos los clientes
Write-Host "1. Obteniendo todos los clientes..." -ForegroundColor Yellow
$clientes = Invoke-ApiRequest -Method GET -Uri $baseUrl
if ($clientes) {
    Write-Host "✓ Se obtuvieron $($clientes.Count) clientes" -ForegroundColor Green
    $clientes | ForEach-Object {
        Write-Host "  - ID: $($_.Id), Nombre: $($_.Nombre) $($_.Apellido), DNI: $($_.DNI)" -ForegroundColor Cyan
    }
} else {
    Write-Host "✗ Error al obtener clientes" -ForegroundColor Red
}
Write-Host ""

# Test 2: Crear un nuevo cliente
Write-Host "2. Creando un nuevo cliente..." -ForegroundColor Yellow
$nuevoCliente = @{
    nombre = "Carlos"
    apellido = "Rodriguez"
    dni = "11223344"
    email = "carlos.rodriguez@email.com"
    telefono = "1134567890"
    direccion = "Av. Libertador 1000, CABA"
}

$clienteCreado = Invoke-ApiRequest -Method POST -Uri $baseUrl -Body $nuevoCliente
if ($clienteCreado) {
    Write-Host "✓ Cliente creado exitosamente con ID: $($clienteCreado.Id)" -ForegroundColor Green
    $clienteId = $clienteCreado.Id
} else {
    Write-Host "✗ Error al crear cliente" -ForegroundColor Red
    $clienteId = $null
}
Write-Host ""

# Test 3: Obtener cliente por ID
if ($clienteId) {
    Write-Host "3. Obteniendo cliente por ID ($clienteId)..." -ForegroundColor Yellow
    $cliente = Invoke-ApiRequest -Method GET -Uri "$baseUrl/$clienteId"
    if ($cliente) {
        Write-Host "✓ Cliente obtenido: $($cliente.Nombre) $($cliente.Apellido)" -ForegroundColor Green
    } else {
        Write-Host "✗ Error al obtener cliente por ID" -ForegroundColor Red
    }
    Write-Host ""
}

# Test 4: Obtener cliente por DNI
Write-Host "4. Obteniendo cliente por DNI (12345678)..." -ForegroundColor Yellow
$clientePorDni = Invoke-ApiRequest -Method GET -Uri "$baseUrl/dni/12345678"
if ($clientePorDni) {
    Write-Host "✓ Cliente obtenido por DNI: $($clientePorDni.Nombre) $($clientePorDni.Apellido)" -ForegroundColor Green
} else {
    Write-Host "✗ Error al obtener cliente por DNI" -ForegroundColor Red
}
Write-Host ""

# Test 5: Actualizar cliente
if ($clienteId) {
    Write-Host "5. Actualizando cliente (ID: $clienteId)..." -ForegroundColor Yellow
    $clienteActualizado = @{
        nombre = "Carlos Alberto"
        apellido = "Rodriguez"
        dni = "11223344"
        email = "carlos.alberto.rodriguez@email.com"
        telefono = "1134567890"
        direccion = "Av. Libertador 1500, CABA"
    }
    
    $resultado = Invoke-ApiRequest -Method PUT -Uri "$baseUrl/$clienteId" -Body $clienteActualizado
    if ($resultado) {
        Write-Host "✓ Cliente actualizado exitosamente" -ForegroundColor Green
    } else {
        Write-Host "✗ Error al actualizar cliente" -ForegroundColor Red
    }
    Write-Host ""
}

# Test 6: Intentar crear cliente con DNI duplicado
Write-Host "6. Intentando crear cliente con DNI duplicado..." -ForegroundColor Yellow
$clienteDuplicado = @{
    nombre = "Juan"
    apellido = "Duplicado"
    dni = "12345678"  # DNI que ya existe
    email = "duplicado@email.com"
}

$resultado = Invoke-ApiRequest -Method POST -Uri $baseUrl -Body $clienteDuplicado
if ($resultado) {
    Write-Host "✗ ERROR: Se permitió crear cliente con DNI duplicado" -ForegroundColor Red
} else {
    Write-Host "✓ Validación correcta: No se permite DNI duplicado" -ForegroundColor Green
}
Write-Host ""

# Test 7: Eliminar cliente (si se creó)
if ($clienteId) {
    Write-Host "7. Eliminando cliente (ID: $clienteId)..." -ForegroundColor Yellow
    try {
        $response = Invoke-WebRequest -Uri "$baseUrl/$clienteId" -Method DELETE -Headers @{'Content-Type'='application/json'} -UseBasicParsing
        if ($response.StatusCode -eq 204) {
            Write-Host "✓ Cliente eliminado exitosamente" -ForegroundColor Green
        }
    }
    catch {
        Write-Host "✗ Error al eliminar cliente: $($_.Exception.Message)" -ForegroundColor Red
    }
    Write-Host ""
}

# Test final: Obtener todos los clientes nuevamente
Write-Host "8. Verificando estado final - Obteniendo todos los clientes..." -ForegroundColor Yellow
$clientesFinales = Invoke-ApiRequest -Method GET -Uri $baseUrl
if ($clientesFinales) {
    Write-Host "✓ Se obtuvieron $($clientesFinales.Count) clientes finales" -ForegroundColor Green
    $clientesFinales | ForEach-Object {
        $estado = if ($_.Activo) { "Activo" } else { "Inactivo" }
        Write-Host "  - ID: $($_.Id), Nombre: $($_.Nombre) $($_.Apellido), DNI: $($_.DNI), Estado: $estado" -ForegroundColor Cyan
    }
} else {
    Write-Host "✗ Error al obtener clientes finales" -ForegroundColor Red
}

Write-Host ""
Write-Host "=== PRUEBAS COMPLETADAS ===" -ForegroundColor Green
Write-Host "Para ver la documentación completa del API, visite: https://localhost:7265/swagger" -ForegroundColor Cyan 