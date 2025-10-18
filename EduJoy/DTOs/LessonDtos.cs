using System.ComponentModel.DataAnnotations;

namespace EduJoy.DTOs;

// DTO для создания урока (Teacher)
public class CreateLessonDto
{
    [Required(ErrorMessage = "GroupId обязателен")]
    public int GroupId { get; set; }

    [Required(ErrorMessage = "Название урока обязательно")]
    [MaxLength(200, ErrorMessage = "Название урока не должно превышать 200 символов")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тип урока обязателен")]
    [RegularExpression("^(theory|practice|test|homework)$",
        ErrorMessage = "Тип урока должен быть: theory, practice, test или homework")]
    public string Type { get; set; } = string.Empty;
}

// DTO для ответа при создании урока
public class CreateLessonResponseDto
{
    public int LessonId { get; set; }
    public string Message { get; set; } = string.Empty;
}

// DTO для урока (общий)
public class LessonDto
{
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// DTO для урока с информацией о выполнении (для Student)
public class StudentLessonDto
{
    public int LessonId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}

// DTO для списка уроков группы (Teacher)
public class TeacherGroupLessonsDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<LessonDto> Lessons { get; set; } = new List<LessonDto>();
}

// DTO для списка уроков ученика (Student)
public class StudentLessonsDto
{
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<StudentLessonDto> Lessons { get; set; } = new List<StudentLessonDto>();
}

// DTO для списка уроков ребенка (Parent)
public class ParentChildLessonsDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public List<LessonDto> Lessons { get; set; } = new List<LessonDto>();
}