using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Parent")]
public class ParentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ParentsController> _logger;

    public ParentsController(ApplicationDbContext context, ILogger<ParentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Получение списка своих детей
    /// </summary>
    [HttpGet("my-children")]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetMyChildren()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var parent = await _context.Parents.FirstOrDefaultAsync(p => p.UserId == userId);
        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        var students = await _context.Students
            .Where(s => s.ParentId == parent.Id)
            .Include(s => s.Group)
            .Include(s => s.Teacher)
            .ThenInclude(t => t!.User)
            .Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Nickname = s.Nickname,
                BirthDate = s.BirthDate,
                ClassOrAge = s.ClassOrAge,
                GroupName = s.Group != null ? s.Group.Name : null,
                ParentFullName = parent.FullName,
                ParentEmail = parent.Email,
                HasParent = true,
                CreatedAt = s.CreatedAt,
                GroupId = s.GroupId,
            })
            .ToListAsync();

        return Ok(students);
    }

    /// <summary>
    /// Получение информации о конкретном ребенке
    /// </summary>
    [HttpGet("my-children/{id}")]
    public async Task<ActionResult<StudentResponseDto>> GetChild(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var parent = await _context.Parents.FirstOrDefaultAsync(p => p.UserId == userId);
        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        var student = await _context.Students
            .Where(s => s.Id == id && s.ParentId == parent.Id)
            .Include(s => s.Group)
            .Include(s => s.Teacher)
            .ThenInclude(t => t!.User)
            .Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Nickname = s.Nickname,
                BirthDate = s.BirthDate,
                ClassOrAge = s.ClassOrAge,
                GroupName = s.Group != null ? s.Group.Name : null,
                ParentFullName = parent.FullName,
                ParentEmail = parent.Email,
                HasParent = true,
                CreatedAt = s.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (student == null)
        {
            return NotFound(new { message = "Ученик не найден или не является вашим ребенком" });
        }

        return Ok(student);
    }

    /// <summary>
    /// Получение списка уроков конкретного ребенка
    /// </summary>
    [HttpGet("child/{studentId}/lessons")]
    public async Task<ActionResult<ParentChildLessonsDto>> GetChildLessons(int studentId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var parent = await _context.Parents.FirstOrDefaultAsync(p => p.UserId == userId);
        if (parent == null)
        {
            return NotFound(new { message = "Профиль родителя не найден" });
        }

        var student = await _context.Students
            .Where(s => s.Id == studentId && s.ParentId == parent.Id)
            .Include(s => s.Group)
            .ThenInclude(g => g!.Lessons)
            .FirstOrDefaultAsync();

        if (student == null)
        {
            return NotFound(new { message = "Ученик не найден или не является вашим ребенком" });
        }

        if (student.Group == null)
        {
            return Ok(new ParentChildLessonsDto
            {
                StudentId = student.Id,
                StudentName = student.FullName,
                GroupId = 0,
                GroupName = string.Empty,
                Lessons = new List<LessonDto>()
            });
        }

        var lessons = student.Group.Lessons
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

        _logger.LogInformation(
            "Parent {ParentId} retrieved {LessonCount} lessons for child {StudentId}",
            parent.Id, lessons.Count, studentId);

        return Ok(new ParentChildLessonsDto
        {
            StudentId = student.Id,
            StudentName = student.FullName,
            GroupId = student.Group.Id,
            GroupName = student.Group.Name,
            Lessons = lessons
        });
    }
}
