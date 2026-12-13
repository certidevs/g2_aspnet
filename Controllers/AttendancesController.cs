using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.ViewModels.Attendances;
using Microsoft.EntityFrameworkCore;
using G2AspNet.Utilities;

namespace G2AspNet.Controllers;

// El controlador se llama AttendancesController (en plural, como el resto y como las vistas de Views/Attendances).
public class AttendancesController : Controller
{
    private readonly ApplicationDbContext context;

    public AttendancesController(ApplicationDbContext context)
    {
        this.context = context;
    }

    /**
     * Lista las asistencias visibles para el usuario autenticado.
     * El personal ve todas y el estudiante solo las suyas.
     * Para profesores: acordeón por curso con alumnos.
     * Para alumnos: acordeón por curso con sus propias asistencias.
     */
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher + "," + RoleNames.Student)]
    public IActionResult Index(string? search)
    {
        // Include carga las relaciones: sin él, Lesson y Enrollment llegarían vacíos a la vista.
        var query = context.Attendances
            .Include(attendance => attendance.Lesson)
            .Include(attendance => attendance.Enrollment).ThenInclude(enrollment => enrollment!.Student)
            .Include(attendance => attendance.Enrollment).ThenInclude(enrollment => enrollment!.Course)
            .AsQueryable();

        var isStaff = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Teacher) || User.IsInRole(RoleNames.Gestor);
        var userId = User.GetRequiredUserId();

        if (!isStaff)
        {
            query = query.Where(attendance =>
                attendance.Enrollment!.StudentId == userId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(attendance =>
                attendance.Lesson!.Name.Contains(search)
                || attendance.Enrollment!.Course!.Name.Contains(search)
                || attendance.Enrollment!.Student!.DisplayName!.Contains(search));
        }

        var attendances = query.OrderBy(a => a.Id).ToList();

        // Agrupamos según el rol para evitar crear ViewModels nuevos.
        if (!isStaff)
        {
            // Alumno: agrupamos por curso, con contadores y detalle de lecciones.
            var studentCourses = attendances
                .GroupBy(a => new { a.Enrollment!.Course!.Id, a.Enrollment!.Course!.Name })
                .Select(g => new
                {
                    CourseId = g.Key.Id,
                    CourseName = g.Key.Name,
                    PresentCount = g.Count(a => a.Status == AttendanceStatus.Present),
                    AbsentCount = g.Count(a => a.Status == AttendanceStatus.Absent),
                    LateCount = g.Count(a => a.Status == AttendanceStatus.Late),
                    ExcusedCount = g.Count(a => a.Status == AttendanceStatus.Excused),
                    Lessons = g.Select(a => new
                    {
                        LessonId = a.Lesson!.Id,
                        LessonName = a.Lesson!.Name,
                        StartDate = a.Lesson!.StartDate,
                        Status = a.Status
                    }).OrderBy(l => l.StartDate).ToList()
                })
                .OrderBy(c => c.CourseName)
                .ToList();

            ViewBag.StudentCourses = studentCourses;
        }
        else
        {
            // Profesor/Gestor/Admin: acordeón por curso, dentro alumnos.
            // El profesor solo ve sus propios cursos (Course.TeacherId == userId).
            var queryTeacher = attendances.AsQueryable();
            if (User.IsInRole(RoleNames.Teacher) && !User.IsInRole(RoleNames.Admin) && !User.IsInRole(RoleNames.Gestor))
            {
                queryTeacher = queryTeacher.Where(a => a.Enrollment!.Course!.TeacherId == userId);
            }

            var teacherCourses = queryTeacher
                .GroupBy(a => new { a.Enrollment!.Course!.Id, a.Enrollment!.Course!.Name })
                .Select(g => new
                {
                    CourseId = g.Key.Id,
                    CourseName = g.Key.Name,
                    Students = g.GroupBy(a => new { a.Enrollment!.Student!.Id, a.Enrollment!.Student!.DisplayName })
                        .Select(s => new
                        {
                            EnrollmentId = s.First().Enrollment!.Id,
                            StudentName = s.Key.DisplayName ?? s.First().Enrollment!.Student!.UserName,
                            PresentCount = s.Count(a => a.Status == AttendanceStatus.Present),
                            AbsentCount = s.Count(a => a.Status == AttendanceStatus.Absent),
                            LateCount = s.Count(a => a.Status == AttendanceStatus.Late),
                            ExcusedCount = s.Count(a => a.Status == AttendanceStatus.Excused),
                            Total = s.Count()
                        }).OrderBy(s => s.StudentName).ToList()
                })
                .OrderBy(c => c.CourseName)
                .ToList();

            ViewBag.TeacherCourses = teacherCourses;
        }

        var model = new AttendanceIndexViewModel
        {
            Search = search,
            Attendances = attendances
                .Select(attendance => new AttendanceListItemViewModel { Attendance = attendance })
                .ToList()
        };

        return View(model);
    }

    // Detalle de un alumno: muestra todas las lecciones del curso con el estado de asistencia de ese alumno.
    // Solo accesible para profesor (dueño del curso), admin y gestor.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher + "," + RoleNames.Gestor)]
    public async Task<IActionResult> Details(int enrollmentId)
    {
        var userId = User.GetRequiredUserId();

        var enrollment = await context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId);

        if (enrollment == null)
            return NotFound();

        // Si es profesor (no admin/gestor), verificar que es dueño del curso
        if (User.IsInRole(RoleNames.Teacher) && !User.IsInRole(RoleNames.Admin) && !User.IsInRole(RoleNames.Gestor))
        {
            if (enrollment.Course!.TeacherId != userId)
                return Forbid();
        }

        // Todas las lecciones del curso ordenadas por fecha
        var lessons = await context.Lessons
            .Where(l => l.CourseId == enrollment.CourseId)
            .OrderBy(l => l.StartDate)
            .ToListAsync();

        // Para cada lección, buscar si existe asistencia de este alumno
        var lessonStatuses = lessons.Select(l => new
        {
            LessonId = l.Id,
            LessonName = l.Name,
            StartDate = l.StartDate,
            Status = context.Attendances
                .Where(a => a.LessonId == l.Id && a.EnrollmentId == enrollmentId)
                .Select(a => (AttendanceStatus?)a.Status)
                .FirstOrDefault()
        }).ToList();

        ViewBag.StudentName = enrollment.Student?.DisplayName ?? enrollment.Student?.UserName;
        ViewBag.CourseName = enrollment.Course?.Name ?? string.Empty;
        ViewBag.EnrollmentId = enrollmentId;
        ViewBag.LessonStatuses = lessonStatuses;

        return View();
    }

    // Formulario para editar una asistencia existente.
    [HttpGet]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    public IActionResult Edit(int id)
    {
        var attendance = context.Attendances.Find(id);
        if (attendance == null)
        {
            return NotFound();
        }
        LoadDropdowns(attendance);
        return View("Form", attendance);
    }

    // Elimina una asistencia por su identificador.
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var attendance = context.Attendances.Find(id);
        if (attendance == null)
        {
            return NotFound();
        }
        var lessonId = attendance.LessonId;
        context.Attendances.Remove(attendance);
        context.SaveChanges();

        TempData["Message"] = "Asistencia eliminada correctamente.";
        return RedirectToAction("Index", "Attendances", new { id = attendance.Id });
    }

    // Muestra el formulario para crear una nueva asistencia en una lección y matrícula dadas.
    [HttpGet]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    public IActionResult Create(int lessonId, int enrollmentId)
    {
        var attendance = new Attendance
        {
            LessonId = lessonId,
            EnrollmentId = enrollmentId,
            Status = AttendanceStatus.Present
        };

        LoadDropdowns(attendance);
        TempData["Message"] = "Creando nueva asistencia para la lección y matrícula seleccionadas.";
        return View("Form", attendance);
    }

    // Guarda una nueva asistencia creada desde el formulario.
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Attendance attendance)
    {
        CheckNotDuplicated(attendance);

        if (!ModelState.IsValid)
        {
            return View("Form", attendance);
        }
        if (ModelState.IsValid)
        {
            context.Attendances.Add(attendance);
            context.SaveChanges();
            TempData["Message"] = "Asistencia creada correctamente.";
            return RedirectToAction("Details", "Lessons", new { id = attendance.LessonId });
        }

        LoadDropdowns(attendance);
        return View("Form", attendance);
    }

    // Guarda los cambios de una asistencia editada desde el formulario.
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Save(Attendance attendance)
    {
        CheckNotDuplicated(attendance);
        if (!ModelState.IsValid)
        {
            return View("Form", attendance);
        }
        if (ModelState.IsValid)
        {
            context.Attendances.Update(attendance);
            context.SaveChanges();
            return RedirectToAction("Details", "Lessons", new { id = attendance.LessonId });
        }

        LoadDropdowns(attendance);
        TempData["Message"] = "Asistencia actualizada correctamente.";
        return View("Form", attendance);
    }

    // Hay un índice único (LessonId + EnrollmentId): una matrícula solo puede tener una asistencia por lección.
    // Lo comprobamos antes de guardar para mostrar un mensaje en el formulario en vez de un error 500.
    private void CheckNotDuplicated(Attendance attendance)
    {
        var exists = context.Attendances.Any(a =>
            a.LessonId == attendance.LessonId
            && a.EnrollmentId == attendance.EnrollmentId
            && a.Id != attendance.Id);

        if (exists)
        {
            ModelState.AddModelError(nameof(Attendance.EnrollmentId), "Esa matrícula ya tiene asistencia registrada en esa lección.");
        }
    }

    // Rellena los dos desplegables del formulario: la lección y la matrícula (alumno + curso).
    private void LoadDropdowns(Attendance attendance)
    {
        var lessons = context.Lessons
            .Include(l => l.Course)
            .OrderBy(l => l.StartDate)
            .ToList()
            .Select(l => new { l.Id, Text = $"{l.Course?.Name} · {l.Name} ({l.StartDate:dd/MM/yyyy})" });
        ViewBag.Lessons = new SelectList(lessons, "Id", "Text", attendance.LessonId);

        var enrollments = context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .OrderBy(e => e.Id)
            .ToList()
            .Select(e => new { e.Id, Text = $"{e.Student?.DisplayName ?? e.Student?.UserName} · {e.Course?.Name}" });
        ViewBag.Enrollments = new SelectList(enrollments, "Id", "Text", attendance.EnrollmentId);
    }

    // Cambia el estado de una asistencia (o la crea si no existe) sin recargar la página.
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    public IActionResult SetStatus(int lessonId, int enrollmentId, AttendanceStatus status)
    {
        var attendance = context.Attendances
            .FirstOrDefault(a => a.LessonId == lessonId && a.EnrollmentId == enrollmentId);

        if (attendance == null)
        {
            attendance = new Attendance
            {
                LessonId = lessonId,
                EnrollmentId = enrollmentId,
                Status = status
            };
            context.Attendances.Add(attendance);
        }
        else
        {
            attendance.Status = status;
            context.Attendances.Update(attendance);
        }

        context.SaveChanges();
        return Json(new { success = true, status = status.ToString() });
    }
}
