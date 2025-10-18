namespace EduJoy.DTOs;

/// <summary>
/// DTO для обновленного ответа при завершении урока (с геймификацией)
/// </summary>
public class CompleteLessonWithGamificationResponseDto
{
    public int LessonId { get; set; }
    public bool Completed { get; set; }
    public int EarnedPoints { get; set; }
    public int TotalPoints { get; set; }
    public int NewLevel { get; set; }
    public string? NewBadge { get; set; }
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// DTO для профиля ученика с геймификацией
/// </summary>
public class StudentProfileDto
{
    public int StudentId { get; set; }
    public string Nickname { get; set; } = string.Empty;
    public int CurrentLevel { get; set; }
    public int TotalPoints { get; set; }
    public List<string> Badges { get; set; } = new List<string>();
}

/// <summary>
/// DTO для профиля ребенка (для родителя)
/// </summary>
public class ChildProfileDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int CurrentLevel { get; set; }
    public int TotalPoints { get; set; }
    public List<string> Badges { get; set; } = new List<string>();
}

/// <summary>
/// DTO для геймификации ученика (для учителя)
/// </summary>
public class StudentGamificationDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Level { get; set; }
    public int Points { get; set; }
    public int BadgesCount { get; set; }
}

/// <summary>
/// DTO для геймификации группы (для учителя)
/// </summary>
public class GroupGamificationDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<StudentGamificationDto> Students { get; set; } = new List<StudentGamificationDto>();
}
