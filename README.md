# AutoService XYZ — AD02 CRUD de mantenimientos

Aplicación web ASP.NET Core MVC para registrar y administrar mantenimientos de vehículos con SQL Server y ADO.NET. Conserva la identidad visual de la versión original de AutoService XYZ.

## Requisitos

- Windows con .NET 10 SDK.
- SQL Server (por ejemplo, SQL Server Express o Developer).
- SQL Server Management Studio (SSMS) o una herramienta que ejecute archivos `.sql` con lotes `GO`.

## 1. Crear la base y cargar catálogos

1. Abre `Scripts/BaseDatos.sql` en SSMS.
2. Conéctate al servidor SQL Server que usarás y ejecuta el script.
3. El script crea la base `AutoServiceXYZ`, las tablas `Vehiculos`, `TiposMantenimiento` y `Mantenimientos`, sus claves/restricciones y cinco vehículos y cinco servicios de ejemplo.
4. El script es idempotente para la creación de tablas y los registros iniciales: si ejecutas otra vez, no duplica los catálogos existentes. No elimina tablas ni registros.

## 2. Configurar conexión

La aplicación lee `ConnectionStrings:AutoService` mediante la configuración estándar de ASP.NET Core. El valor de `appsettings.json` está preparado para SQL Server Express local con autenticación integrada; no contiene usuario ni contraseña:

```text
Server=localhost\SQLEXPRESS;Database=AutoServiceXYZ;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=False
```

Si tu servidor o instancia tiene otro nombre, ajusta ese valor localmente. Para usar autenticación SQL durante el desarrollo, guarda la cadena en User Secrets (fuera del repositorio):

```powershell
dotnet user-secrets init --project .\AutoServiceXYZ.csproj
dotnet user-secrets set "ConnectionStrings:AutoService" "Server=MI_SERVIDOR;Database=AutoServiceXYZ;User ID=MI_USUARIO;Password=MI_CONTRASENA;Encrypt=True;TrustServerCertificate=True" --project .\AutoServiceXYZ.csproj
```

El perfil de `Properties/launchSettings.json` establece el entorno `Development`, en el que ASP.NET Core carga User Secrets. También puedes usar la variable de entorno `ConnectionStrings__AutoService`; el doble guion bajo representa los dos puntos de la clave de configuración. No escribas contraseñas reales en `appsettings.json`, `launchSettings.json` ni en archivos versionados. `TrustServerCertificate=True` está pensado para el entorno local; en un servidor publicado configura y valida un certificado confiable.

## 3. Restaurar, compilar y ejecutar

Desde PowerShell, en la carpeta del proyecto:

```powershell
dotnet restore .\AutoServiceXYZ.csproj
dotnet build .\AutoServiceXYZ.csproj
dotnet run --project .\AutoServiceXYZ.csproj
```

El perfil `AutoServiceXYZ` abre HTTP en `http://localhost:5264` y HTTPS en `https://localhost:7264`. La ruta inicial presenta la portada original; **Panel de mantenimientos** abre el CRUD.

## Capas

- **Presentación:** `Controllers/` y `Views/` (Razor), con CSS y JavaScript en `wwwroot/`.
- **Negocio:** `Services/` e `Interfaces/`; verifica que vehículo/tipo existan y limita los estados permitidos.
- **Datos:** `Repositories/` e `Interfaces/`, más `Data/SqlConnectionFactory.cs`; acceso ADO.NET con `Microsoft.Data.SqlClient` y parámetros SQL.

## CRUD y reglas

- Crear, consultar, editar, eliminar con confirmación y cambiar estado.
- El formulario carga vehículos y tipos desde SQL Server, también al editar.
- Validación en el servidor con DataAnnotations y reglas de servicio; los formularios usan validación HTML del navegador.
- SQL Server vuelve a verificar integridad con claves foráneas, restricciones `CHECK` y valores únicos.
- El listado presenta placa, tipo de servicio, fecha, hora, kilometraje, estado y observaciones.

El trabajo AD02 se centra en el CRUD; el login y registro de la versión anterior se conservaron como archivos HTML de referencia y no forman parte de la autenticación de la aplicación MVC.

## Archivos originales conservados

`index.html`, `login.html`, `registro.html`, `formulario.html`, `admin.html`, `styles.css` y `script.js` siguen en la raíz como referencia de la versión previa; no son necesarios para la ejecución de AD02 MVC. En particular, `login.html`, `registro.html` y `script.js` conservan la lógica antigua basada en `localStorage` y no son cargados por los controladores ni por el layout MVC. La aplicación ASP.NET Core inicia desde `Program.cs`; usa las vistas en `Views/` y los recursos de `wwwroot/`. La copia de seguridad previa a los cambios está junto a la carpeta del proyecto con sufijo `backup_20261204_184221`.



