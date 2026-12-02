namespace G2AspNet.ViewModels.Lessons;

public class LessonDayViewModel
{
    public DateTime Date { get; set; }
    public string DateLabel { get; set; } = string.Empty;
    public List<G2AspNet.Models.Lesson> Lessons { get; set; } = new();
}
