using EduJoy.Data;
using EduJoy.Models;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Services;

public class GamificationService(
    ApplicationDbContext context,
    ILogger<GamificationService> logger) : IGamificationService
{
    private const int PointsPerLesson = 10;
    private const int PointsPerLevel = 100;

    /// <summary>
    /// Начисляет баллы ученику за выполнение урока
    /// </summary>
    public async Task<(int earnedPoints, int totalPoints, int newLevel, string? newBadge)> AwardPointsForLessonAsync(Student student)
    {
        // Начисляем баллы
        int earnedPoints = PointsPerLesson;
        student.TotalPoints += earnedPoints;

        // Вычисляем новый уровень
        int newLevel = (student.TotalPoints / PointsPerLevel) + 1;
        int oldLevel = student.CurrentLevel;
        student.CurrentLevel = newLevel;

        await context.SaveChangesAsync();

        logger.LogInformation(
            "Ученику {StudentId} начислено {Points} баллов. Всего: {TotalPoints}, Уровень: {Level}",
            student.Id, earnedPoints, student.TotalPoints, newLevel);

        // Проверяем бейджи
        string? newBadge = await CheckAndAwardBadgesAsync(student);

        return (earnedPoints, student.TotalPoints, newLevel, newBadge);
    }

    /// <summary>
    /// Проверяет и выдает бейджи при необходимости
    /// </summary>
    public async Task<string?> CheckAndAwardBadgesAsync(Student student)
    {
        // Загружаем существующие бейджи ученика
        var existingBadges = await context.Badges
            .Where(b => b.StudentId == student.Id)
            .Select(b => b.BadgeName)
            .ToListAsync();

        // Загружаем количество завершенных уроков
        var completedLessonsCount = await context.LessonCompletions
            .CountAsync(lc => lc.StudentId == student.Id);

        string? newBadge = null;

        // Проверяем условия для бейджей
        var badgesToAward = new List<(string name, string description, bool condition)>
        {
            ("Первый шаг", "Завершен первый урок", completedLessonsCount == 1),
            ("Усердный ученик", "Завершено 5 уроков", completedLessonsCount == 5),
            ("Настойчивый", "Завершено 10 уроков", completedLessonsCount == 10),
            ("Мастер", "Достигнут 1 уровень (100 баллов)", student.TotalPoints >= 100 && student.CurrentLevel >= 2),
            ("Эксперт", "Завершено 20 уроков", completedLessonsCount == 20),
            ("Чемпион", "Достигнут 5 уровень", student.CurrentLevel >= 5)
        };

        // Выдаем первый подходящий новый бейдж
        foreach (var (name, description, condition) in badgesToAward)
        {
            if (condition && !existingBadges.Contains(name))
            {
                var badge = new Badge
                {
                    StudentId = student.Id,
                    BadgeName = name,
                    Description = description,
                    EarnedAt = DateTime.UtcNow
                };

                context.Badges.Add(badge);
                await context.SaveChangesAsync();

                newBadge = name;

                logger.LogInformation(
                    "Ученик {StudentId} получил новый бейдж: {BadgeName}",
                    student.Id, name);

                break; // Выдаем только один бейдж за раз
            }
        }

        return newBadge;
    }
}
