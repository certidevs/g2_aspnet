using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.Services;
using G2AspNet.Utilities;

namespace G2AspNet.Controllers;

public class AcademyController(ApplicationDbContext context, ImageStorage images) : Controller
{
    private readonly ImageStorage images = images;
    public async Task<IActionResult> Index(string? search, string? city)
    {
        var query = context.Academies.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            // EF Core no traduce Contains con StringComparison a SQL (daba error 500). Pasando ambos
            // textos a minúsculas se traduce y la búsqueda sigue ignorando mayúsculas y minúsculas.
            query = query.Where(a => a.Name.ToLower().Contains(search.ToLower()));
        }

        if (city != null) query = query.Where(a => a.City == city);

        ViewBag.Search = search;
        ViewBag.City = city;

        var academies = await query.OrderBy(a => a.Name).ToListAsync();
        ViewBag.AcademiesByCity = academies.GroupBy(a => a.City).OrderBy(g => g.Key).ToList();
        return View(academies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var academy = await context.Academies.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        
        if (academy == null)
        {
            return NotFound();
        }

        // Se cargan las relaciones por separado para no filtrar cursos ajenos por el centro.
        var courses = context.Courses.AsNoTracking().Where(course => course.AcademyId == id);
        var classrooms = context.Classrooms.AsNoTracking().Where(classroom => classroom.AcademyId == id);
        if (User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Gestor))
        {
            academy.Courses = await courses.ToListAsync();
            academy.Classrooms = await classrooms.ToListAsync();
        }
        else if (User.IsInRole(RoleNames.Teacher))
        {
            var userId = User.GetRequiredUserId();
            academy.Courses = await courses.Where(course => course.TeacherId == userId).ToListAsync();
            academy.Classrooms = await classrooms.ToListAsync();
        }
        else
        {
            // Se conserva el catálogo previo para los demás perfiles; las aulas requieren una sesión.
            academy.Courses = await courses.ToListAsync();
            if (User.Identity?.IsAuthenticated == true)
            {
                academy.Classrooms = await classrooms.ToListAsync();
            }
        }
        return View(academy);
    }

    // ========================================================================================
    // EJEMPLO COMPLETO (issues #17 y #18): Create, Edit, Save y Delete de Academy.
    // Es el modelo para copiar en el resto de controladores. Los pasos son siempre los mismos:
    //   1) Create y Edit (GET) solo MUESTRAN el formulario (Views/Academy/Form.cshtml).
    //   2) Save (POST) recibe el formulario, lo valida y lo guarda (crea o actualiza).
    //   3) Delete (POST) borra, pero antes comprueba que no haya datos que dependan de la fila.
    // ========================================================================================

    // GET /Academy/Create: muestra el formulario vacío.
    // Crear y editar usan la MISMA vista (Form): lo único que cambia es el modelo que le pasamos.
    
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor)]
    public IActionResult Create()
    {
        var academy = new Academy();
        var tempImage = TempData["AcademyImageFileName"] as string;
        if (!string.IsNullOrWhiteSpace(tempImage))
        {
            academy.ImageFileName = tempImage;
        }
        return View("Form", academy);
    }

    // GET /Academy/Edit/5: muestra el mismo formulario, pero relleno con los datos del centro.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor)]
    public async Task<IActionResult> Edit(int id)
    {
        var academy = await context.Academies.FindAsync(id);

        // Si el Id no existe, devolvemos 404 en lugar de romper la página.
        if (academy == null)
        {
            return NotFound();
        }

        return View("Form", academy);
    }

    // POST /Academy/Save: recibe el formulario. Sirve para crear (Id == 0) y para editar (Id != 0).
    // [ValidateAntiForgeryToken] comprueba el token oculto que el formulario añade solo (evita envíos falsificados).
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Academy academy, IFormFile? image, bool removeImage)
    {
        // Si se subió una imagen nueva, guardarla inmediatamente para no perderla si hay error de validación
        if (image != null)
        {
            var upload = images.Save(image, ImageFolder.Academies);
            if (!upload.Succeeded)
            {
                ModelState.AddModelError(string.Empty, upload.Error!);
                TempData["AcademyImageFileName"] = upload.FileName;
                academy.ImageFileName = upload.FileName;
                return View("Form", academy);
            }
            academy.ImageFileName = upload.FileName;
            TempData["AcademyImageFileName"] = upload.FileName;
        }
        // Si no subió nada nueva pero hay una imagen guardada en TempData de un intento previo fallido, recuperarla
        else if (string.IsNullOrWhiteSpace(academy.ImageFileName))
        {
            var tempImage = TempData["AcademyImageFileName"] as string;
            if (!string.IsNullOrWhiteSpace(tempImage))
            {
                academy.ImageFileName = tempImage;
            }
            else if (academy.Id > 0)
            {
                // En edición, recuperar la imagen actual de la base de datos
                var existingImage = context.Academies.AsNoTracking().Where(a => a.Id == academy.Id).Select(a => a.ImageFileName).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(existingImage))
                {
                    academy.ImageFileName = existingImage;
                }
            }
        }

        if (!ModelState.IsValid)
        {
            return View("Form", academy);
        }

        if (academy.Id == 0)
        {
            // Guardar imagen si se subió, o asignar placeholder aleatorio fijo solo si no hay imagen ya
            if (image != null)
            {
                var upload = images.Save(image, ImageFolder.Academies);
                if (!upload.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, upload.Error!);
                    return View("Form", academy);
                }
                academy.ImageFileName = upload.FileName;
            }
            else if (string.IsNullOrWhiteSpace(academy.ImageFileName))
            {
                academy.ImageFileName = $"placeholder{new Random().Next(1, 4)}.jpg";
            }

            context.Academies.Add(academy);
        }
        else
        {
            // Buscamos la fila real y copiamos los campos del formulario.
            var existing = await context.Academies.FindAsync(academy.Id);

            if (existing == null)
            {
                return NotFound();
            }

            existing.Name = academy.Name;
            existing.Description = academy.Description;
            existing.Address = academy.Address;
            existing.City = academy.City;
            existing.Phone = academy.Phone;

            // Guardar imagen si se subió, o quitarla, o mantener la actual
            if (image != null)
            {
                var upload = images.Save(image, ImageFolder.Academies);
                if (!upload.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, upload.Error!);
                    return View("Form", academy);
                }
                existing.ImageFileName = upload.FileName;
            }
            else if (removeImage)
            {
                existing.ImageFileName = null;
            }
            else
            {
                existing.ImageFileName = context.Academies.AsNoTracking().Where(a => a.Id == academy.Id).Select(a => a.ImageFileName).FirstOrDefault();
            }

            context.Academies.Update(existing);
        }

        await context.SaveChangesAsync();

        // Limpiar TempData de la imagen si se guardó correctamente
        TempData.Remove("AcademyImageFileName");

        // Borrar imagen antigua si se reemplazó con una nueva en edición
        if (academy.Id > 0 && image != null)
        {
            var oldImage = context.Academies.AsNoTracking().Where(a => a.Id == academy.Id).Select(a => a.ImageFileName).FirstOrDefault();
            if (oldImage != null && oldImage != academy.ImageFileName)
            {
                images.Delete(oldImage, ImageFolder.Academies);
            }
        }

        // TempData sobrevive a UNA redirección: _Layout.cshtml lo enseña como mensaje verde en la lista.
        TempData["Message"] = "Centro guardado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // POST /Academy/Delete/5: borra el centro, salvo que tenga aulas o cursos.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Gestor)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var academy = await context.Academies.FindAsync(id);

        if (academy == null)
        {
            return NotFound();
        }

        // Courses y Classrooms apuntan a Academy con OnDelete(Restrict): la base de datos NO deja borrar
        // un centro que tenga cursos o aulas y, si lo intentáramos, saldría un error 500.
        // Por eso lo comprobamos ANTES con AnyAsync y, si no se puede borrar, avisamos con un mensaje rojo.
        var hasCourses = await context.Courses.AnyAsync(c => c.AcademyId == id);
        var hasClassrooms = await context.Classrooms.AnyAsync(c => c.AcademyId == id);

        if (hasCourses || hasClassrooms)
        {
            TempData["Error"] = $"No se puede eliminar «{academy.Name}» porque todavía tiene cursos o aulas. "
                + "Mueve o borra primero sus cursos y aulas.";
            return RedirectToAction(nameof(Index));
        }

        context.Academies.Remove(academy);
        await context.SaveChangesAsync();

        // Borrar imagen de disco si existía
        if (!string.IsNullOrWhiteSpace(academy.ImageFileName))
        {
            images.Delete(academy.ImageFileName, ImageFolder.Academies);
        }

        TempData["Message"] = $"Centro «{academy.Name}» eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
