using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/teacher")]
[Authorize(Roles = "Teacher")]
public class TeacherDashboardController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TeacherDashboardController> _logger;

    public TeacherDashboardController(
        ApplicationDbContext context,
        ILogger<TeacherDashboardController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Получение данных для главной страницы преподавателя
    /// </summary>
    /// <returns>Информация о группах и учениках преподавателя</returns>
    [HttpGet("dashboard")]
    public async Task<ActionResult<TeacherDashboardDto>> GetDashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        var teacher = await _context.Teachers
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.UserId == userId);

        if (teacher == null)
        {
            return NotFound(new { message = "Профиль преподавателя не найден" });
        }

        // Получаем группы с количеством учеников
        var groups = await _context.Groups
            .Where(g => g.TeacherId == teacher.Id)
            .Select(g => new TeacherGroupDto
            {
                GroupId = g.Id,
                GroupName = g.Name,
                StudentsCount = g.Students.Count
            })
            .OrderBy(g => g.GroupName)
            .ToListAsync();

        // Считаем общее количество учеников
        var totalStudents = await _context.Students
            .Where(s => s.TeacherId == teacher.Id)
            .CountAsync();

        var dashboard = new TeacherDashboardDto
        {
            TotalGroups = groups.Count,
            TotalStudents = totalStudents,
            Groups = groups
        };

        _logger.LogInformation(
            "Teacher {TeacherId} accessed dashboard. Groups: {GroupCount}, Students: {StudentCount}",
            teacher.Id, groups.Count, totalStudents);

        return Ok(dashboard);
    }
}
