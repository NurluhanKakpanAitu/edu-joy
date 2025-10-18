using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/parent")]
[Authorize(Roles = "Parent")]
public class ParentDashboardController(
    ApplicationDbContext context,
    ILogger<ParentDashboardController> logger)
    : ControllerBase
{
    /// <summary>
    /// Получение данных для главной страницы родителя
    /// </summary>
    /// <returns>Информация о родителе и его детях</returns>
    [HttpGet("dashboard")]
    public async Task<ActionResult<ParentDashboardDto>> GetDashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var parent = await context.Parents
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        // Получаем всех детей родителя
        var children = await context.Students
            .Where(s => s.ParentId == parent.Id)
            .Include(s => s.Group)
            .Include(s => s.Teacher)
            .Select(s => new ParentChildDto
            {
                StudentId = s.Id,
                StudentName = s.FullName,
                Nickname = s.Nickname,
                GroupName = s.Group != null ? s.Group.Name : null,
                TeacherName = s.Teacher != null ? s.Teacher.FullName : null
            })
            .OrderBy(s => s.StudentName)
            .ToListAsync();

        var dashboard = new ParentDashboardDto
        {
            ParentId = parent.Id,
            ParentName = parent.FullName,
            Children = children
        };

        logger.LogInformation(
            "Parent {ParentId} accessed dashboard. Children count: {ChildrenCount}",
            parent.Id, children.Count);

        return Ok(dashboard);
    }

    /// <summary>
    /// Получение списка уроков ребенка (для родителя)
    /// </summary>
    [HttpGet("students/{studentId}/lessons")]
    public async Task<ActionResult<StudentLessonsDto>> GetChildLessons(int studentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var parent = await context.Parents
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        // Проверяем, что ученик является ребенком родителя
        var student = await context.Students
            .Include(s => s.Group)
            .ThenInclude(g => g!.Lessons)
            .Include(s => s.CompletedLessons)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.ParentId == parent.Id);

        if (student == null)
        {
            return NotFound(new { message = "Ученик не найден или не является вашим ребенком" });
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
            "Parent {ParentId} retrieved {LessonCount} lessons for student {StudentId}",
            parent.Id, lessons.Count, studentId);

        return Ok(new StudentLessonsDto
        {
            StudentId = student.Id,
            GroupId = student.Group.Id,
            GroupName = student.Group.Name,
            Lessons = lessons
        });
    }

    /// <summary>
    /// Получение профиля ребенка с геймификацией (для родителя)
    /// </summary>
    [HttpGet("students/{studentId}/profile")]
    public async Task<ActionResult<ChildProfileDto>> GetChildProfile(int studentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var parent = await context.Parents
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        // Проверяем, что ученик является ребенком родителя
        var student = await context.Students
            .Include(s => s.Badges)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.ParentId == parent.Id);

        if (student == null)
        {
            return NotFound(new { message = "Ученик не найден или не является вашим ребенком" });
        }

        var badges = student.Badges
            .OrderBy(b => b.EarnedAt)
            .Select(b => b.BadgeName)
            .ToList();

        logger.LogInformation(
            "Parent {ParentId} retrieved child {StudentId} profile",
            parent.Id, studentId);

        return Ok(new ChildProfileDto
        {
            StudentId = student.Id,
            StudentName = student.FullName,
            CurrentLevel = student.CurrentLevel,
            TotalPoints = student.TotalPoints,
            Badges = badges
        });
    }

    /// <summary>
    /// Получение информации о преподавателе ребенка (для родителя)
    /// </summary>
    [HttpGet("students/{studentId}/teacher")]
    public async Task<ActionResult<ChildTeacherInfoDto>> GetChildTeacher(int studentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var parent = await context.Parents
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        // Проверяем, что ученик является ребенком родителя и загружаем информацию о преподавателе
        var student = await context.Students
            .Include(s => s.Group)
            .Include(s => s.Teacher)
                .ThenInclude(t => t!.User)
            .FirstOrDefaultAsync(s => s.Id == studentId && s.ParentId == parent.Id);

        if (student == null)
        {
            return NotFound(new { message = "Ученик не найден или не является вашим ребенком" });
        }

        TeacherContactDto? teacherInfo = null;
        if (student.Teacher != null && student.Teacher.User != null)
        {
            teacherInfo = new TeacherContactDto
            {
                FullName = student.Teacher.FullName,
                Phone = student.Teacher.Phone,
                Email = student.Teacher.User.Email ?? string.Empty
            };
        }

        logger.LogInformation(
            "Parent {ParentId} retrieved teacher info for student {StudentId}",
            parent.Id, studentId);

        return Ok(new ChildTeacherInfoDto
        {
            StudentId = student.Id,
            StudentName = student.FullName,
            GroupName = student.Group?.Name,
            Teacher = teacherInfo
        });
    }
}
