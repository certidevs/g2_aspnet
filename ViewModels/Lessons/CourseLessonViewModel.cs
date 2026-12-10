namespace G2AspNet.ViewModels.Lessons;

public class CourseLessonViewModel
{
    public G2AspNet.Models.Course Course { get; set; } = null!;
    public List<LessonDayViewModel> Days { get; set; } = new();
}
