using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using G2AspNet.Data;
using G2AspNet.Models;
using G2AspNet.Utilities;

namespace G2AspNet.Controllers;

public class QuestionsController : Controller
{
    private readonly ApplicationDbContext context;

    public QuestionsController(ApplicationDbContext context)
    {
        this.context = context;
    }

    /// <summary>Autoriza la gestión según el docente del curso real del examen.</summary>
    private bool CanManageExam(Exam? exam)
    {
        return exam != null && (User.IsInRole(RoleNames.Admin)
            || ExamRules.EsDocenteDelCurso(context, exam.CourseId, User.GetRequiredUserId()));
    }

    // Formulario para crear una pregunta dentro de un examen.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpGet]
    public IActionResult Create(int examId)
    {
        var exam = context.Exams.Find(examId);
        if (exam == null)
        {
            return NotFound();
        }

        if (!CanManageExam(exam))
        {
            return Forbid();
        }

        var question = new Question { ExamId = examId };
        return View("Form", question);
    }

    // Formulario para editar una pregunta existente.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var question = context.Questions.Include(q => q.Exam).FirstOrDefault(q => q.Id == id);
        if (question == null)
        {
            return NotFound();
        }

        if (!CanManageExam(question.Exam))
        {
            return Forbid();
        }

        return View("Form", question);
    }

    // Guarda una pregunta (crea o actualiza según Id).
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult Save(Question question)
    {
        var exam = context.Exams.Find(question.ExamId);
        // El examen de destino se comprueba también en las altas, antes de validar el formulario.
        if (exam != null && !CanManageExam(exam)) return Forbid();
        var original = question.Id == 0 ? null : context.Questions
            .Include(q => q.Exam).FirstOrDefault(q => q.Id == question.Id);
        if (question.Id != 0)
        {
            if (original == null) return NotFound();
            if (!CanManageExam(original.Exam) || original.ExamId != question.ExamId) return Forbid();
        }
        if (exam == null)
        {
            ModelState.AddModelError(nameof(Question.ExamId), "El examen no existe.");
        }

        if (!ModelState.IsValid)
        {
            return View("Form", question);
        }

        if (question.Id == 0)
        {
            context.Questions.Add(question);
        }
        else
        {
            var existing = original;
            if (existing == null)
            {
                return NotFound();
            }

            if (!CanManageExam(existing.Exam))
            {
                return Forbid();
            }

            existing.Text = question.Text;
            existing.Option1 = question.Option1;
            existing.Option2 = question.Option2;
            existing.Option3 = question.Option3;
            existing.Option4 = question.Option4;
            existing.CorrectOption = question.CorrectOption;
        }

        context.SaveChanges();

        TempData["Message"] = "Pregunta guardada correctamente.";
        return RedirectToAction("Details", "Exams", new { id = question.ExamId });
    }

    // Guarda una pregunta editada desde el formulario inline en la vista Details del examen.
    // Actualiza la pregunta en la base de datos y redirige de vuelta al detalle del examen.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult SaveQuestion(Question question)
    {
        var exam = context.Exams.Find(question.ExamId);
        if (exam != null && !CanManageExam(exam)) return Forbid();
        var original = context.Questions.Include(q => q.Exam).FirstOrDefault(q => q.Id == question.Id);
        if (original == null) return NotFound();
        // La edición de texto no permite trasladar una pregunta a otro examen mediante el POST.
        if (!CanManageExam(original.Exam) || original.ExamId != question.ExamId) return Forbid();
        if (exam == null)
        {
            ModelState.AddModelError(nameof(Question.ExamId), "El examen no existe.");
        }

        if (!ModelState.IsValid)
        {
            return RedirectToAction("Details", "Exams", new { id = question.ExamId });
        }

        var existing = original;
        if (existing == null)
        {
            return NotFound();
        }

        if (!CanManageExam(existing.Exam))
        {
            return Forbid();
        }

        existing.Text = question.Text;
        existing.Option1 = question.Option1;
        existing.Option2 = question.Option2;
        existing.Option3 = question.Option3;
        existing.Option4 = question.Option4;
        existing.CorrectOption = question.CorrectOption;

        context.SaveChanges();

        TempData["Message"] = "Pregunta actualizada correctamente.";
        return RedirectToAction("Details", "Exams", new { id = question.ExamId });
    }

    // Elimina una pregunta de un examen.
    [Authorize(Roles = RoleNames.Admin + "," + RoleNames.Teacher)]
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var question = context.Questions.Include(q => q.Exam).FirstOrDefault(q => q.Id == id);
        if (question == null)
        {
            return NotFound();
        }

        var examId = question.ExamId;
        if (!CanManageExam(question.Exam))
        {
            return Forbid();
        }

        context.Questions.Remove(question);
        context.SaveChanges();

        TempData["Message"] = "Pregunta eliminada correctamente.";
        return RedirectToAction("Details", "Exams", new { id = examId });
    }
}
