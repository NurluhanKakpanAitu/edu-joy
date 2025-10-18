namespace EduJoy.Models;

public class Lesson
{
    public int Id { get; set; }
    public int GroupId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "theory", "practice", etc.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Group? Group { get; set; }
    public ICollection<LessonCompletion> Completions { get; set; } = new List<LessonCompletion>();
}
