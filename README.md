# GESTIÓN ACADÉMICA .NET

 
 Aplicación web para la gestión de exámenes, matriculaciones y notas en un centro educativo. Exámenes, matrículas de alumnos y calificaciones, todo en un solo lugar.
 

 
 
 
 
 

 🚀 Demo en línea ·
 🧭 Guías por rol ·
 📖 Documentación ·
 📚 Wiki ·
 🤝 Contribuir 

Portada pública de GESTIÓN ACADÉMICA .NET: cabecera con el lema «Tu formación, bajo control», botones para acceder o crear una cuenta y contadores de exámenes activos, matrículas registradas y notas publicadas

> [!NOTE]
> GESTIÓN ACADÉMICA .NET es un proyecto formativo del Grupo 2. La demo en línea usa datos ficticios; sus cuentas están en Cuentas realistas de producción.

## Contenido

- Qué ofrece a cada perfil
- Funciones principales
- Tecnologías
- Arquitectura
- Ejecutar en local
- Compilar y probar
- Documentación
- Equipo

## Qué ofrece a cada perfil

El personal docente crea exámenes, publica notas y gestiona matriculaciones. Cada alumno consulta sus exámenes disponibles, su estado de matrícula y sus calificaciones. Al iniciar sesión, cada perfil ve un panel con lo que le toca hacer.

| 👨‍🏫 Profesor / Admin | 🎓 Alumno |
|---|---|
| Panel docente: contadores de exámenes abiertos, pendientes de revisión y revisados; tabla de exámenes por curso y alumnos matriculados | Panel del alumno: exámenes disponibles para realizar, matrículas activas y notas publicadas |
| Crea exámenes con preguntas y opciones, define fechas de apertura y cierre, valida intentos y publica notas | Realiza exámenes abiertos, consulta el estado de sus intentos y descarga sus notas |
| Gestiona matrículas: inscribe alumnos en cursos, consulta quién está matriculado en cada curso | Consulta en qué cursos está matriculado y el progreso de cada uno |
| Publica y edita notas por alumno, examen y tipo de calificación | Ve sus calificaciones desglosadas por examen y tipo de nota |

Una cuenta recién creada tiene el rol `User`: ve su propio perfil y datos hasta que un administrador le asigna otro rol. Las guías por rol explican el uso paso a paso.

## Funciones principales

- 📝 **Exámenes:** creación con preguntas y opciones de respuesta (2 a 5 por pregunta), fechas de apertura y cierre, estados (abierto, pendiente de revisión, revisado).
- 📋 **Matriculaciones:** inscripción de alumnos en cursos, control de estado de matrícula (pendiente, activa, completada) y consulta de quién cursa qué.
- 📊 **Notas:** publicación de calificaciones por examen y alumno, con tipo de nota (parcial, final, recuperación) y valor numérico.
- 🔐 **Cuentas y seguridad:** cuatro perfiles con permisos distintos (Admin, Teacher, Student), autenticación con cookies y verificación de roles por acción.
- 🎨 **Interfaz:** vistas Razor con Bootstrap 5, acordeones interactivos, badges de estado por rol y diseño responsivo.
- 💾 **Datos:** Entity Framework Core 10 con SQLite en desarrollo, migraciones y seed de datos de prueba.

## Tecnologías

| Área | Tecnología |
|---|---|
| Aplicación web | .NET 10, ASP.NET Core MVC y vistas Razor |
| Interfaz | Bootstrap 5, Font Awesome |
| Datos | Entity Framework Core 10 con SQLite en local |
| Cuentas | ASP.NET Core Identity con cookies y roles (Admin, Teacher, Student) |
| Pruebas | Pruebas unitarias y de integración sobre controladores y servicios |
| Despliegue | Docker, GitHub Actions |

## Arquitectura

 
 Ver la arquitectura en producción 

Arquitectura de GESTIÓN ACADÉMICA .NET: el navegador accede por HTTPS a la aplicación ASP.NET Core MVC, que usa Entity Framework Core con SQLite para persistencia; GitHub publica las versiones con GitHub Actions.

![Arquitectura](docs/images/arquitectura.png)

La guía de arquitectura explica cada pieza sin tecnicismos, y Docker detalla cómo desplegarla con contenedores.

## Ejecutar en local

Necesitas Git y el kit de desarrollo (SDK) de .NET 10 que admite `global.json`. El perfil local usa SQLite.

> [!WARNING]
> Con los ajustes de desarrollo, cada arranque elimina y recrea la base de datos configurada. Usa una base dedicada a la demo.

Abre una terminal en la carpeta donde quieras descargar el proyecto y ejecuta:

```bash
git clone https://github.com/certidevs/g2_aspnet.git
cd g2_aspnet
dotnet restore G2AspNet.sln
dotnet run --project G2AspNet.csproj --launch-profile http
```

Abre `https://localhost:5001`. Si ves la portada de gestión académica, la aplicación funciona.

> [!TIP]
> Las cuentas de ejemplo de cada perfil están en Demostración. En ese recorrido, el profesor crea un examen, el alumno se matricula y publica su nota, y el administrador gestiona usuarios.

## Compilar y probar

Desde la raíz, después de restaurar las dependencias:

```bash
dotnet build G2AspNet.sln -c Release --no-restore
dotnet test G2AspNet.sln -c Release --no-build
```

Las pruebas han pasado si el resumen final indica `Con error: 0` (en inglés, `Failed: 0`) y el comando termina sin errores.

## Documentación

| Quiero… | Por dónde empezar |
|---|---|
| 🚀 Ejecutar por primera vez | Primeros pasos, configuración y problemas frecuentes |
| 🧭 Usar la plataforma | Guías por rol, guía funcional, permisos por rol y pruebas manuales |
| 🎤 Presentar el proyecto | Demo en directo, guion de diapositivas y material de presentación |
| 💻 Desarrollar | Arquitectura MVC, controladores y vistas, modelo de datos, exámenes y sistema de diseño |
| ☁️ Desplegar | Guía de producción sin tecnicismos, Docker y despliegue continuo |
| 🤝 Contribuir | Flujo de trabajo, IDE, dependencias y pruebas e integración continua |
| 🗂️ Consultar el historial | Planificación, informe de identidad y pulido visual |

## Equipo

Grupo 2:

 
 
Alfonso 
 
 

Con aportaciones del resto del equipo (Academy, Classroom, Course, Lesson, Attendance).

## Licencia

El repositorio no tiene un archivo de licencia general. Las licencias de los componentes de terceros se conservan con sus recursos.
