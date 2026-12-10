using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // SelectList (desplegable del formulario)
using Microsoft.EntityFrameworkCore;
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.Services;
using Microsoft.AspNetCore.Authorization;
using G2AspNet.Utilities;

namespace G2AspNet.Controllers;

public class GradesController : Controller
{
    private readonly ApplicationDbContext context;
    private readonly ImageStorage images;

    public GradesController(ApplicationDbContext context, ImageStorage images)
    {
        this.context = context;
        this.images = images;
    }

    // Devuelve las notas visibles según el rol del usuario.
    // El administrador ve todas; el docente solo las de sus cursos y el alumno las suyas.
    private IQueryable<Grade> VisibleGrades()
    {
        var query = context.Grades
            .Include(g => g.Enrollment).ThenInclude(e => e!.Student)
            .Include(g => g.Enrollment).ThenInclude(e => e!.Course)
            .AsQueryable();

        var isStaff = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Teacher);
        if (User.IsInRole(RoleNames.Teacher) && !User.IsInRole(RoleNames.Admin))
        {
            var teacherId = User.GetRequiredUserId();
            query = query.Where(g => g.Enrollment!.Course!.TeacherId == teacherId);
        }
        else if (!isStaff)
        {
            var userId = User.GetRequiredUserId();
            query = query.Where(g => g.Enrollment!.StudentId == userId);
        }

        return query;
    }

    [Authorize]
    public IActionResult Index()
    {
        var query = VisibleGrades();

        var isStaff = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Teacher);
        var userId = User.GetRequiredUserId();

        var grades = query.OrderByDescending(g => g.GradedAt).ToList();

        if (!isStaff)
        {
            var newGrades = grades.Where(g => g.Enrollment!.StudentId == userId && !g.IsRead).ToList();
            var readGrades = grades.Where(g => g.Enrollment!.StudentId == userId && g.IsRead).ToList();

            ViewBag.NewGrades = newGrades;
            ViewBag.ReadGrades = readGrades;
        }
        else
        {
            ViewBag.AllGrades = grades;
        }

        return View();
    }

    // Detalle de una nota con la matrícula a la que pertenece (alumno y curso).
    [Authorize]
    [HttpGet]
    public IActionResult Details(int id)
    {
        var grade = VisibleGrades()
            .FirstOrDefault(g => g.Id == id);

        if (grade == null)
        {
            return NotFound();
        }

        // Igual que en Index: el profesorado ve todas las notas y un alumno solo las suyas.
        var isStaff = User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Teacher);
        if (!isStaff && grade.Enrollment?.StudentId != User.GetRequiredUserId())
        {
            return Forbid();
        }

        // Marcar como leída si es el alumno quien la consulta
        if (!isStaff && !grade.IsRead)
        {
            grade.IsRead = true;
            context.SaveChanges();
        }

        return View(grade);
    }

    // Rellena el desplegable del formulario con las matrículas (alumno + curso).
    // Antes era un campo numérico donde había que teclear el Id: un Id que no existe daba un error 500.
    private void LoadEnrollments(Grade grade)
    {
        var query = context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .AsQueryable();

        var isAdmin = User.IsInRole(RoleNames.Admin);
        if (!isAdmin)
        {
            var teacherId = User.GetRequiredUserId();
            query = query.Where(e => e.Course!.TeacherId == teacherId);
        }

        var enrollments = query
            .OrderBy(e => e.Id)
            .ToList()
            .Select(e => new { e.Id, Text = "{e.Student?.DisplayName ?? e.Student?.UserName} · {e.Course?.Name}" });
        ViewBag.Enrollments = new SelectList(enrollments, "Id", "Text", grade.EnrollmentId);
    }

    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpGet]
    public IActionResult Create()
    {
        var grade = new Grade();
        LoadEnrollments(grade);
        return View("Form", grade);
    }

    [Authorize(Roles = RoleNames.Admin + ", " + RoleNames.Teacher)]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var grade = context.Grades
            .Include(g => g.Enrollment).ThenInclude(e => e!.Course)
            .FirstOrDefault(g => g.Id == id);
        if (grade == null)
        {
            return NotFound();
        }

        var isAdmin = User.IsInRole(RoleNames.Admin);
        if (!isAdmin && !GradeRules.EsDocenteDelCurso(context, grade.Enrollment!.CourseId, User.GetRequiredUserId()))
        {
            return Forbid();
        }

        LoadEnrollments(grade);
        return View("Form", grade);
    }

    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult Save(Grade grade, IFormFile? image, bool removeImage)
    {
        // Se comprueban tanto la nota original como la matrícula enviada antes de procesar archivos.
        var teacherId = User.GetRequiredUserId();
        if (!User.IsInRole(RoleNames.Admin))
        {
            if (!context.Enrollments.Any(e => e.Id == grade.EnrollmentId && e.Course!.TeacherId == teacherId)
                || (grade.Id != 0 && !VisibleGrades().Any(g => g.Id == grade.Id)))
            {
                return Forbid();
            }
        }

        // Un intento vinculado debe corresponder al mismo alumno y al mismo curso de la matrícula.
        if (grade.ExamAttemptId.HasValue && !context.ExamAttempts.Any(a => a.Id == grade.ExamAttemptId
            && context.Enrollments.Any(e => e.Id == grade.EnrollmentId
                && e.StudentId == a.StudentId && e.CourseId == a.Exam!.CourseId)))
        {
            return Forbid();
        }

        // La matrícula tiene que existir: si no, la base de datos rechaza la clave foránea (error 500).
        if (!context.Enrollments.Any(e => e.Id == grade.EnrollmentId))
        {
            ModelState.AddModelError(nameof(Grade.EnrollmentId), "Selecciona una matrícula.");
        }

        if (!ModelState.IsValid)
        {
            LoadEnrollments(grade);
            return View("Form", grade);
        }

        if (grade.Id == 0)
        {
            // Guardar imagen si se subió, o asignar placeholder aleatorio fijo
            if (image != null)
            {
                var upload = images.Save(image, ImageFolder.Exams);
                if (!upload.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, upload.Error!);
                    LoadEnrollments(grade);
                    return View("Form", grade);
                }
                grade.ImageFileName = upload.FileName;
            }
            else
            {
                grade.ImageFileName = $"placeholder{new Random().Next(1, 5)}.jpg";
            }

            context.Grades.Add(grade);
        }
        else
        {
            var existing = context.Grades
                .Include(g => g.Enrollment).ThenInclude(e => e!.Course)
                .FirstOrDefault(g => g.Id == grade.Id);
            if (existing == null)
            {
                return NotFound();
            }

            var isAdmin = User.IsInRole(RoleNames.Admin);
            if (!isAdmin && !GradeRules.EsDocenteDelCurso(context, existing.Enrollment!.CourseId, User.GetRequiredUserId()))
            {
                return Forbid();
            }

            // Guardar imagen si se subió, o mantener la actual / quitarla
            if (image != null)
            {
                var upload = images.Save(image, ImageFolder.Exams);
                if (!upload.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, upload.Error!);
                    LoadEnrollments(grade);
                    return View("Form", grade);
                }
                existing.ImageFileName = upload.FileName;
            }
            else if (removeImage)
            {
                existing.ImageFileName = null;
            }
            else
            {
                existing.ImageFileName = context.Grades.AsNoTracking().Where(g => g.Id == grade.Id).Select(g => g.ImageFileName).FirstOrDefault();
            }

            existing.Value = grade.Value;
            existing.Comments = grade.Comments;
            existing.GradeType = grade.GradeType;
            existing.GradedAt = DateTime.UtcNow;
            context.Grades.Update(existing);
        }

        context.SaveChanges();

        TempData["Message"] = "Nota guardada correctamente.";
        return RedirectToAction("Index");
    }

    [Authorize(Roles = RoleNames.Admin + ", " + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var grade = context.Grades
            .Include(g => g.Enrollment).ThenInclude(e => e!.Course)
            .FirstOrDefault(g => g.Id == id);
        if (grade == null)
        {
            return NotFound();
        }

        var isAdmin = User.IsInRole(RoleNames.Admin);
        if (!isAdmin && !GradeRules.EsDocenteDelCurso(context, grade.Enrollment!.CourseId, User.GetRequiredUserId()))
        {
            return Forbid();
        }

        context.Grades.Remove(grade);
        context.SaveChanges();

        TempData["Message"] = "Nota borrada.";
        return RedirectToAction("Index");
    }

    // Crea una nota en Grades a partir de un intento de examen validado.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpGet]
    public IActionResult CreateFromExamAttempt(int attemptId)
    {
        var attempt = context.ExamAttempts
            .Include(ea => ea.Exam)
            .Include(ea => ea.Student)
            .FirstOrDefault(ea => ea.Id == attemptId);

        if (attempt == null)
        {
            return NotFound();
        }

        if (!User.IsInRole(RoleNames.Admin)
            && (attempt.Exam == null || !GradeRules.EsDocenteDelCurso(context, attempt.Exam.CourseId, User.GetRequiredUserId())))
        {
            return Forbid();
        }

        ViewBag.ExamAttempt = attempt;
        ViewBag.ExamAttemptId = attemptId;
        return View();
    }

    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult CreateFromExamAttempt(int attemptId, double Value, string Comments)
    {
        var attempt = context.ExamAttempts
            .Include(ea => ea.Exam)
            .Include(ea => ea.Student)
            .FirstOrDefault(ea => ea.Id == attemptId);

        if (attempt == null)
        {
            return NotFound();
        }

        if (!User.IsInRole(RoleNames.Admin)
            && (attempt.Exam == null || !GradeRules.EsDocenteDelCurso(context, attempt.Exam.CourseId, User.GetRequiredUserId())))
        {
            return Forbid();
        }

        if (!attempt.Validado)
        {
            TempData["Error"] = "Este intento aún no ha sido validado por el profesor.";
            return RedirectToAction("TryDetail", "Exams", new { attemptId });
        }

        // Buscar la matrícula del alumno en el curso del examen (estado activo o pendiente)
        var enrollment = context.Enrollments
            .FirstOrDefault(e => e.StudentId == attempt.StudentId
                && e.CourseId == attempt.Exam!.CourseId
                && EnrollmentRules.PlaceTakingStatuses.Contains(e.Status));

        if (enrollment == null)
        {
            TempData["Error"] = "No se encontró una matrícula activa para este alumno en este curso.";
            return RedirectToAction("TryDetail", "Exams", new { attemptId });
        }

        // Nota final: usar la del profesor si la puso, si no la automática
        double finalGrade = attempt.ProfesorNota ?? attempt.Score ?? 0;

        // Verificar si ya existe una nota para este intento
        var existingGrade = context.Grades.FirstOrDefault(g => g.ExamAttemptId == attemptId);

        if (existingGrade != null)
        {
            existingGrade.Value = Value;
            existingGrade.Comments = Comments;
            existingGrade.GradeType = GradeType.Exam;
            existingGrade.GradedAt = DateTime.UtcNow;
            context.Grades.Update(existingGrade);
        }
        else
        {
            var grade = new Grade
            {
                EnrollmentId = enrollment.Id,
                ExamAttemptId = attemptId,
                Value = Value,
                Comments = Comments,
                GradeType = GradeType.Exam,
                GradedAt = DateTime.UtcNow
            };
            context.Grades.Add(grade);
        }

        context.SaveChanges();

        var gradeId = existingGrade?.Id ?? context.Grades
            .Where(g => g.ExamAttemptId == attemptId)
            .Select(g => g.Id)
            .FirstOrDefault();

        TempData["Message"] = "Nota guardada correctamente en las calificaciones.";
        return RedirectToAction("Details", new { id = gradeId });
    }
}
