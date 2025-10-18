namespace EduJoy.Models;

/// <summary>
/// Модель для отслеживания выполнения уроков учениками
/// </summary>
public class LessonCompletion
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public int LessonId { get; set; }

    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Student? Student { get; set; }
    public Lesson? Lesson { get; set; }
}