using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/teacher/groups/{groupId}")]
[Authorize(Roles = "Teacher")]
public class GroupProgressController(
    ApplicationDbContext context,
    ILogger<GroupProgressController> logger)
    : ControllerBase
{
    /// <summary>
    /// Получение прогресса всех учеников в группе
    /// </summary>
    [HttpGet("progress")]
    public async Task<ActionResult<GroupProgressDto>> GetGroupProgress(int groupId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var teacher = await context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
        if (teacher == null)
        {
            return NotFound(new { message = "Профиль преподавателя не найден" });
        }

        // Проверяем, что группа принадлежит преподавателю
        var group = await context.Groups
            .Include(g => g.Students)
                .ThenInclude(s => s.CompletedLessons)
                    .ThenInclude(cl => cl.Lesson)
            .FirstOrDefaultAsync(g => g.Id == groupId && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена или не принадлежит вам" });
        }

        // Формируем прогресс для каждого ученика
        var studentsProgress = group.Students
            .OrderBy(s => s.FullName)
            .Select(s => new StudentProgressDto
            {
                StudentId = s.Id,
                StudentName = s.FullName,
                CompletedLessons = s.CompletedLessons
                    .Where(cl => cl.Lesson != null)
                    .OrderBy(cl => cl.CompletedAt)
                    .Select(cl => new CompletedLessonDto
                    {
                        LessonId = cl.LessonId,
                        Title = cl.Lesson!.Title
                    })
                    .ToList()
            })
            .ToList();

        logger.LogInformation(
            "Teacher {TeacherId} retrieved progress for group {GroupId} with {StudentCount} students",
            teacher.Id, groupId, studentsProgress.Count);

        return Ok(new GroupProgressDto
        {
            GroupId = group.Id,
            GroupName = group.Name,
            Students = studentsProgress
        });
    }

    /// <summary>
    /// Получение геймификации всех учеников в группе
    /// </summary>
    [HttpGet("gamification")]
    public async Task<ActionResult<GroupGamificationDto>> GetGroupGamification(int groupId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var teacher = await context.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
        if (teacher == null)
        {
            return NotFound(new { message = "Профиль преподавателя не найден" });
        }

        // Проверяем, что группа принадлежит преподавателю
        var group = await context.Groups
            .Include(g => g.Students)
                .ThenInclude(s => s.Badges)
            .FirstOrDefaultAsync(g => g.Id == groupId && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена или не принадлежит вам" });
        }

        // Формируем геймификацию для каждого ученика
        var studentsGamification = group.Students
            .OrderByDescending(s => s.TotalPoints)
            .Select(s => new StudentGamificationDto
            {
                StudentId = s.Id,
                StudentName = s.FullName,
                Level = s.CurrentLevel,
                Points = s.TotalPoints,
                BadgesCount = s.Badges.Count
            })
            .ToList();

        logger.LogInformation(
            "Teacher {TeacherId} retrieved gamification for group {GroupId} with {StudentCount} students",
            teacher.Id, groupId, studentsGamification.Count);

        return Ok(new GroupGamificationDto
        {
            GroupId = group.Id,
            GroupName = group.Name,
            Students = studentsGamification
        });
    }
}