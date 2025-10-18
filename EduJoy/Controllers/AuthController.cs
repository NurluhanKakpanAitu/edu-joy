using EduJoy.Data;
using EduJoy.DTOs;
using EduJoy.Models;
using EduJoy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext context,
    IJwtService jwtService,
    ILogger<AuthController> logger)
    : ControllerBase
{
    /// <summary>
    /// Регистрация нового преподавателя
    /// </summary>
    [HttpPost("register-teacher")]
    public async Task<ActionResult<AuthResponseDto>> RegisterTeacher([FromBody] RegisterTeacherDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Проверка уникальности email
        var existingUser = await userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return BadRequest(new { message = "Пользователь с таким email уже существует" });
        }

        // Создание пользователя
        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            Role = "Teacher",
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new { message = "Ошибка при создании пользователя", errors = result.Errors });
        }

        // Создание профиля преподавателя
        var teacher = new Teacher
        {
            UserId = user.Id,
            FullName = dto.FullName,
            Phone = dto.Phone,
            OrganizationName = dto.OrganizationName
        };

        context.Teachers.Add(teacher);
        await context.SaveChangesAsync();

        // Генерация JWT токена
        var token = jwtService.GenerateToken(user, "Teacher");

        logger.LogInformation("Новый преподаватель зарегистрирован: {Email}", dto.Email);

        return Ok(new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email!,
            Role = "Teacher",
            FullName = dto.FullName
        });
    }

    /// <summary>
    /// Вход в систему (для преподавателей - email, для учеников - nickname, для родителей - email)
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Пытаемся найти пользователя по email или username (nickname)
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            user = await userManager.FindByNameAsync(dto.Email);
        }

        if (user == null)
        {
            return Unauthorized(new { message = "Неверный логин или пароль" });
        }

        if (!user.IsActive)
        {
            return Unauthorized(new { message = "Ваш аккаунт деактивирован" });
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Неверный логин или пароль" });
        }

        // Получение полного имени в зависимости от роли
        string fullName = "";
        if (user.Role == "Teacher")
        {
            var teacher = await context.Teachers.FirstOrDefaultAsync(t => t.UserId == user.Id);
            fullName = teacher?.FullName ?? "";
        }
        else if (user.Role == "Parent")
        {
            var parent = await context.Parents.FirstOrDefaultAsync(p => p.UserId == user.Id);
            fullName = parent?.FullName ?? "";
        }
        else if (user.Role == "Student")
        {
            var student = await context.Students.FirstOrDefaultAsync(s => s.UserId == user.Id);
            fullName = student?.FullName ?? "";
        }

        var token = jwtService.GenerateToken(user, user.Role);

        logger.LogInformation("Пользователь вошел в систему: {Username}, Role: {Role}", user.UserName, user.Role);

        return Ok(new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Email = user.Email!,
            Role = user.Role,
            FullName = fullName
        });
    }

    /// <summary>
    /// Смена пароля (для всех ролей)
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return NotFound(new { message = "Пользователь не найден" });
        }

        var result = await userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
        
        if (!result.Succeeded)
        {
            return BadRequest(new { message = "Ошибка при смене пароля", errors = result.Errors });
        }

        logger.LogInformation("Пользователь {UserId} сменил пароль", userId);

        return Ok(new { message = "Пароль успешно изменен" });
    }
}

public class ChangePasswordDto
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Текущий пароль обязателен")]
    public string CurrentPassword { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Новый пароль обязателен")]
    [System.ComponentModel.DataAnnotations.MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
    public string NewPassword { get; set; } = string.Empty;
}
