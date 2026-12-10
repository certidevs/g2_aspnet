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

    /// <summary>Comprueba el ámbito docente de una asistencia y la coherencia entre lección y matrícula.</summary>
    private bool CanManageAttendance(Attendance attendance)
    {
        var userId = User.GetRequiredUserId();
        var isAdmin = User.IsInRole(RoleNames.Admin);
        return context.Lessons.Any(l => l.Id == attendance.LessonId
            && (isAdmin || l.Course!.TeacherId == userId)
            && context.Enrollments.Any(e => e.Id == attendance.EnrollmentId && e.CourseId == l.CourseId));
    }

    /// <summary>Recupera una asistencia existente sin permitir saltar a un curso ajeno.</summary>
    private bool CanManageExisting(int id)
    {
        var attendance = context.Attendances.AsNoTracking().FirstOrDefault(a => a.Id == id);
        return attendance != null && CanManageAttendance(attendance);
    }

    /**
    * Lista las asistencias visibles para el usuario autenticado.
    * El personal ve todas y el estudiante solo las suyas.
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

        var isStaff = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Teacher);

        if (User.IsInRole(RoleNames.Teacher) && !User.IsInRole(RoleNames.Admin))
        {
            var userId = User.GetRequiredUserId();
            query = query.Where(a => a.Lesson!.Course!.TeacherId == userId
                && a.Enrollment!.CourseId == a.Lesson.CourseId);
        }
        else if (!isStaff)
        {
            var userId = User.GetRequiredUserId();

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

        var model = new AttendanceIndexViewModel
        {
            Search = search,
            Attendances = query
                .OrderBy(attendance => attendance.Id)
                .ToList()
                .Select(attendance => new AttendanceListItemViewModel { Attendance = attendance })
                .ToList()
        };

        return View(model);
    }

    // Detalle de una asistencia: a qué lección, de qué alumno y de qué curso.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher + "," + RoleNames.Student)]
    public IActionResult Details(int id)
    {
        var attendance = context.Attendances
            .Include(a => a.Lesson).ThenInclude(l => l!.Course)
            .Include(a => a.Enrollment).ThenInclude(e => e!.Student)
            .Include(a => a.Enrollment).ThenInclude(e => e!.Course)
            .FirstOrDefault(a => a.Id == id);

        if (attendance == null)
        {
            return NotFound();
        }

        var isStaff = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Teacher);
        if (User.IsInRole(RoleNames.Teacher) && !CanManageAttendance(attendance))
        {
            return Forbid();
        }
        if ((!isStaff) && attendance.Enrollment?.StudentId != User.GetRequiredUserId())
        {
            return NotFound();
        }

        return View(attendance);
    }

    // Método Edit
    [HttpGet]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    public IActionResult Edit(int id)
    {
        if (!CanManageExisting(id)) return Forbid();
        var attendance = context.Attendances.Find(id);
        if (attendance == null)
        {
            return NotFound();
        }
        LoadDropdowns(attendance);
        return View("Form", attendance);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!CanManageExisting(id)) return Forbid();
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

        if ((lessonId != 0 || enrollmentId != 0) && !CanManageAttendance(attendance)) return Forbid();

        LoadDropdowns(attendance);
        TempData["Message"] = "Creando nueva asistencia para la lección y matrícula seleccionadas.";
        return View("Form", attendance);
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Attendance attendance)
    {
        if (attendance.Id != 0 || !CanManageAttendance(attendance)) return Forbid();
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

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Save(Attendance attendance)
    {
        if (!CanManageExisting(attendance.Id) || !CanManageAttendance(attendance)) return Forbid();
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
        var userId = User.GetRequiredUserId();
        var isAdmin = User.IsInRole(RoleNames.Admin);
        var lessons = context.Lessons
            .Include(l => l.Course)
            .Where(l => isAdmin || l.Course!.TeacherId == userId)
            .OrderBy(l => l.StartDate)
            .ToList()
            .Select(l => new { l.Id, Text = $"{l.Course?.Name} · {l.Name} ({l.StartDate:dd/MM/yyyy})" });
        ViewBag.Lessons = new SelectList(lessons, "Id", "Text", attendance.LessonId);

        var enrollments = context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Where(e => isAdmin || e.Course!.TeacherId == userId)
            .OrderBy(e => e.Id)
            .ToList()
            .Select(e => new { e.Id, Text = $"{e.Student?.DisplayName ?? e.Student?.UserName} · {e.Course?.Name}" });
        ViewBag.Enrollments = new SelectList(enrollments, "Id", "Text", attendance.EnrollmentId);
    }
}
