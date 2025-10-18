using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using EduJoy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/lessons")]
[Authorize(Roles = "Teacher")]
public class LessonsController(
    ApplicationDbContext context,
    ILogger<LessonsController> logger)
    : ControllerBase
{
    /// <summary>
    /// Создание нового урока и назначение его на группу
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CreateLessonResponseDto>> CreateLesson([FromBody] CreateLessonDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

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
            .FirstOrDefaultAsync(g => g.Id == dto.GroupId && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена или не принадлежит вам" });
        }

        // Создаём урок
        var lesson = new Lesson
        {
            GroupId = dto.GroupId,
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            CreatedAt = DateTime.UtcNow
        };

        context.Lessons.Add(lesson);
        await context.SaveChangesAsync();

        logger.LogInformation(
            "Teacher {TeacherId} created lesson {LessonId} for group {GroupId}",
            teacher.Id, lesson.Id, dto.GroupId);

        return CreatedAtAction(
            nameof(GetGroupLessons),
            new { groupId = dto.GroupId },
            new CreateLessonResponseDto
            {
                LessonId = lesson.Id,
                Message = "Lesson successfully created and assigned to the group"
            });
    }

    /// <summary>
    /// Получение списка уроков конкретной группы
    /// </summary>
    [HttpGet("~/api/teacher/groups/{groupId}/lessons")]
    public async Task<ActionResult<TeacherGroupLessonsDto>> GetGroupLessons(int groupId)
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
            .Include(g => g.Lessons)
            .FirstOrDefaultAsync(g => g.Id == groupId && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена или не принадлежит вам" });
        }

        var lessons = group.Lessons
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new LessonDto
            {
                LessonId = l.Id,
                Title = l.Title,
                Description = l.Description,
                Type = l.Type,
                CreatedAt = l.CreatedAt
            })
            .ToList();

        return Ok(new TeacherGroupLessonsDto
        {
            GroupId = group.Id,
            GroupName = group.Name,
            Lessons = lessons
        });
    }
}
