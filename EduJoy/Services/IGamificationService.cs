using EduJoy.Models;

namespace EduJoy.Services;

public interface IGamificationService
{
    /// <summary>
    /// Начисляет баллы ученику за выполнение урока
    /// </summary>
    Task<(int earnedPoints, int totalPoints, int newLevel, string? newBadge)> AwardPointsForLessonAsync(Student student);

    /// <summary>
    /// Проверяет и выдает бейджи при необходимости
    /// </summary>
    Task<string?> CheckAndAwardBadgesAsync(Student student);
}
