using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using EduJoy.Models;
using EduJoy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/student")]
[Authorize(Roles = "Student")]
public class StudentDashboardController(
    ApplicationDbContext context,
    IGamificationService gamificationService,
    ILogger<StudentDashboardController> logger)
    : ControllerBase
{
    /// <summary>
    /// Получение данных для главной страницы ученика
    /// </summary>
    /// <returns>Информация об ученике, группе и уроках</returns>
    [HttpGet("dashboard")]
    public async Task<ActionResult<StudentDashboardDto>> GetDashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var student = await context.Students
            .Include(s => s.User)
            .Include(s => s.Group)
            .Include(s => s.Teacher)
                .ThenInclude(t => t!.User)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound(new { message = "Профиль ученика не найден" });
        }

        var dashboard = new StudentDashboardDto
        {
            StudentId = student.Id,
            StudentName = student.FullName,
            Nickname = student.Nickname,
            Lessons = new List<object>() // Пока пустой массив
        };

        // Добавляем информацию о группе, если ученик привязан к группе
        if (student.Group != null && student.Teacher != null)
        {
            dashboard.Group = new StudentGroupInfoDto
            {
                GroupId = student.Group.Id,
                GroupName = student.Group.Name,
                TeacherName = student.Teacher.FullName
            };
        }

        logger.LogInformation(
            "Student {StudentId} ({Nickname}) accessed dashboard. Group: {GroupName}",
            student.Id, student.Nickname, student.Group?.Name ?? "None");

        return Ok(dashboard);
    }

    /// <summary>
    /// Получение списка уроков ученика
    /// </summary>
    /// <returns>Список уроков группы ученика</returns>
    [HttpGet("lessons")]
    public async Task<ActionResult<StudentLessonsDto>> GetLessons()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var student = await context.Students
            .Include(s => s.Group)
            .ThenInclude(g => g!.Lessons)
            .Include(s => s.CompletedLessons)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound(new { message = "Профиль ученика не найден" });
        }

        if (student.Group == null)
        {
            return Ok(new StudentLessonsDto
            {
                StudentId = student.Id,
                GroupId = 0,
                GroupName = string.Empty,
                Lessons = new List<StudentLessonDto>()
            });
        }

        // Получаем ID завершенных уроков
        var completedLessonIds = student.CompletedLessons.Select(cl => cl.LessonId).ToHashSet();

        var lessons = student.Group.Lessons
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new StudentLessonDto
            {
                LessonId = l.Id,
                Title = l.Title,
                Description = l.Description,
                Type = l.Type,
                IsCompleted = completedLessonIds.Contains(l.Id)
            })
            .ToList();

        logger.LogInformation(
            "Student {StudentId} retrieved {LessonCount} lessons from group {GroupId}",
            student.Id, lessons.Count, student.Group.Id);

        return Ok(new StudentLessonsDto
        {
            StudentId = student.Id,
            GroupId = student.Group.Id,
            GroupName = student.Group.Name,
            Lessons = lessons
        });
    }

    /// <summary>
    /// Отметить урок как пройденный
    /// </summary>
    [HttpPost("lessons/{lessonId}/complete")]
    public async Task<ActionResult<CompleteLessonResponseDto>> CompleteLesson(int lessonId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var student = await context.Students
            .Include(s => s.Group)
            .Include(s => s.CompletedLessons)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound(new { message = "Профиль ученика не найден" });
        }

        if (student.GroupId == null)
        {
            return BadRequest(new { message = "Вы не привязаны к группе" });
        }

        // Проверяем, что урок принадлежит группе ученика
        var lesson = await context.Lessons
            .FirstOrDefaultAsync(l => l.Id == lessonId && l.GroupId == student.GroupId);

        if (lesson == null)
        {
            return NotFound(new { message = "Урок не найден или не принадлежит вашей группе" });
        }

        // Проверяем, не был ли урок уже пройден
        var existingCompletion = student.CompletedLessons
            .FirstOrDefault(lc => lc.LessonId == lessonId);

        if (existingCompletion != null)
        {
            return Ok(new CompleteLessonWithGamificationResponseDto
            {
                LessonId = lessonId,
                Completed = true,
                EarnedPoints = 0,
                TotalPoints = student.TotalPoints,
                NewLevel = student.CurrentLevel,
                NewBadge = null,
                Message = "Lesson was already marked as completed"
            });
        }

        // Отмечаем урок как пройденный
        var completion = new Models.LessonCompletion
        {
            StudentId = student.Id,
            LessonId = lessonId,
            CompletedAt = DateTime.UtcNow
        };

        context.LessonCompletions.Add(completion);
        await context.SaveChangesAsync();

        // Начисляем баллы и проверяем бейджи
        var (earnedPoints, totalPoints, newLevel, newBadge) = 
            await gamificationService.AwardPointsForLessonAsync(student);

        logger.LogInformation(
            "Student {StudentId} ({Nickname}) marked lesson {LessonId} as completed. " +
            "Earned {Points} points, Total: {TotalPoints}, Level: {Level}, Badge: {Badge}",
            student.Id, student.Nickname, lessonId, earnedPoints, totalPoints, newLevel, newBadge ?? "None");

        return Ok(new CompleteLessonWithGamificationResponseDto
        {
            LessonId = lessonId,
            Completed = true,
            EarnedPoints = earnedPoints,
            TotalPoints = totalPoints,
            NewLevel = newLevel,
            NewBadge = newBadge,
            Message = "Lesson marked as completed"
        });
    }

    /// <summary>
    /// Получение профиля ученика с геймификацией
    /// </summary>
    [HttpGet("profile")]
    public async Task<ActionResult<StudentProfileDto>> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var student = await context.Students
            .Include(s => s.Badges)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound(new { message = "Профиль ученика не найден" });
        }

        var badges = student.Badges
            .OrderBy(b => b.EarnedAt)
            .Select(b => b.BadgeName)
            .ToList();

        logger.LogInformation(
            "Student {StudentId} retrieved profile. Level: {Level}, Points: {Points}, Badges: {BadgesCount}",
            student.Id, student.CurrentLevel, student.TotalPoints, badges.Count);

        return Ok(new StudentProfileDto
        {
            StudentId = student.Id,
            Nickname = student.Nickname,
            CurrentLevel = student.CurrentLevel,
            TotalPoints = student.TotalPoints,
            Badges = badges
        });
    }
}
