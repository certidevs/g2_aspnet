using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.Utilities;
using G2AspNet.ViewModels.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace G2AspNet.Controllers;

/// <summary>Permite al docente consultar sus alumnos y corregir únicamente su nombre.</summary>
[Authorize(Roles = RoleNames.Teacher)]
public sealed class StudentsController(ApplicationDbContext context) : Controller
{
    /// <summary>Selecciona alumnos de cursos propios y excluye cuentas con privilegios.</summary>
    private IQueryable<ApplicationUser> OwnStudents()
    {
        var teacherId = User.GetRequiredUserId();
        return context.Users.Where(student =>
            context.Enrollments.Any(enrollment => enrollment.StudentId == student.Id
                && enrollment.Course!.TeacherId == teacherId)
            && context.UserRoles.Any(userRole => userRole.UserId == student.Id
                && context.Roles.Any(role => role.Id == userRole.RoleId && role.Name == RoleNames.Student))
            && !context.UserRoles.Any(userRole => userRole.UserId == student.Id
                && context.Roles.Any(role => role.Id == userRole.RoleId
                    && (role.Name == RoleNames.Admin || role.Name == RoleNames.Gestor || role.Name == RoleNames.Teacher))));
    }

    /// <summary>Lista únicamente los nombres de alumnos relacionados con cursos propios.</summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var students = await OwnStudents().AsNoTracking().OrderBy(student => student.DisplayName)
            .Select(student => new StudentNameViewModel { Id = student.Id, DisplayName = student.DisplayName ?? "Alumno sin nombre" })
            .ToListAsync();
        return View(students);
    }

    /// <summary>Comprueba la relación docente antes de mostrar el formulario.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var student = await OwnStudents().AsNoTracking().FirstOrDefaultAsync(student => student.Id == id);
        if (student is null) return NotFound();
        return View(new StudentNameViewModel { Id = student.Id, DisplayName = student.DisplayName ?? string.Empty });
    }

    /// <summary>Vuelve a comprobar la relación y guarda solo el nombre, sin cuentas ni roles.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, StudentNameViewModel model)
    {
        if (id != model.Id) return BadRequest();
        var student = await OwnStudents().FirstOrDefaultAsync(student => student.Id == id);
        if (student is null) return NotFound();
        if (string.IsNullOrWhiteSpace(model.DisplayName))
            ModelState.AddModelError(nameof(model.DisplayName), "Escribe el nombre del alumno.");
        if (!ModelState.IsValid) return View(model);
        student.DisplayName = model.DisplayName.Trim();
        await context.SaveChangesAsync();
        TempData["Message"] = "Nombre del alumno actualizado.";
        return RedirectToAction(nameof(Index));
    }
}
