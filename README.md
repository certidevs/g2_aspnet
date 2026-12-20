<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="wwwroot/images/brand/logo.svg">
    <img src="wwwroot/images/brand/logo.svg" alt="Logotipo de Academy.NET: letras .NET con el texto «Academy.NET»" width="300">
  </picture>
</p>

<h1 align="center">Academy.NET</h1>

<p align="center">
  Plataforma web para la gestión académica: exámenes, matriculaciones y calificaciones en un solo lugar.
</p>

<p align="center">
  <a href="https://github.com/certidevs/g2_aspnet/actions/workflows/build-and-test.yml"><img src="https://github.com/certidevs/g2_aspnet/actions/workflows/build-and-test.yml/badge.svg?branch=main" alt="Estado de las pruebas"></a>
  <!-- <a href="https://github.com/certidevs/g2_aspnet/actions/workflows/deploy.yml"><img src="https://github.com/certidevs/g2_aspnet/actions/workflows/deploy.yml/badge.svg?branch=main" alt="Estado del despliegue"></a> -->
  <br>
  <img src="https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/SQLite-local-003B57?logo=sqlite&logoColor=white" alt="SQLite en local">
  <img src="https://img.shields.io/badge/Entity%20Framework-10-512BD4?logo=entityframework&logoColor=white" alt="Entity Framework Core 10">
  <img src="https://img.shields.io/badge/Docker-imagen-2496ED?logo=docker&logoColor=white" alt="Imagen Docker">
  <img src="https://img.shields.io/badge/GitHub%20Actions-CI%2FCD-2088FF?logo=githubactions&logoColor=white" alt="Integración continua">
</p>

<!-- <p align="center">
  <a href="#demo-en-línea"><b>🚀 Demo en línea</b></a> ·
  <a href="docs/guias-por-rol/README.md">🧭 Guías por rol</a> ·
  <a href="#documentación">📖 Documentación</a> ·
  <a href="https://github.com/certidevs/g2_aspnet/wiki">📚 Wiki</a> ·
  <a href="CONTRIBUTING.md">🤝 Contribuir</a>
</p> -->

![Portada pública de Academy.NET: cabecera con botones de acceso y registro, y contadores de exámenes activos, matrículas registradas y calificaciones publicadas](wwwroot/images/img/Portada.png)

<!-- > [!NOTE]
> Academy.NET es una plataforma de gestión académica lista para producir. La [demo en línea](#demo-en-línea) usa datos ficticios; las cuentas de prueba están en [Cuentas de demostración](docs/demo.md#cuentas-de-demostración). -->

## Contenido

- [Qué ofrece a cada perfil](#qué-ofrece-a-cada-perfil)
- [Funciones principales](#funciones-principales)
- [Tecnologías](#tecnologías)
- [Arquitectura](#arquitectura)
- [Ejecutar en local](#ejecutar-en-local)
- [Compilar y probar](#compilar-y-probar)
<!-- - [Documentación](#documentación) -->
- [Equipo](#equipo)

## Qué ofrece a cada perfil

El equipo docente crea exámenes, publica notas y gestiona las matriculaciones. Cada alumno consulta sus exámenes disponibles, su estado de matrícula y sus calificaciones. Al iniciar sesión, cada perfil ve un panel con lo que le corresponde.

| 👨‍🏫 Profesor | 🎓 Alumno |
|---|---|
| <img src="wwwroot/images/img/Teacher.png" style="max-height: 800px; height: auto;" alt="Panel del profesor: contadores de exámenes abiertos, pendientes de revisión y revisados; tabla de exámenes por curso y alumnos matriculados"> | <img src="wwwroot/images/img/Student.png" style="max-height: 800px; height: auto;" alt="Panel del alumno: exámenes disponibles para realizar, matrículas activas y notas publicadas"> |
| Gestiona el estado académico del centro: exámenes publicados, alumnos por curso y carga de trabajo. | Consulta sus exámenes pendientes, ve el progreso de sus matrículas y accede a sus notas publicadas. |
| **📝 Creación de exámenes** | **📊 Publicación de notas** |
| <img src="wwwroot/images/img/FormExam.png" style="max-height: 600px; height: auto;" alt="Formulario de creación de examen: preguntas, opciones de respuesta, fechas de apertura y cierre, y estados"> | <img src="wwwroot/images/img/Grades.png" style="max-height: 600px; height: auto;" alt="Formulario de notas: valor del 0 al 10, tipo de calificación, comentarios"> |
| Diseña exámenes personalizados con preguntas y opciones de respuesta, define calendario y publica los resultados cuando estén listos. | Revisa tus calificaciones, con tipo de nota (parcial, final, recuperación) y comentarios. |
| **📊 Asistencia en tiempo real** | **📋 Gestión de asistencias** |
| <img src="wwwroot/images/img/AttendanceTeacher.png" style="max-height: 400px; height: auto;" alt="Cambio de estado de asistencia sin recargar"> | <img src="wwwroot/images/img/AttendanceStudent.png" style="max-height: 400px; height: auto;" alt="Asistencia en tiempo real"> |
| Marca la asistencia de los alumnos con un solo clic y los cambios se reflejan al instante sin recargar la página. | El alumno ve su propia asistencia actualizada en tiempo real. |

Una cuenta nueva se crea con el rol `Student`: accede a su propio panel y gestiona su perfil hasta que un administrador le asigna otro rol.<!--  Las [guías por rol](docs/guias-por-rol/README.md) explican el uso paso a paso. -->

## Funciones principales

- 📝 **Exámenes:** creación con preguntas y opciones de respuesta, fechas de apertura y cierre, número de intentos y estados (abierto, pendiente de revisión, revisado).
- 📋 **Matriculaciones:** inscripción de alumnos en cursos, control de estado de matrícula (pendiente, activa, completada), consulta de plazas disponibles y listado de alumnos por curso.
- 📊 **Calificaciones:** publicación de notas por examen y alumno, con tipo de calificación (parcial, final, recuperación), valor numérico del 0 al 10 y comentarios opcionales.
- 👥 **Asistencias con AJAX:** cambio de estado de asistencia (presente, ausente, tarde, justificado) sin recargar la página, con actualización inmediata del badge de estado tanto para el profesor como para el alumno.
- 🔐 **Cuentas y seguridad:** cuatro perfiles con permisos distintos (Admin, Teacher, Student), autenticación con cookies y control de acceso basado en roles por acción.
- 🎨 **Interfaz:** vistas Razor con Bootstrap 5, acordeones interactivos, badges de estado diferenciados por rol y diseño responsivo.
- 💾 **Datos:** Entity Framework Core 10 con SQLite en desarrollo, migraciones y datos de prueba pre-cargados.

## Tecnologías

| Área | Tecnología |
|---|---|
| Aplicación web | .NET 10, ASP.NET Core MVC y vistas Razor |
| Interfaz | Bootstrap 5, Font Awesome |
| Datos | Entity Framework Core 10 con SQLite en local |
| Cuentas | ASP.NET Core Identity con cookies y roles (Admin, Teacher, Student) |
| Pruebas | Pruebas unitarias y de integración sobre controladores y servicios |
| Despliegue | Docker, GitHub Actions |

<!-- <details>
<summary><b>Ver arquitectura de la plataforma</b></summary>

![Arquitectura de Academy.NET: el navegador accede por HTTPS a la aplicación ASP.NET Core MVC, que usa Entity Framework Core con SQLite para persistencia; GitHub publica las versiones con GitHub Actions.](docs/img/arquitectura-academy.png)

La [guía de arquitectura](docs/arquitectura.md) explica cada capa sin tecnicismos, y [Docker](docs/despliegue.md) detalla cómo desplegarla con contenedores.

</details> -->

## Ejecutar en local

Necesitas Git y el kit de desarrollo (SDK) de .NET 10 que admite [`global.json`](global.json). El perfil local usa SQLite.

> [!WARNING]
> Con los ajustes de desarrollo, cada arranque elimina y recrea la base de datos configurada. Usa una base dedicada a la demostración.

Abre una terminal en la carpeta donde quieras descargar el proyecto y ejecuta:

```bash
git clone https://github.com/certidevs/g2_aspnet.git
cd g2_aspnet
dotnet restore G2AspNet.sln
dotnet run --project G2AspNet.csproj --launch-profile http
```

Abre <http://localhost:5000> (o <https://localhost:5001>). Si ves la portada de Academy.NET, la plataforma funciona.

<!-- > [!TIP]
> Las cuentas de prueba de cada perfil están en [Demostración](docs/demo.md). En ese recorrido, el profesor crea un examen, el alumno se matricula y publica su nota, y el administrador gestiona usuarios. -->

## Compilar y probar

Desde la raíz, después de restaurar las dependencias:

```bash
dotnet build G2AspNet.sln -c Release --no-restore
dotnet test G2AspNet.sln -c Release --no-build
```

Las pruebas han pasado si el resumen final indica `Con error: 0` (en inglés, `Failed: 0`) y el comando termina sin errores.

<!-- ## Documentación

| Quiero… | Por dónde empezar |
|---|---|
| 🚀 Ejecutar por primera vez | [Primeros pasos](docs/primeros-pasos.md), [configuración](docs/configuracion.md) y [problemas frecuentes](docs/problemas-frecuentes.md) |
| 🧭 Usar la plataforma | [Guías por rol](docs/guias-por-rol/README.md), [guía funcional](docs/guia-funcional.md), [permisos por rol](docs/autenticacion-y-roles.md) y [pruebas manuales](docs/guia-pruebas-web.md) |
| 🎤 Presentar el producto | [Demo en directo](docs/demo.md), [guion de presentación](docs/guion-presentacion.md) y [material comercial](docs/material-presentacion.md) |
| 💻 Desarrollar | [Arquitectura MVC](docs/arquitectura.md), [controladores y vistas](docs/controladores-y-vistas.md), [modelo de datos](docs/diagrama-er.md), [exámenes](docs/documentacion-tecnica-examenes.md) y [sistema de diseño](DESIGN.md) |
| ☁️ Desplegar | [Guía de despliegue](docs/despliegue.md), [persistencia y migraciones](docs/base-de-datos-y-migraciones.md) y [observabilidad](docs/observabilidad.md) |
| 🤝 Contribuir | [Flujo de trabajo](CONTRIBUTING.md), [IDE](docs/IDE-SETUP.md), [dependencias](docs/DEPENDENCIAS.md) y [pruebas e integración continua](docs/testing-y-ci.md) |
| 🗂️ Consultar el historial | [Planificación](docs/planning.md), [informe de identidad y roles](docs/informe-identity-y-roles.md) y [pulido visual](docs/uiux.md) | -->

## Equipo

Grupo 2 — Academy.NET:

<table>
  <tr>
    <td align="center"><a href="https://github.com/"><img src="https://github.com/alfonvazquez.png?size=100" width="80" alt=""><br><sub><b>Alfonso</b></sub></a></td>
    <td align="center"><a href="https://github.com/"><img src="https://github.com/rubenbitrian.png?size=100" width="80" alt=""><br><sub><b>Integrante 2</b></sub></a></td>
    <td align="center"><a href="https://github.com/"><img src="https://github.com/Poulgar.png?size=100" width="80" alt=""><br><sub><b>Integrante 3</b></sub></a></td>
    <td align="center"><a href="https://github.com/"><img src="https://github.com/Dracorufo.png?size=100" width="80" alt=""><br><sub><b>Integrante 4</b></sub></a></td>
  </tr>
</table>

Desarrollado por el Grupo 2 como plataforma de gestión académica.
Con aportaciones de los mentores Alan Sastre ([alansastre](https://github.com/alansastre)) y María del Olmo ([mariadelolmo-cdevs](https://github.com/mariadelolmo-cdevs)).

## Licencia

Academy.NET se distribuye bajo los términos definidos en el archivo de licencia del repositorio. Las licencias de los componentes de terceros se conservan con sus respectivos recursos.
