using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http; // IFormFile
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // SelectList (desplegables del formulario)
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.ViewModels.Courses;
using Microsoft.EntityFrameworkCore;
using G2AspNet.Utilities;
using G2AspNet.Services; // ImageStorage

namespace G2AspNet.Controllers;

public class CoursesController : Controller
{
    private readonly ApplicationDbContext context;
    private readonly ImageStorage imageStorage;

    public CoursesController(ApplicationDbContext context, ImageStorage imageStorage)
    {
        this.context = context;
        this.imageStorage = imageStorage;
    }

    private IQueryable<Course> ManageableCourses()
    {
        var query = context.Courses.AsQueryable();

        if (User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Gestor))
        {
            return query;
        }

        var userId = User.GetRequiredUserId();
        return query.Where(c => c.TeacherId == userId);
    }

    public IActionResult Index(string? search)
    {
        var query = User.IsInRole(RoleNames.Teacher) ? ManageableCourses() : context.Courses.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(course => course.Name.Contains(search));
        }

        var model = new CourseIndexViewModel
        {
            Search = search,
            Courses = query
                .OrderBy(course => course.Name)
                .Select(course => new CourseListItemViewModel { Course = course })
                .ToList()
        };

        return View(model);
    }

    // Rellena los desplegables del formulario: el centro (obligatorio) y el profesor (opcional).
    // Sin el desplegable del centro, AcademyId llegaba como 0, la clave foránea fallaba y daba un error 500.
    private void LoadAcademiesAndTeachers(Course course)
    {
        ViewBag.Academies = new SelectList(context.Academies.OrderBy(a => a.Name).ToList(), "Id", "Name", course.AcademyId);

        // Profesores = usuarios con el rol Teacher (se unen las tablas de usuarios, roles de usuario y roles).
        var teachers = (from user in context.Users
                        join userRole in context.UserRoles on user.Id equals userRole.UserId
                        join role in context.Roles on userRole.RoleId equals role.Id
                        where role.Name == RoleNames.Teacher
                        select user).ToList();
        ViewBag.Teachers = new SelectList(
            teachers.OrderBy(t => t.DisplayName).Select(t => new { t.Id, Name = t.DisplayName ?? t.UserName }),
            "Id", "Name", course.TeacherId);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor)]
    public IActionResult Create()
    {
        var course = new Course();

        // Recuperar el nombre de imagen guardado en TempData tras un error de validación previa,
        // para que la previsualización no se pierda al volver al formulario.
        var tempImage = TempData["CourseImageFileName"] as string;
        if (!string.IsNullOrEmpty(tempImage))
        {
            course.ImageFileName = tempImage;
            TempData.Remove("CourseImageFileName");
        }

        LoadAcademiesAndTeachers(course);
        return View("Form", course);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor + "," + RoleNames.Teacher)]
    public IActionResult Edit(int id)
    {
        var course = ManageableCourses().FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        LoadAcademiesAndTeachers(course);
        return View("Form", course);
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var course = context.Courses.Include(c => c.Academy).Include(c => c.Teacher).FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        if (User.IsInRole(RoleNames.Teacher) && !ManageableCourses().Any(c => c.Id == id))
        {
            return Forbid();
        }

        ViewBag.OccupiedPlaces = context.Enrollments
            .Count(e => e.CourseId == id && EnrollmentRules.PlaceTakingStatuses.Contains(e.Status));

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = User.GetRequiredUserId();
            ViewBag.MyEnrollment = context.Enrollments.FirstOrDefault(e => e.CourseId == id
                && e.StudentId == userId
                && EnrollmentRules.PlaceTakingStatuses.Contains(e.Status));
        }

        var canManage = (User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Gestor) || User.IsInRole(RoleNames.Teacher))
            && ManageableCourses().Any(c => c.Id == id);
        ViewBag.CanManage = canManage;
        if (canManage)
        {
            ViewBag.CourseEnrollments = context.Enrollments
                .Include(e => e.Student)
                .Where(e => e.CourseId == id)
                .OrderBy(e => e.EnrolledAt)
                .ToList();
        }

        return View("Details", course);
    }

    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult Start(int id)
    {
        var course = ManageableCourses()
            .Include(c => c.Enrollments)
            .FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        if (course.Status != CourseStatus.Open)
        {
            TempData["Error"] = "Solo se puede iniciar un curso abierto.";
            return RedirectToAction("Details", new { id });
        }

        if (!course.Enrollments.Any(e => e.Status == EnrollmentStatus.Active))
        {
            TempData["Error"] = "No se puede iniciar un curso sin ningún alumno con la matrícula activa.";
            return RedirectToAction("Details", new { id });
        }

        var unpaid = course.Enrollments.Where(e => e.Status == EnrollmentStatus.Pending).ToList();
        foreach (var enrollment in unpaid)
        {
            enrollment.Status = EnrollmentStatus.Dropped;
        }

        course.Status = CourseStatus.InProgress;
        context.SaveChanges();

        if (unpaid.Count == 0)
        {
            TempData["Message"] = "Curso iniciado.";
        }
        else
        {
            TempData["Message"] = $"Curso iniciado. Matrículas sin pagar dadas de baja: {unpaid.Count}.";
        }

        return RedirectToAction("Details", new { id });
    }

    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult Finish(int id)
    {
        var course = ManageableCourses()
            .Include(c => c.Enrollments)
            .FirstOrDefault(c => c.Id == id);
        if (course == null)
        {
            return NotFound();
        }

        if (course.Status != CourseStatus.InProgress)
        {
            TempData["Error"] = "Solo se puede finalizar un curso en progreso.";
            return RedirectToAction("Details", new { id });
        }

        var active = course.Enrollments.Where(e => e.Status == EnrollmentStatus.Active).ToList();
        foreach (var enrollment in active)
        {
            enrollment.Status = EnrollmentStatus.Completed;
        }

        course.Status = CourseStatus.Finished;
        context.SaveChanges();

        TempData["Message"] = $"Curso finalizado. Matrículas completadas: {active.Count}.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor + "," + RoleNames.Teacher)]
    [ValidateAntiForgeryToken]
    public IActionResult Save([Bind("Id,Name,Description,Level,Price,StartDate,EndDate,MaxStudents,Status,AcademyId,TeacherId")] Course course, IFormFile? image, bool removeImage)
    {
        // El centro tiene que existir: si no, la base de datos rechaza la clave foránea (error 500).
        if (!context.Academies.Any(a => a.Id == course.AcademyId))
        {
            ModelState.AddModelError(nameof(Course.AcademyId), "Selecciona un centro.");
        }

        // Solo se pueden asignar cuentas con el rol de profesor.
        if ((User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Gestor)) && course.TeacherId != null
            && !context.UserRoles.Any(ur => ur.UserId == course.TeacherId
                && context.Roles.Any(r => r.Id == ur.RoleId && r.Name == RoleNames.Teacher)))
        {
            ModelState.AddModelError(nameof(Course.TeacherId), "Selecciona un profesor válido.");
        }

        if (!ModelState.IsValid)
        {
            LoadAcademiesAndTeachers(course);
            return View("Form", course);
        }

        // Si estamos editando, cargamos el curso real para conservar la imagen actual si no se sube una nueva.
        if (course.Id != 0)
        {
            var existing = ManageableCourses().FirstOrDefault(c => c.Id == course.Id);
            if (existing == null)
            {
                return NotFound();
            }

            // Lógica de imagen: quitar, sustituir o mantener la actual.
            if (removeImage)
            {
                imageStorage.Delete(existing.ImageFileName);
                existing.ImageFileName = null;
            }
            else if (image is not null && image.Length > 0)
            {
                imageStorage.Delete(existing.ImageFileName);
                var result = imageStorage.Save(image, ImageFolder.Courses);
                if (result.Succeeded)
                {
                    existing.ImageFileName = result.FileName!;
                }
                else
                {
                    ModelState.AddModelError(string.Empty, result.Error!);
                }
            }
            // Si no hay imagen nueva y no se pide quitar, se mantiene la que ya tiene.

            // Copiamos los campos editables del formulario al entity real.
            existing.Name = course.Name;
            existing.Description = course.Description;
            existing.Level = course.Level;
            existing.Price = course.Price;
            existing.MaxStudents = course.MaxStudents;
            existing.Status = course.Status;
            existing.StartDate = course.StartDate;
            existing.EndDate = course.EndDate;
            existing.AcademyId = course.AcademyId;
            if (User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Gestor))
            {
                existing.TeacherId = course.TeacherId;
            }

            if (!ModelState.IsValid)
            {
                LoadAcademiesAndTeachers(existing);
                return View("Form", existing);
            }

            context.Courses.Update(existing);
        }
        else
        {
            if (!User.IsInRole(RoleNames.Admin) && !User.IsInRole(RoleNames.Gestor))
            {
                return Forbid();
            }
            // Si venimos de un error de validación previa y no se subió imagen nueva,
            // recuperar el nombre de imagen de TempData (a menos que se pida quitar).
            if ((image is null || image.Length == 0) && !removeImage)
            {
                var tempImage = TempData["CourseImageFileName"] as string;
                if (!string.IsNullOrEmpty(tempImage))
                {
                    course.ImageFileName = tempImage;
                    TempData.Remove("CourseImageFileName");
                }
            }
            else if (removeImage)
            {
                TempData.Remove("CourseImageFileName");
                course.ImageFileName = null;
            }

            // Creación: manejar la imagen si se subió una.
            if (image is not null && image.Length > 0)
            {
                var result = imageStorage.Save(image, ImageFolder.Courses);
                if (result.Succeeded)
                {
                    course.ImageFileName = result.FileName!;
                }
                else
                {
                    ModelState.AddModelError(string.Empty, result.Error!);
                }
            }

            // Si no se puso ninguna imagen, asignar un placeholder aleatorio para que el curso no quede sin foto.
            if (string.IsNullOrEmpty(course.ImageFileName))
            {
                var placeholders = new[] { "placeholder1.jpg", "placeholder2.jpg", "placeholder3.jpg" };
                course.ImageFileName = placeholders[Random.Shared.Next(placeholders.Length)];
            }

            if (!ModelState.IsValid)
            {
                // Guardar el nombre de imagen en TempData para no perderla en el próximo POST.
                if (!string.IsNullOrEmpty(course.ImageFileName))
                {
                    TempData["CourseImageFileName"] = course.ImageFileName;
                }

                LoadAcademiesAndTeachers(course);
                return View("Form", course);
            }

            course.Teacher = null;
            course.Academy = null;
            context.Courses.Add(course);
        }

        context.SaveChanges();

        TempData["Message"] = "Curso guardado correctamente.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor)]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var course = context.Courses.Find(id);
        if (course == null)
        {
            return NotFound();
        }

        // Un curso con matrículas es historial (Restrict): no se borra. Se avisa en vez de dar un error 500.
        if (context.Enrollments.Any(e => e.CourseId == id))
        {
            TempData["Error"] = $"No se puede borrar «{course.Name}» porque tiene matrículas.";
            return RedirectToAction("Index");
        }

        context.Courses.Remove(course);
        context.SaveChanges();

        TempData["Message"] = "Curso borrado correctamente.";
        return RedirectToAction("Index");
    }
}
