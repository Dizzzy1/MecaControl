# 🔧 MecaControlRD

### Sistema de gestión y administración para talleres mecánicos

MecaControlRD es una aplicación desarrollada para facilitar la administración de talleres mecánicos mediante una plataforma que centraliza la información de clientes, vehículos, servicios, trabajos, pagos y recordatorios.

El proyecto busca sustituir los procesos manuales de registro y seguimiento por un sistema digital que permita consultar y administrar la información desde diferentes plataformas.

---

## 🎯 Objetivos del proyecto

- Centralizar la información de clientes y vehículos.
- Administrar el catálogo de servicios del taller.
- Registrar y dar seguimiento a los trabajos mecánicos.
- Gestionar los pagos asociados a los trabajos.
- Administrar recordatorios relacionados con clientes y trabajos.
- Facilitar el acceso desde aplicaciones web, escritorio y Android.
- Mantener una fuente de información centralizada mediante SQL Server.
- Aplicar buenas prácticas de arquitectura y organización del código.

## 🛠️ Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje principal |
| .NET 10 | Plataforma de desarrollo |
| ASP.NET Core Web API | Servicios REST |
| Entity Framework Core | Acceso y persistencia de datos |
| SQL Server | Base de datos relacional |
| Blazor WebAssembly | Aplicación web |
| Windows Forms | Aplicación de escritorio |
| .NET MAUI | Aplicación móvil Android |
| Swagger / OpenAPI | Documentación y pruebas de la API |
| Git y GitHub | Control de versiones |
| GitHub Actions | Integración continua |
| SonarCloud | Análisis de código, cuando está configurado |

## 📊 Calidad y análisis del código

El proyecto utiliza **SonarCloud** para evaluar continuamente la calidad y seguridad del código fuente.

El análisis permite identificar:

- Vulnerabilidades y posibles problemas de seguridad.
- Errores y problemas de mantenibilidad (*Code Smells*).
- Duplicación de código.
- Cobertura de pruebas automatizadas, cuando se encuentra disponible.
- Oportunidades de mejora en la estructura y calidad del código.

### Resultados del análisis

Puedes consultar el análisis completo del proyecto en SonarCloud:

[Ver análisis de MecaControlRD en SonarCloud](https://sonarcloud.io/summary/overall?id=Dizzzy1_MecaControl&branch=main)

El análisis se encuentra asociado a la rama principal (`main`) del repositorio.

## 🏗️ Arquitectura del sistema

El proyecto implementa **Clean Architecture (Arquitectura Limpia)** para separar las responsabilidades, mantener una estructura organizada y reducir el acoplamiento entre las diferentes partes del sistema.

La solución divide las funcionalidades en capas independientes, facilitando el mantenimiento, las pruebas y la evolución del proyecto.

### Organización por capas

**1. Domain (Dominio)**

Contiene las entidades principales y las reglas fundamentales del negocio. Representa los elementos que componen el sistema, independientemente de la interfaz o tecnología utilizada.

Ejemplos:
- Clientes
- Vehículos
- Servicios
- Trabajos
- Pagos
- Recordatorios
- Usuarios

**2. Application (Aplicación)**

Contiene los servicios de aplicación, interfaces y contratos necesarios para ejecutar las operaciones del sistema.

En esta capa se utiliza el contrato `Aplicada1.IServiceResult` para estandarizar los resultados devueltos por los servicios. Esto permite mantener una estructura consistente al comunicar el resultado de las operaciones a las demás capas.

**3. Infrastructure (Infraestructura)**

Implementa los mecanismos de acceso a datos y persistencia. Utiliza Entity Framework Core para comunicarse con SQL Server mediante el contexto de base de datos y los repositorios.

**4. Presentation / API (Presentación)**

La API ASP.NET Core funciona como punto de entrada para las aplicaciones cliente. Expone los endpoints REST y utiliza los servicios de aplicación para procesar las solicitudes.

Las interfaces Blazor, Windows Forms y .NET MAUI consumen esta API para trabajar con la información centralizada.

### Flujo general de comunicación

```text
       Blazor WebAssembly
       Windows Forms
       .NET MAUI Android
               |
               v
       ASP.NET Core Web API
               |
               v
          Application
        Servicios y contratos
        Aplicada1.IServiceResult
               |
               v
            Domain
       Entidades del negocio
               ^
               |
        Infrastructure
       Repositorios y EF Core
               |
               v
           SQL Server
```

### Principios aplicados

- Separación de responsabilidades.
- Bajo acoplamiento entre capas.
- Organización del código por proyectos.
- Reutilización de la lógica de negocio.
- Centralización de las operaciones mediante servicios.
- Contratos para estandarizar los resultados de las operaciones.
- Separación entre interfaces de usuario y acceso a datos.

## 📦 Estructura de la solución

La solución está organizada en diferentes proyectos:

| Proyecto | Responsabilidad |
|---|---|
| `MecaControlRD` | API ASP.NET Core y controladores REST |
| `MecaControlRD.Application` | Servicios, interfaces y contratos de aplicación |
| `MecaControlRD.Domain` | Entidades y lógica del dominio |
| `MecaControlRD.Infrastructure` | Persistencia, repositorios y contexto de datos |
| `MecaControlRD.Blazor` | Interfaz web |
| `MecaControlRD.WinForm` | Aplicación de escritorio |
| `MecaControlRD.Android` | Aplicación móvil con .NET MAUI |
| `MecaControlRD.Tests` | Proyecto de pruebas automatizadas |

## 📱 Módulos del sistema

| Módulo | Funcionalidad |
|---|---|
| Clientes | Registro, consulta, edición y eliminación de clientes |
| Vehículos | Administración de vehículos asociados a clientes |
| Servicios | Catálogo de servicios, precios y tiempos estimados |
| Trabajos | Registro y seguimiento de trabajos mecánicos |
| Pagos | Administración de pagos relacionados con trabajos |
| Recordatorios | Gestión de recordatorios |
| Usuarios | Administración de usuarios y datos relacionados |

### Funcionalidades implementadas

- API REST para centralizar las operaciones del sistema.
- Operaciones CRUD mediante endpoints HTTP.
- Persistencia de información en SQL Server.
- Acceso a datos mediante Entity Framework Core.
- Separación de responsabilidades siguiendo Clean Architecture.
- Contrato `Aplicada1.IServiceResult` para estandarizar los resultados de los servicios.
- Documentación y pruebas de endpoints mediante Swagger.
- Aplicación web Blazor conectada a la API.
- Aplicación de escritorio Windows Forms conectada a la API.
- Aplicación Android desarrollada con .NET MAUI.
- Navegación entre módulos en la aplicación Android.
- Dashboard con indicadores del sistema.
- Consulta y registro de clientes y vehículos desde Android.
- Integración de los proyectos mediante una API compartida.

> El alcance funcional de cada módulo puede variar según la plataforma. Algunas funcionalidades continúan en proceso de integración.

## 🗄️ Base de datos

El sistema utiliza Microsoft SQL Server como motor de base de datos relacional.

Entre las entidades principales se encuentran:

- **Clientes:** información personal y de contacto.
- **Vehículos:** marca, modelo, año, placa, color y cliente asociado.
- **Servicios:** nombre, precio base y tiempo estimado.
- **Trabajos:** información de los trabajos mecánicos.
- **Pagos:** montos y fechas de pagos relacionados con los trabajos.
- **Recordatorios:** información de seguimiento y recordatorios.
- **Usuarios:** información de acceso y administración.

Las relaciones entre las entidades permiten mantener vinculados los vehículos con sus propietarios y los trabajos con los servicios y pagos correspondientes.

## 🌐 API REST

La API está desarrollada con ASP.NET Core Web API y funciona como intermediaria entre las aplicaciones cliente y la base de datos.

Utiliza controladores REST para exponer las operaciones del sistema y servicios de aplicación para mantener organizada la lógica.

### Operaciones HTTP

| Método | Descripción |
|---|---|
| `GET` | Consultar información |
| `POST` | Registrar información |
| `PUT` | Actualizar registros |
| `DELETE` | Eliminar registros |

La API cuenta con documentación interactiva mediante Swagger / OpenAPI, lo que facilita probar los endpoints y verificar las respuestas.

## ⚙️ Requisitos para ejecutar el proyecto

- Windows 10 o superior.
- Visual Studio 2022 compatible con .NET 10.
- .NET SDK 10.
- SQL Server o SQL Server LocalDB.
- SQL Server Management Studio (recomendado).
- Carga de trabajo .NET MAUI para desarrollo Android.
- Android Emulator o dispositivo Android.

## 🚀 Instalación y ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/Dizzzy1/MecaControl.git
cd MecaControl
```

### 2. Configurar SQL Server

- Crear o restaurar la base de datos de MecaControlRD.
- Configurar la cadena de conexión en `appsettings.json`.
- Verificar que la instancia de SQL Server esté disponible.

Ejemplo de cadena de conexión para LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MecaControlRD;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

La cadena debe ajustarse según la instancia utilizada.

### 3. Restaurar dependencias

```bash
dotnet restore MecaControlRD.slnx
```

### 4. Ejecutar la API

```bash
dotnet run --launch-profile https --project ./MecaControlRD/MecaControlRD.csproj
```

Puertos configurados para desarrollo:

- HTTP: `http://localhost:5080`
- HTTPS: `https://localhost:7010`

Swagger:

`https://localhost:7010/swagger`

### 5. Ejecutar Blazor

```bash
dotnet run --project ./MecaControlRD.Blazor/MecaControlRD.Blazor.csproj
```

### 6. Ejecutar Windows Forms

Abrir la solución en Visual Studio y seleccionar `MecaControlRD.WinForm` como proyecto de inicio.

### 7. Ejecutar Android

1. Instalar la carga de trabajo MAUI Android.
2. Abrir la solución en Visual Studio.
3. Seleccionar `MecaControlRD.Android`.
4. Iniciar un emulador Android.
5. Ejecutar la aplicación.

Para conectar el emulador con la API local mediante el puerto HTTP 5080:

```bash
adb reverse tcp:5080 tcp:5080
```

## 🔄 Integración continua (CI)

El repositorio cuenta con un flujo de GitHub Actions para automatizar la validación de los cambios.

Entre las tareas configuradas se encuentran:

1. Descargar el repositorio.
2. Configurar .NET SDK 10.
3. Instalar la carga de trabajo MAUI Android.
4. Restaurar dependencias NuGet.
5. Compilar la solución.
6. Ejecutar las pruebas automatizadas configuradas.
7. Verificar que los cambios mantengan la solución compilable.

## ✅ Requerimientos técnicos cumplidos

| Requerimiento | Tecnología / implementación |
|---|---|
| Arquitectura limpia | Clean Architecture |
| Separación de capas | Domain, Application, Infrastructure y presentación |
| Contrato de servicios | `Aplicada1.IServiceResult` |
| API | ASP.NET Core Web API |
| Persistencia | Entity Framework Core |
| Base de datos | SQL Server |
| Aplicación web | Blazor WebAssembly |
| Aplicación de escritorio | Windows Forms |
| Aplicación móvil | .NET MAUI Android |
| Comunicación entre aplicaciones | API REST |
| Documentación de servicios | Swagger / OpenAPI |
| Control de versiones | Git y GitHub |
| Integración continua | GitHub Actions |
| Pruebas | Proyecto MecaControlRD.Tests |

## 🔮 Mejoras futuras

- Implementar autenticación y autorización de usuarios.
- Incorporar roles y permisos.
- Incorporar notificaciones para los recordatorios.
- Ampliar la cobertura de pruebas automatizadas.
- Preparar una versión de producción.

## 👨‍💻 Autor

**Ronald A. Haché** --> **Dizzzy1**

Proyecto académico desarrollado como solución de gestión para talleres mecánicos.

## 📄 Licencia

Proyecto desarrollado con fines académicos. No se ha especificado una licencia de distribución.
