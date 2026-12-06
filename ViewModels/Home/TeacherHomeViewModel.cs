using G2AspNet.Models;

namespace G2AspNet.ViewModels.Home;

/// <summary>Datos que necesita el profesor en su panel de inicio rápido.</summary>
public class TeacherHomeViewModel
{
    public string NombreUsuario { get; set; } = "profesor";
    public int TotalCursos { get; set; }
    public int TotalAlumnos { get; set; }
    public int TotalExamenesPendientes { get; set; }
    public List<Lesson> ProximasLecciones { get; set; } = new();
    public List<Exam> ExamenesPendientes { get; set; } = new();
}
