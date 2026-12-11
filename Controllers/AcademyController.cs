using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.Services;

namespace G2AspNet.Controllers;

public class AcademyController(ApplicationDbContext context, ImageStorage images) : Controller
{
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
        return View(academies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var academy = await context.Academies
        .Include(a => a.Courses)
        .Include(a => a.Classrooms)
        .FirstOrDefaultAsync(a => a.Id == id);
        
        if (academy == null)
        {
            return NotFound();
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
        return View("Form", new Academy());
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
    public async Task<IActionResult> Save(Academy academy)
    {
        Academy? existing = null;
        if (academy.Id != 0)
        {
            existing = await context.Academies.FindAsync(academy.Id);
            if (existing == null)
            {
                return NotFound();
            }

            academy.PortraitFileName = existing.PortraitFileName;
        }

        // ModelState.IsValid es false si algún campo incumple los atributos del modelo ([Required], [StringLength]...).
        // En ese caso volvemos al formulario con los datos escritos y los mensajes de error junto a cada campo.
        if (!ModelState.IsValid)
        {
            return View("Form", academy);
        }

        string? newPortraitFileName = null;
        if (academy.Portrait is not null)
        {
            var upload = images.Save(academy.Portrait, ImageFolder.Academies);
            if (!upload.Succeeded)
            {
                ModelState.AddModelError(string.Empty, upload.Error!);
                return View("Form", academy);
            }

            newPortraitFileName = upload.FileName!;
            academy.PortraitFileName = newPortraitFileName;
        }

        var oldPortraitFileName = existing?.PortraitFileName;
        if (existing == null)
        {
            context.Academies.Add(academy);
        }
        else
        {
            existing.Name = academy.Name;
            existing.Description = academy.Description;
            existing.Address = academy.Address;
            existing.City = academy.City;
            existing.Phone = academy.Phone;
            existing.PortraitFileName = academy.PortraitFileName;
        }

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (newPortraitFileName is not null)
            {
                images.Delete(newPortraitFileName, ImageFolder.Academies);
            }

            throw;
        }

        if (newPortraitFileName is not null && oldPortraitFileName is not null)
        {
            images.Delete(oldPortraitFileName, ImageFolder.Academies);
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
        images.Delete(academy.PortraitFileName, ImageFolder.Academies);

        TempData["Message"] = $"Centro «{academy.Name}» eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
