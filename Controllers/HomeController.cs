using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.ViewModels.Home; // StudentHomeViewModel
using G2AspNet.Utilities; // EnrollmentRules
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization; // [Authorize(Roles=...)]
using Microsoft.AspNetCore.Identity; // GetRequiredUserId(), UserManager<ApplicationUser>

namespace G2AspNet.Controllers;

/// <summary>Página de inicio: cifras de la plataforma y próximos cursos abiertos.</summary>
public sealed class HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : Controller
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    public async Task<IActionResult> Index()
    {
        // Si el usuario es un estudiante logueado, enviarlo directo a su panel de inicio.
        if (User.Identity?.IsAuthenticated == true && User.IsInRole(RoleNames.Student))
        {
            return RedirectToAction(nameof(StudentDashboard));
        }

        // Si el usuario es un profesor logueado, enviarlo directo a su panel de inicio.
        if (User.Identity?.IsAuthenticated == true && User.IsInRole(RoleNames.Teacher))
        {
            return RedirectToAction(nameof(TeacherDashboard));
        }

        ViewData["Academies"] = await context.Academies.CountAsync();
        ViewData["Courses"] = await context.Courses.CountAsync(c => c.Status == CourseStatus.Open || c.Status == CourseStatus.InProgress);
        ViewData["Enrollments"] = await context.Enrollments.CountAsync();
        ViewData["Lessons"] = await context.Lessons.CountAsync();

        // Los tres cursos abiertos que empiezan antes.
        var upcoming = await context.Courses
            .AsNoTracking()
            .Include(c => c.Academy)
            .Where(c => c.Status == CourseStatus.Open)
            .OrderBy(c => c.StartDate)
            .Take(3)
            .ToListAsync();
        ViewData["UpcomingCourses"] = upcoming;

        return View();
    }

    // Panel de inicio rápido para alumnos: próxima lección, cursos activos y cursos para matricularse.
    [Authorize(Roles = RoleNames.Student)]
    public async Task<IActionResult> StudentDashboard()
    {
        var userId = User.GetRequiredUserId();

        // Nombre amigable del usuario (DisplayName), no el username técnico.
        var usuario = await _userManager.FindByIdAsync(userId);
        var nombreUsuario = usuario?.DisplayName ?? "alumno";

        // Matrículas válidas del alumno (Pending, Active, etc.)
        var matriculasValidas = await context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.StudentId == userId && EnrollmentRules.PlaceTakingStatuses.Contains(e.Status))
            .ToListAsync();

        var cursosActivos = matriculasValidas
            .Select(e => e.Course!)
            .OrderBy(c => c.Name)
            .ToList();

        var tieneMatriculas = cursosActivos.Any();
        var idsCursosActivos = cursosActivos.Select(c => c.Id).ToList();
        var ahora = DateTime.UtcNow;

        // Próximas lecciones: hasta 3, las más próximas en el tiempo entre los cursos activos del alumno.
        List<Lesson> proximasLecciones = new();
        if (tieneMatriculas)
        {
            proximasLecciones = await context.Lessons
                .Include(l => l.Course)
                .Include(l => l.Classroom)
                .Where(l => idsCursosActivos.Contains(l.CourseId) && l.StartDate > DateTime.UtcNow)
                .OrderBy(l => l.StartDate)
                .Take(3)
                .ToListAsync();
        }

        // Cursos disponibles para matricularse: abiertos, que no hayan empezado y que el alumno no tenga ya.
        var cursosDisponibles = await context.Courses
            .Where(c => c.Status == CourseStatus.Open
                 && c.StartDate > DateOnly.FromDateTime(DateTime.UtcNow)
                 && !context.Enrollments.Any(e =>
                     e.CourseId == c.Id &&
                     e.StudentId == userId &&
                     EnrollmentRules.PlaceTakingStatuses.Contains(e.Status)))
            .OrderBy(c => c.StartDate)
            .Take(3)
            .ToListAsync();

        var examenesDisponibles = await context.Exams
            .Where(e => idsCursosActivos.Contains(e.CourseId)
                 && (!e.FechaCierre.HasValue || e.FechaCierre.Value > ahora))
            .ToListAsync();

        int examenesDisponiblesCount = 0;
        foreach (var ex in examenesDisponibles)
        {
            var intentosRealizados = await context.ExamAttempts
                .CountAsync(a => a.ExamId == ex.Id && a.StudentId == userId && a.IsCompleted);
            if (intentosRealizados < ex.MaxIntentos)
                examenesDisponiblesCount++;
        }

        var model = new StudentHomeViewModel
        {
            NombreUsuario = nombreUsuario,
            ProximasLecciones = proximasLecciones,
            CursosActivos = cursosActivos,
            CursosDisponibles = cursosDisponibles,
            TieneMatriculas = tieneMatriculas,
            TotalExamenesDisponibles = examenesDisponiblesCount,
            TotalCursosMatriculados = cursosActivos.Count,
            ProximaLeccion = proximasLecciones.FirstOrDefault(),
            PromedioNotas = calcularPromedioNotas(userId),
            ExamenesAbiertos = await context.Exams
                .Where(e => idsCursosActivos.Contains(e.CourseId)
                     && (!e.FechaCierre.HasValue || e.FechaCierre.Value > ahora))
                .OrderBy(e => e.FechaCierre ?? DateTime.MaxValue)
                .Take(3)
                .ToListAsync()
        };

        return View(model);
    }

    private double? calcularPromedioNotas(string userId)
    {
        var notas = context.Grades
            .Include(g => g.Enrollment)
            .Where(g => g.Enrollment != null && g.Enrollment.StudentId == userId && g.Value.HasValue)
            .Select(g => g.Value!.Value)
            .ToList();

        if (notas.Count == 0)
            return null;

        return notas.Average();
    }

    // Panel de inicio rápido para profesores: próximas lecciones, exámenes pendientes de revisión y resumen.
    [Authorize(Roles = RoleNames.Teacher)]
    public async Task<IActionResult> TeacherDashboard()
    {
        var userId = User.GetRequiredUserId();

        // Nombre amigable del usuario (DisplayName), no el username técnico.
        var usuario = await _userManager.FindByIdAsync(userId);
        var nombreUsuario = usuario?.DisplayName ?? "profesor";

        // Cursos que imparte este profesor.
        var cursosProfesor = await context.Courses
            .Where(c => c.TeacherId == userId)
            .ToListAsync();

        var totalCursos = cursosProfesor.Count;
        var idsCursos = cursosProfesor.Select(c => c.Id).ToList();

        // Alumnos únicos matriculados en sus cursos (matrícula válida).
        var totalAlumnos = await context.Enrollments
            .Where(e => idsCursos.Contains(e.CourseId) && EnrollmentRules.PlaceTakingStatuses.Contains(e.Status))
            .Select(e => e.StudentId)
            .Distinct()
            .CountAsync();

        // Exámenes pendientes de revisión: cerrados (FechaCierre pasado) y no validados, del profesor.
        var ahora = DateTime.UtcNow;
        var examenesPendientes = await context.Exams
            .Where(e => e.TeacherId == userId
                 && e.FechaCierre.HasValue
                 && e.FechaCierre.Value <= ahora
                 && !e.Validated)
            .OrderBy(e => e.FechaCierre!.Value)
            .Take(3)
            .ToListAsync();

        // Próximas lecciones: las más próximas en el tiempo entre sus cursos.
        var proximasLecciones = await context.Lessons
            .Include(l => l.Course)
            .Include(l => l.Classroom)
            .Where(l => idsCursos.Contains(l.CourseId) && l.StartDate > ahora)
            .OrderBy(l => l.StartDate)
            .Take(3)
            .ToListAsync();

        var model = new TeacherHomeViewModel
        {
            NombreUsuario = nombreUsuario,
            TotalCursos = totalCursos,
            TotalAlumnos = totalAlumnos,
            TotalExamenesPendientes = examenesPendientes.Count,
            ProximasLecciones = proximasLecciones,
            ExamenesPendientes = examenesPendientes
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
    });
}
