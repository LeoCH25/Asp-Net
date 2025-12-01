# Asp-Net
# Proyecto ASP.NET Core - Gestor de Tareas Personalizado

Este repositorio contiene el proyecto final desarrollado para el taller "Uso de ASP.NET Core". Es una aplicación web completa que implementa el patrón MVC, autenticación de usuarios y gestión de bases de datos.

##  Características Principales
- **Arquitectura MVC:** Separación lógica en Modelos, Vistas y Controladores.
- **Autenticación Segura:** Sistema de Login y Registro (Identity) donde cada usuario tiene acceso privado únicamente a sus propios datos.
- **Gestión de Tareas (CRUD):**
  - Crear nuevas tareas.
  - Leer listado de tareas propias.
  - Editar detalles y estado.
  - Eliminar tareas.
- **Filtrado:** Funcionalidad para filtrar tareas por prioridad (Alta, Media, Baja).
- **Diseño:** Interfaz limpia y responsiva utilizando Bootstrap.

##  Instrucciones para ejecutar
Sigue estos pasos para probar la aplicación en tu entorno local:

1. **Clonar el repositorio:**
   ```bash
   git clone [https://github.com/LeoChavarria/Asp_Net.git](https://github.com/LeoChavarria/Asp_Net.git)
   
  2. Configurar la Base de Datos: El proyecto utiliza Entity Framework Core. Abre la consola en la carpeta del proyecto y ejecuta:

     Bash
        dotnet ef database update
     
  3.Ejecutar la aplicación:

     Bash
         dotnet run
     
O abre el proyecto en Visual Studio y presiona F5.

Credenciales de Prueba
Para facilitar la evaluación, puedes utilizar el siguiente usuario ya registrado (o registrar uno nuevo):

Usuario: leopruba@gmail.com

Contraseña: Leoch123@

Tecnologías Utilizadas
       ASP.NET Core 7.0
       Entity Framework Core
       SQL Server (LocalDB)
       Razor Views
       Bootstrap 5

Proyecto entregado por Leo Chavarria Uribe.
