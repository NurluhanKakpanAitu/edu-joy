using EduJoy.Models;

namespace EduJoy.Services;

public interface IAIService
{
    /// <summary>
    /// Генерирует упрощенное объяснение темы урока для ученика
    /// </summary>
    Task<string> ExplainLessonAsync(Lesson lesson);

    /// <summary>
    /// Отвечает на вопрос ученика в контексте урока
    /// </summary>
    Task<string> AskQuestionAsync(Lesson lesson, string question);
}