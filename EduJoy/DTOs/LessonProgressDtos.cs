using System.ComponentModel.DataAnnotations;

namespace EduJoy.DTOs;

// DTO для отметки урока как пройденного
public class CompleteLessonDto
{
    [Required(ErrorMessage = "LessonId обязателен")]
    public int LessonId { get; set; }
}

// DTO для ответа после отметки урока
public class CompleteLessonResponseDto
{
    public int LessonId { get; set; }
    public bool Completed { get; set; }
    public string Message { get; set; } = string.Empty;
}

// DTO для пройденного урока (минимальная информация)
public class CompletedLessonDto
{
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
}

// DTO для прогресса ученика (для Teacher)
public class StudentProgressDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public List<CompletedLessonDto> CompletedLessons { get; set; } = new List<CompletedLessonDto>();
}

// DTO для прогресса всей группы (для Teacher)
public class GroupProgressDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<StudentProgressDto> Students { get; set; } = new List<StudentProgressDto>();
}