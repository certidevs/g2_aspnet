using G2AspNet.Models;

namespace G2AspNet.ViewModels.Home;

/// <summary>Datos que necesita el alumno en su panel de inicio rápido.</summary>
public class StudentHomeViewModel
{
    public string NombreUsuario { get; set; } = "alumno";
    public List<Lesson> ProximasLecciones { get; set; } = new();
    public List<Course> CursosActivos { get; set; } = new();
    public List<Course> CursosDisponibles { get; set; } = new();
    public bool TieneMatriculas { get; set; }
}
