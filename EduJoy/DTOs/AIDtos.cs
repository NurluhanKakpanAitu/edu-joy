using System.ComponentModel.DataAnnotations;

namespace EduJoy.DTOs;

// DTO для запроса объяснения темы урока
public class ExplainLessonRequestDto
{
    [Required(ErrorMessage = "LessonId обязателен")]
    public int LessonId { get; set; }
}

// DTO для ответа с объяснением
public class ExplainLessonResponseDto
{
    public int LessonId { get; set; }
    public string Explanation { get; set; } = string.Empty;
}

// DTO для запроса в AI чат
public class AskQuestionRequestDto
{
    [Required(ErrorMessage = "LessonId обязателен")]
    public int LessonId { get; set; }

    [Required(ErrorMessage = "Вопрос обязателен")]
    [MinLength(3, ErrorMessage = "Вопрос должен содержать минимум 3 символа")]
    [MaxLength(500, ErrorMessage = "Вопрос не должен превышать 500 символов")]
    public string Question { get; set; } = string.Empty;
}

// DTO для ответа от AI чата
public class AskQuestionResponseDto
{
    public int LessonId { get; set; }
    public string Answer { get; set; } = string.Empty;
}