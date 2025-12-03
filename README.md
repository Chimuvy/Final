# Proyecto ASP.NET MVC con Entity Framework

Este proyecto es una aplicación web ASP.NET MVC que utiliza Entity Framework para gestionar una base de datos de productos, categorías y proveedores.

## Requisitos

- Visual Studio 2022
- Microsoft SQL Server
- .NET Framework 4.8 o superior

## Pasos para la configuración

1. **Clonar o descargar el proyecto:**
   - Descargue y descomprima el proyecto en una carpeta de su elección.

2. **Crear la base de datos:**
   - Abra SQL Server Management Studio.
   - Abra el archivo `Market.sql` que se encuentra en la raíz del proyecto.
   - Ejecute el script para crear la base de datos `MARKET` y las tablas correspondientes.

3. **Configurar la cadena de conexión:**
   - Abra el archivo `Web.config` que se encuentra en la raíz del proyecto ASP.NET (dentro de la carpeta `EF_apellidosynombre`).
   - Busque la sección `<connectionStrings>` y modifique la cadena de conexión `MarketContext` para que apunte a su instancia de SQL Server. Por ejemplo:
     ```xml
     <connectionStrings>
       <add name="MarketContext" connectionString="data source=NOMBRE_DE_SU_SERVIDOR;initial catalog=MARKET;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework" providerName="System.Data.SqlClient" />
     </connectionStrings>
     ```
   - Reemplace `NOMBRE_DE_SU_SERVIDOR` por el nombre de su servidor de SQL Server.

4. **Instalar los paquetes de NuGet necesarios:**
   - Abra el proyecto en Visual Studio 2022.
   - Abra la Consola del Administrador de paquetes (Herramientas > Administrador de paquetes NuGet > Consola del Administrador de paquetes).
   - Ejecute los siguientes comandos para instalar los paquetes necesarios:
     ```powershell
     Install-Package EntityFramework
     Install-Package Microsoft.AspNet.Mvc
     Install-Package Microsoft.AspNet.Web.Optimization
     Install-Package Microsoft.AspNet.WebPages
     Install-Package Microsoft.Web.Infrastructure
     Install-Package jQuery
     Install-Package bootstrap
     ```

5. **Ejecutar la aplicación:**
   - Compile el proyecto (Ctrl + Shift + B).
   - Inicie la aplicación (F5).

## Funcionalidades

- **CRUD de Categorías:** Crear, leer, actualizar y eliminar categorías.
- **CRUD de Proveedores:** Crear, leer, actualizar y eliminar proveedores.
- **CRUD de Productos:** Crear, leer, actualizar y eliminar productos.
- **Consultas de Productos:**
  - Consultar productos por nombre de categoría o nombre de proveedor.
  - Consultar productos por un rango de fechas de vencimiento.

¡Disfrute de la aplicación!
