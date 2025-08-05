# Sistema de Gestión de Clientes

## Descripción

Sistema completo de gestión de clientes desarrollado con arquitectura en capas, compuesto por:

- **Frontend MVC**: ASP.NET MVC (.NET Framework 4.8) con vistas responsive
- **API REST**: ASP.NET Web API (.NET 8.0) con arquitectura en capas
- **Base de Datos**: SQL Server LocalDB con Entity Framework Core

## Arquitectura

### Proyecto ClientesAPI (.NET 8.0)
- **Controllers**: Endpoints REST para operaciones CRUD
- **Business**: Capa de negocio con validaciones y lógica empresarial
- **Data**: Capa de acceso a datos con patrón Repository
- **Models**: Entidades y DTOs

### Proyecto WebClientes (.NET Framework 4.8)
- **Controllers**: Controladores MVC que consumen el API
- **Views**: Vistas responsive con Bootstrap
- **Models**: Modelos de vista
- **Services**: Servicios para comunicación con el API

## Requisitos

- Visual Studio 2019 o superior
- .NET Framework 4.8
- .NET 8.0 SDK
- SQL Server LocalDB

## Instalación y Configuración

### 1. Clonar o descargar el proyecto

### 2. Configurar la Base de Datos

El sistema utiliza SQL Server LocalDB. La base de datos se crea automáticamente al ejecutar el API por primera vez.

**Cadena de conexión** (ya configurada en `appsettings.json`):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClientesDB;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

### 3. Ejecutar el API REST

Desde la línea de comandos, navegar al directorio `ClientesAPI`:

```bash
cd ClientesAPI
dotnet run
```

El API estará disponible en: `http://localhost:5249` (HTTP) o `https://localhost:7265` (HTTPS)

### 4. Ejecutar el proyecto MVC

- Abrir la solución `CLIENTES.sln` en Visual Studio
- Establecer `WebClientes` como proyecto de inicio
- Presionar F5 o ejecutar el proyecto

El sitio MVC estará disponible en: `https://localhost:44360`

## Funcionalidades

### API REST (ClientesAPI)

**Endpoints disponibles:**

- `GET /api/clientes` - Obtener todos los clientes
- `GET /api/clientes/{id}` - Obtener cliente por ID
- `GET /api/clientes/dni/{dni}` - Obtener cliente por DNI
- `POST /api/clientes` - Crear nuevo cliente
- `PUT /api/clientes/{id}` - Actualizar cliente
- `DELETE /api/clientes/{id}` - Eliminar cliente (soft delete)

**Documentación Swagger:** `http://localhost:5249/swagger`

### Aplicación MVC (WebClientes)

**Funcionalidades disponibles:**

- **Listar Clientes**: Vista con tabla responsive de todos los clientes
- **Crear Cliente**: Formulario con validaciones para nuevos clientes
- **Ver Detalles**: Vista detallada de la información del cliente
- **Editar Cliente**: Formulario para modificar datos existentes
- **Eliminar Cliente**: Confirmación para eliminación segura

## Estructura de Base de Datos

### Tabla: Clientes

| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Clave primaria (auto-incremento) |
| Nombre | nvarchar(100) | Nombre del cliente (requerido) |
| Apellido | nvarchar(100) | Apellido del cliente (requerido) |
| DNI | nvarchar(20) | DNI único del cliente (requerido) |
| Email | nvarchar(200) | Email del cliente (opcional) |
| Telefono | nvarchar(20) | Teléfono del cliente (opcional) |
| Direccion | nvarchar(500) | Dirección del cliente (opcional) |
| FechaCreacion | datetime2 | Fecha de creación (automática) |
| FechaModificacion | datetime2 | Fecha de última modificación |
| Activo | bit | Estado del registro (soft delete) |

### Datos de Prueba

El sistema incluye 2 clientes de prueba:
- Juan Pérez (DNI: 12345678)
- María González (DNI: 87654321)

## Tecnologías Utilizadas

### Backend (API REST)
- ASP.NET Core Web API 8.0
- Entity Framework Core 9.0
- SQL Server LocalDB
- Patrón Repository
- Inyección de dependencias
- Swagger/OpenAPI

### Frontend (MVC)
- ASP.NET MVC (.NET Framework 4.8)
- Bootstrap 5.2.3
- jQuery 3.7.0
- Font Awesome 4.7.0
- Razor Views

## Validaciones Implementadas

### Lado Cliente (JavaScript)
- Validación de formato de email
- Validación de DNI (solo números)
- Campos requeridos

### Lado Servidor (API)
- Validación de DNI único
- Validación de longitud de campos
- Validación de formato de email
- Validaciones de negocio personalizadas

## Manejo de Errores

- Manejo centralizado de excepciones en el API
- Mensajes de error amigables en el MVC
- Logging de errores
- Códigos de estado HTTP apropiados

## Características Técnicas

### Seguridad
- Validación CSRF en formularios MVC
- Validación de entrada en el API
- Control de acceso mediante CORS configurado

### Performance
- Queries optimizadas con Entity Framework
- Operaciones asíncronas
- Soft delete para mejor rendimiento

### Usabilidad
- Interfaz responsive
- Mensajes de confirmación
- Auto-ocultamiento de alertas
- Navegación intuitiva

## Pruebas

### Probar el API directamente

Usar Swagger UI en: `http://localhost:5249/swagger`

O usar curl/Postman:

```bash
# Obtener todos los clientes
curl -X GET "http://localhost:5249/api/clientes"

# Crear nuevo cliente
curl -X POST "http://localhost:5249/api/clientes" \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Test",
    "apellido": "Cliente",
    "dni": "99999999",
    "email": "test@email.com"
  }'
```

### Probar el MVC

1. Navegar a `https://localhost:44360`
2. Hacer clic en "Clientes" en la navegación
3. Probar las operaciones CRUD

## Solución de Problemas

### El API no inicia
- Verificar que .NET 8.0 SDK esté instalado
- Verificar que el puerto 5249 no esté en uso

### El MVC no se conecta al API
- Verificar que el API esté ejecutándose en `http://localhost:5249`
- Revisar la URL del API en `ClienteApiService.cs`

### Error de base de datos
- Verificar que SQL Server LocalDB esté instalado
- Eliminar la carpeta `Migrations` y recrear con `dotnet ef migrations add InitialCreate`

## Estado Actual

✅ **API REST funcionando** en `http://localhost:5249`  
✅ **Base de datos creada** con datos de prueba  
✅ **Swagger disponible** en `http://localhost:5249/swagger`  
✅ **Proyecto MVC configurado** para conectarse al API  

## Autor

Sistema desarrollado como ejemplo de arquitectura en capas con ASP.NET MVC y Web API.

## Licencia

Este proyecto es de uso educativo y de demostración. 