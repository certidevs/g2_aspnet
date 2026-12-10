using System.ComponentModel.DataAnnotations;

namespace G2AspNet.ViewModels.Students;

/// <summary>Datos mínimos del alumno que puede gestionar su docente.</summary>
public sealed class StudentNameViewModel
{
    /// <summary>Identificador utilizado para comprobar la matrícula en el servidor.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Único dato personal editable desde la gestión docente.</summary>
    [Required(ErrorMessage = "Escribe el nombre del alumno.")]
    [StringLength(100)]
    [Display(Name = "Nombre del alumno")]
    public string DisplayName { get; set; } = string.Empty;
}
