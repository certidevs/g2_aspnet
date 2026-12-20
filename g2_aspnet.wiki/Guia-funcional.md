# Guía funcional

| Área | Funciones presentes en el código |
| --- | --- |
| Cuentas | Registro, inicio de sesión por usuario o correo, cierre de sesión y página de acceso denegado. |
| Perfil | Consulta y edición de datos personales, avatar y cambio de contraseña. |
| Usuarios | Administración de cuentas, búsqueda, creación, edición, asignación de rol, activación y eliminación. |
| Centros | Listado, búsqueda por nombre, filtro por ciudad, detalle, creación, edición y eliminación. |
| Cursos | Listado con búsqueda, detalle, creación, edición y eliminación; selección de centro y profesor. |
| Aulas | Consulta del listado y del detalle, con curso, aula y asistencias. |
| Lecciones | Consulta del listado y del detalle, con curso, aula y asistencias. |
| Exámenes | Listado, detalle, creación, edición y eliminación; preguntas con 2 a 5 opciones; intentos de alumnos con calificación. |
| Preguntas | Listado, detalle, creación, edición y eliminación de preguntas asociadas a un examen. |
| Matrículas | Solicitud de matrícula, consulta, edición y eliminación con comprobaciones de propietario y administrador. |
| Calificaciones | Consulta, creación, edición y eliminación; selección de matrícula mediante un desplegable. |
| Asistencias | Listado con búsqueda, detalle, creación, edición y eliminación; comprobación de duplicados por lección y matrícula. Cambio de estado sin recargar la página (AJAX). |
| Interfaz | Navegación adaptable y tema claro u oscuro. |

Tenemos pendientes las altas, modificaciones y bajas de aulas y lecciones. El código de ejemplo sigue comentado.

## Perfiles y permisos

Los roles definidos son `Admin`, `Gestor`, `Teacher` y `Student`. El registro público asigna actualmente el rol `Teacher` a las nuevas cuentas.

| Área | Comportamiento actual |
| --- | --- |
| Administración de usuarios | Requiere el rol `Admin`. |
| Perfil | Requiere iniciar sesión. |
| Listado de matrículas | `Admin` ve todas; las demás cuentas ven aquellas cuyo `StudentId` coincide con su identificador. Esto también afecta a `Teacher`. |
| Detalle de una matrícula | `Admin` y `Teacher` pueden consultar cualquier matrícula; las demás cuentas, solo la propia. |
| Creación de matrícula | Cualquier cuenta autenticada puede crear una matrícula para sí misma. |
| Edición y eliminación de matrícula | El propietario o `Admin`. Al editar, solo `Admin` puede cambiar `IsPaid`. |
| Consulta de notas | `Admin` y `Teacher` ven todas; el resto de cuentas autenticadas ve sus propias notas. |
| Creación, edición y eliminación de notas | Requieren `Admin` o `Teacher`. |
| Aulas | Requieren autenticación. `Admin` y `Teacher` tienen acceso completo; `Student` ve solo sus cursos. |
| Lecciones | Requieren autenticación. `Admin` y `Teacher` tienen acceso completo; `Student` ve solo sus cursos. |
| Centros | Requieren autenticación para operaciones de escritura. |
| Cursos | Requieren autenticación para operaciones de escritura. |
| Asistencias | Requieren autenticación. El personal ve todas; el estudiante solo las suyas. Cambio de estado con AJAX. |
| Exámenes | `Admin` y `Teacher` crean y gestionan exámenes; `Student` ve los de sus cursos. |
| Preguntas | `Admin` y `Teacher` gestionan preguntas de exámenes propios. |

No existe una política general que obligue a iniciar sesión en toda la aplicación. La protección antifalsificación de formularios no sustituye a los permisos.

Código relacionado: [controladores](https://github.com/certidevs/g2_aspnet/tree/main/Controllers) y [configuración del pipeline](https://github.com/certidevs/g2_aspnet/blob/main/Program.cs).

## Trabajo pendiente

- Ampliar las pruebas de matrículas, notas, asistencias y exámenes.
- Cerrar los permisos de centros y cursos.
- Revisar el rol asignado en el registro público.
- Limitar el acceso del profesorado a los cursos que corresponda.

Consulta [Autenticación y roles](Autenticacion-y-roles).

---

[Inicio](https://github.com/certidevs/g2_aspnet/wiki/Home) · [Documentación](https://github.com/certidevs/g2_aspnet/wiki/Home#documentación) · [Repositorio](https://github.com/certidevs/g2_aspnet) · [Comunicar un error](https://github.com/certidevs/g2_aspnet/issues)
