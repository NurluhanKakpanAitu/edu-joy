using System.Security.Claims;
using EduJoy.Data;
using EduJoy.DTOs;
using EduJoy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/student/lessons/{lessonId}/ai")]
[Authorize(Roles = "Student")]
public class StudentAiController(
    ApplicationDbContext context,
    IAIService aiService,
    ILogger<StudentAiController> logger)
    : ControllerBase
{
    /// <summary>
    /// Получить упрощенное объяснение темы урока от AI
    /// </summary>
    [HttpPost("explain")]
    public async Task<ActionResult<ExplainLessonResponseDto>> ExplainLesson(int lessonId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        // Получаем ученика
        var student = await context.Students
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound(new { message = "Профиль ученика не найден" });
        }

        // Проверяем, что ученик привязан к группе
        if (student.GroupId == null)
        {
            return BadRequest(new { message = "Вы не привязаны к группе" });
        }

        // Получаем урок и проверяем, что он принадлежит группе ученика
        var lesson = await context.Lessons
            .FirstOrDefaultAsync(l => l.Id == lessonId && l.GroupId == student.GroupId);

        if (lesson == null)
        {
            return NotFound(new { message = "Урок не найден или не принадлежит вашей группе" });
        }

        try
        {
            // Генерируем объяснение через AI
            var explanation = await aiService.ExplainLessonAsync(lesson);

            logger.LogInformation(
                "Student {StudentId} получил AI объяснение для урока {LessonId}",
                student.Id, lessonId);

            return Ok(new ExplainLessonResponseDto
            {
                LessonId = lessonId,
                Explanation = explanation
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Ошибка при генерации объяснения для студента {StudentId}, урок {LessonId}",
                student.Id, lessonId);

            return StatusCode(500, new
            {
                message = "Не удалось получить объяснение от AI. Попробуйте позже."
            });
        }
    }

    /// <summary>
    /// Задать вопрос AI в контексте урока
    /// </summary>
    [HttpPost("ask")]
    public async Task<ActionResult<AskQuestionResponseDto>> AskQuestion(
        int lessonId,
        [FromBody] AskQuestionRequestDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Проверяем, что lessonId из URL совпадает с lessonId из body
        if (request.LessonId != lessonId)
        {
            return BadRequest(new { message = "LessonId в URL и в теле запроса не совпадают" });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "Пользователь не авторизован" });
        }

        // Получаем ученика
        var student = await context.Students
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.UserId == userId);

        if (student == null)
        {
            return NotFound(new { message = "Профиль ученика не найден" });
        }

        // Проверяем, что ученик привязан к группе
        if (student.GroupId == null)
        {
            return BadRequest(new { message = "Вы не привязаны к группе" });
        }

        // Получаем урок и проверяем, что он принадлежит группе ученика
        var lesson = await context.Lessons
            .FirstOrDefaultAsync(l => l.Id == lessonId && l.GroupId == student.GroupId);

        if (lesson == null)
        {
            return NotFound(new { message = "Урок не найден или не принадлежит вашей группе" });
        }

        try
        {
            // Получаем ответ от AI
            var answer = await aiService.AskQuestionAsync(lesson, request.Question);

            logger.LogInformation(
                "Student {StudentId} задал вопрос AI для урока {LessonId}: {Question}",
                student.Id, lessonId, request.Question);

            return Ok(new AskQuestionResponseDto
            {
                LessonId = lessonId,
                Answer = answer
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Ошибка при ответе AI для студента {StudentId}, урок {LessonId}, вопрос: {Question}",
                student.Id, lessonId, request.Question);

            return StatusCode(500, new
            {
                message = "Не удалось получить ответ от AI. Попробуйте позже."
            });
        }
    }
}