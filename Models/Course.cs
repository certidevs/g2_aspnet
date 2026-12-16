using System.ComponentModel.DataAnnotations;

namespace G2AspNet.Models;

public class Course : IValidatableObject
{
    public int Id { get; set; }
    /// <summary>
    /// Nombre del curso.
    /// </summary>
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre del curso es obligatorio")]
    [StringLength(40, ErrorMessage = "El nombre del curso no puede ser mayor a 40 caracteres")]
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Descripción del curso.
    /// </summary>
    [Display(Name = "Descripción")]
    [StringLength(500, ErrorMessage = "La descripción no puede ser mayor a 500 caracteres")]
    public string? Description { get; set; }
    /// <summary>
    /// Nivel del curso.
    /// </summary>
    [Display(Name = "Nivel")]
    public CourseLevel Level { get; set; }
    /// <summary>
    /// Precio del curso.
    /// </summary>
    [Display(Name = "Precio")]
    [Range(0, 10000, ErrorMessage = "El precio debe estar entre {1} y {2} euros")]
    public decimal Price { get; set; }
    /// <summary>
    /// Fecha de inicio del curso.
    /// </summary>
    [Display(Name = "Fecha de inicio")]
    public DateOnly StartDate { get; set; }
    /// <summary>
    /// Fecha de finalización del curso.
    /// </summary>
    [Display(Name = "Fecha de finalización")]
    public DateOnly EndDate { get; set; }
    [Display(Name = "Plazas máximas")]
    [Range(1, 200, ErrorMessage = "Las plazas máximas deben estar entre {1} y {2}")]
    /// <summary>
    /// Plazas máximas del curso.
    /// </summary>
    public int MaxStudents { get; set; }
    /// <summary>
    /// Estado actual del curso.
    /// </summary>
    [Display(Name = "Estado")]
    public CourseStatus Status { get; set; }
    /// <summary>
    /// Id de la academia a la que pertenece el curso.
    /// </summary>
    public int AcademyId { get; set; }
    /// <summary>
    /// Academia a la que pertenece el curso.
    /// </summary>
    public Academy? Academy { get; set; }

    // El profesor es opcional (string?): un curso en borrador puede no tener profesor asignado todavía.
    /// <summary>
    /// Id del profesor asignado al curso.
    /// </summary>
    public string? TeacherId { get; set; }
    /// <summary>
    /// Profesor asignado al curso.
    /// </summary>
    public ApplicationUser? Teacher { get; set; }

    /// <summary>
    /// Lista de lecciones del curso.
    /// </summary>
    public List<Lesson> Lessons { get; set; } = new();
    /// <summary>
    /// Lista de inscripciones al curso.
    /// </summary>
    public List<Enrollment> Enrollments { get; set; } = new();

    public string? ImageFileName { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
        {
            yield return new ValidationResult("La fecha de finalización no puede ser anterior a la de inicio.", [nameof(EndDate)]);
        }
    }
}
