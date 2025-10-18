namespace EduJoy.Models;

public class Student
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public int GroupId { get; set; }
    public int TeacherId { get; set; }
    public int ParentId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? ClassOrAge { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Геймификация
    public int TotalPoints { get; set; } = 0;
    public int CurrentLevel { get; set; } = 1;
    
    // Navigation properties
    public ApplicationUser? User { get; set; }
    public Group? Group { get; set; }
    public Teacher? Teacher { get; set; }
    public Parent? Parent { get; set; }
    public ICollection<LessonCompletion> CompletedLessons { get; set; } = new List<LessonCompletion>();
    public ICollection<Badge> Badges { get; set; } = new List<Badge>();
}
