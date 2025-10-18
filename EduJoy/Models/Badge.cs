namespace EduJoy.Models;

/// <summary>
/// Бейдж (достижение) ученика
/// </summary>
public class Badge
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string BadgeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime EarnedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Student? Student { get; set; }
}
