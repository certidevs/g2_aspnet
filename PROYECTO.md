​
# GRUPO 2 - ACADEMIAS
## 1. Resumen

- Es una aplicación para la gestión de academias, con los diferentes centros, los cursos de cada centro, las lecciones de cada curso, matriculaciones de alumnos, asistencias, exámenes, notas y, por supuesto, administración de usuarios.
- Roles de usuario y qué puede hacer cada uno:
  - Administrador: Tiene acceso a todo el sistema y todas las acciones.
  - Gestor: Tiene los mismos accesos que el administrador, excepto la gestión de usuarios.
  - Profesor: Tiene los mismos accesos que el gestor, excepto la gestión de centros y cursos.
  - Alumno: Tiene acceso a ver los centros, cursos, lecciones, matricularse, pagar, realizar sus exámenes, ver sus notas y abandonar el curso.
  - Público: Tiene acceso a ver los centros, cursos, lecciones y registrarse.
  -El registro por defecto es como alumno, el administrador, cuando sea necesario, podrá cambiar el rol al que se requiera.
- Integrantes del grupo:
    - Rubén Bitrián.
    - Alfonso Vázquez.
    - Pol García.
    - Juanma Gonzalez.


## 2. Qué tenemos hecho

Lo que funciona ahora mismo.

- CRUD básico de `User`
- CRUD básico de `Academy`
- CRUD básico de `Attendance`
- CRUD básico de `Classroom`
- CRUD básico de `Courses`
- CRUD básico de `Enrollments`
- CRUD básico de `Grades`
- CRUD básico de `Lesson`


## 3. Errores y cosas a medias

### Errores

- Nada

### Cosas a medias

- Estilo y diseño


## 4. Qué falta de lógica de negocio para MVP

- Nada?


## 5. Qué más nos falta

- Permisos y diseño


## 6. Reparto por persona

### Alfonso
- [x] Ocultar botones de Matricula, Examen, Notas para no logeados.
- [x] Los permisos de acceso a ciertas vistas debe estar reflejada en Controllers.
- [ ] Un alumno puede cambiar de curso una matricula ya pagada y no deberia poder.
- [ ] Fecha y numero de intentos al crear un examen.
- [x] Crear Rol gestor. (Hecho por Ruben).
    - [ ] Modificar la autorizacion por roles o avisar de hacerlo para toda entidad.

### Ruben
- [x] Detalles de curso abierto a todos. Ocultar cierta informacion a discrecion de Ruben.
- [ ] Vista para gestor que sirva para añadir profesor a curso .
- [x] Los permisos de acceso a ciertas vistas debe estar reflejada en Controllers.
- [ ] Un profesor puede editar o borrar cursos de otro y no deberia.
  - [ ] Posible solucion: si estas logueado como teacher, que solo te aparezcan tus cursos (hasta ahora aparecen todos los cursos). Quiza para esto deba haber dos vistas, "Mis cursos" y "Todos los cursos". (Ambas pueden estar en el mismo .cshtml).
- [ ] Introducir imagenes: posibilidad de añadir imagen en el form de creacion/edicion y que aparezca en el curso correspondiente.
  - [ ] Actualmente con el formato tabla en el indice de cursos puede aparecer como imagen pequeña a modo de avatar, despues podria cambiarse a una vista por tarjetas como propone Alan y ponerlas mas grandes y visibles.

### Pol
- [x] Ocultar Boton Aulas para no logeados.
- [x] Academias abierto a todos.
- [x] Detalles Academia abierto a todos, pero aulas oculto y solo visible para usuarios con dichas aulas.
- [ ] Los permisos de acceso a ciertas vistas debe estar reflejada en Controllers.
- [ ] Alta de aulas. (No existe un boton para entrar al formulario de creacion de un nuevo aula).
- [ ] Un alumno tiene capacidad de crear y renombrar centro, no deberia tener esa capacidad.
- [ ] Introducir imagenes: posibilidad de añadir imagen en el form de creacion/edicion y que aparezca en la academia correspondiente.
  - [ ] Actualmente con el formato tabla en el indice de academias puede aparecer como imagen pequeña a modo de avatar, despues podria cambiarse a una vista por tarjetas como propone Alan y ponerlas mas grandes y visibles.

### Juanma
- [x] Ocultar Boton lecciones para no logeados.
- [ ] CRUD de lecciones. Es decir faltan los botones para crear, editar o borrar lecciones. Todo esto asociado a los roles pertinentes y reflejado en controlador.
- [ ] Lecciones visibles segun logging. (Solo deben aparecer las lecciones de los cursos donde estas matriculado, no el resto).
- [ ] En la Vista de detalle de Lecciones, la parte de asistencia solo debe poder verla el profesor asociado a dicho curso. El resto si que podra verlo el alumno que pertenezca a dicho curso.
- [ ] Actualizar controlador para impedir a no autorizados a acceder a las vistas que no deben. (Aunque se oculte el boton de 'Lecciones' un usuario no loggeado puede acceder por url).



### Pendiente
- El gestor va asociado a academia? Yo pondría un gestor general para todas las academias, si se pone uno por academia, sí va asociado.
- Hay cursos sin academia? No
- Hay cursos que pueden estar en varias academias al mismo tiempo? Lo que decidamos
- Hay varios profesores por curso? Lo que decidamos
- Subscripciones y planes de pago? Yo aquí haría una simulación de pago automático, de forma que el alumno paga, se confirma automáticamente y listo.


### Propuestas y arreglos
- Alfonso:
    - Feature exam: al dar a validar todo y enviar, volver a la vista de examenes y cerrar esa validacion
    - Feature exam: cuando un examen este para revision, indicarlo en la vista. Cuando el examen ya haya sido mandado a calificaciones se quita o se hace una distincion en la vista de terminados y acciones pendientes
    - Feature grades: poner las notas mas recientes al inicio o una distincion entre todas las notas y nuevas actualizaciones
    - 

- Ruben:
    - 

- Juanma:
    - 

- Pol:
    - 



## 7. Si sobra tiempo

- Ideas tras terminar el MVP


## 8. Dudas, ruegos y preguntas

- 



## Extra para no perderlo

### Funcionalidad Academias

- Qué hace: gestiona las academias que es la parte mas alta de gestion
- Reglas: Cada academia esta gestionada por un gestor asociado a esa academia. Cada academia tiene varios cursos.
- Modelo: 
- Controlador y acciones: 
- Vistas: 
- Pol

### Funcionalidad Cursos

- Qué hace: gestiona los cursos que cuelgan de las academias
- Reglas: Cada curso tiene varias lecciones, un profesor (pendiente de ver si más de uno), tiene varias clases y notas asociadas. Los alumnos se matriculan mediante la funcionalidad "Matriculacion"
- Modelo: Course.cs
- Controlador y acciones: CoursesController.cs
- Vistas: Index.cshtml, Details.cshtml y Form.cshtml
- Ruben

### Funcionalidad Matriculacion

- Qué hace: gestiona las matriculaciones de los alumnos (pendiente de ver si apartado de profesores)
- Reglas: Cada matricula asocia la posibilidad de que un alumno pueda entrar y usar las funcionalidades de un curso y lo que cuelga de él
- Modelo: 
- Controlador y acciones: 
- Vistas: 
- Alfonso

### Funcionalidad Aulas

- Qué hace: 
- Reglas: 
- Modelo: 
- Controlador y acciones: 
- Vistas: 
- Pol

### Funcionalidad Lecciones

- Qué hace: 
- Reglas: 
- Modelo: 
- Controlador y acciones: 
- Vistas: 
- Juanma

### Funcionalidad Asistencia

- Qué hace: Indica la asisencia o falta de un alumno a una clase.
- Reglas: El profesor marca si el alumno ha asistido a clase o no.
- Modelo: Attendance.cs
- Controlador y acciones: AttendanceController.cs
- Vistas: Index.cshtml, Details.cshtml y Form.cshtml
- Ruben

### Funcionalidad Calificaciones

- Qué hace: 
- Reglas: 
- Modelo: 
- Controlador y acciones: 
- Vistas: 
- Alfonso