using System.Security.Claims;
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
[Authorize(Roles = "Teacher")]
public class GroupsController(
    ApplicationDbContext context,
    UserManager<ApplicationUser> userManager,
    IAccountGeneratorService accountGenerator,
    IEmailService emailService,
    ILogger<GroupsController> logger)
    : ControllerBase
{
    /// <summary>
    /// Создание новой группы
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<GroupResponseDto>> CreateGroup([FromBody] CreateGroupDto dto)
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

        var group = new Group
        {
            TeacherId = teacher.Id,
            Name = dto.Name,
            Description = dto.Description ?? string.Empty,
        };

        context.Groups.Add(group);
        await context.SaveChangesAsync();

        logger.LogInformation("Преподаватель {TeacherId} создал группу {GroupId}: {GroupName}",
            teacher.Id, group.Id, group.Name);

        return CreatedAtAction(nameof(GetGroup), new { id = group.Id }, new GroupResponseDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            CreatedAt = group.CreatedAt,
            StudentsCount = 0
        });
    }

    /// <summary>
    /// Получение списка всех групп преподавателя
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupResponseDto>>> GetGroups()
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

        var groups = await context.Groups
            .Where(g => g.TeacherId == teacher.Id)
            .Include(g => g.Students)
            .Select(g => new GroupResponseDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                CreatedAt = g.CreatedAt,
                StudentsCount = g.Students.Count
            })
            .ToListAsync();

        return Ok(groups);
    }

    /// <summary>
    /// Получение информации о конкретной группе
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<GroupResponseDto>> GetGroup(int id)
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

        var group = await context.Groups
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.Id == id && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена" });
        }

        return Ok(new GroupResponseDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            CreatedAt = group.CreatedAt,
            StudentsCount = group.Students.Count
        });
    }

    /// <summary>
    /// Получение списка учеников в группе
    /// </summary>
    [HttpGet("{groupId}/students")]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetGroupStudents(int groupId)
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

        var group = await context.Groups
            .FirstOrDefaultAsync(g => g.Id == groupId && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена" });
        }

        var students = await context.Students
            .Where(s => s.GroupId == groupId)
            .Include(s => s.Parent)
            .ThenInclude(p => p!.User)
            .Select(s => new StudentResponseDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Nickname = s.Nickname,
                BirthDate = s.BirthDate,
                ClassOrAge = s.ClassOrAge,
                GroupName = s.Group!.Name,
                ParentFullName = s.Parent != null ? s.Parent.FullName : null,
                ParentEmail = s.Parent != null ? s.Parent.Email : null,
                HasParent = true,
                CreatedAt = s.CreatedAt,
                GroupId = s.GroupId,
            })
            .ToListAsync();

        return Ok(students);
    }

    /// <summary>
    /// Добавление ученика в группу (автоматическое создание учетных записей)
    /// </summary>
    [HttpPost("{groupId}/students")]
    public async Task<ActionResult<StudentCreatedResponseDto>> AddStudentToGroup(int groupId, [FromBody] CreateStudentDto dto)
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

        var group = await context.Groups
            .FirstOrDefaultAsync(g => g.Id == groupId && g.TeacherId == teacher.Id);

        if (group == null)
        {
            return NotFound(new { message = "Группа не найдена" });
        }

        // Проверка существования родителя с таким email
        var existingParentUser = await userManager.FindByEmailAsync(dto.ParentEmail);
        Parent? parent = null;
        string parentPassword = string.Empty;
        bool isNewParent = false;

        if (existingParentUser != null)
        {
            // Родитель уже существует - используем существующую запись
            parent = await context.Parents.FirstOrDefaultAsync(p => p.Email == dto.ParentEmail);
            
            if (parent == null)
            {
                return BadRequest(new { message = "Email занят пользователем, который не является родителем" });
            }

            logger.LogInformation("Найден существующий родитель {ParentEmail} для нового ученика", dto.ParentEmail);
        }
        else
        {
            // Новый родитель - создаём учетную запись
            isNewParent = true;
            parentPassword = accountGenerator.GeneratePassword();
            
            var parentUser = new ApplicationUser
            {
                UserName = dto.ParentEmail,
                Email = dto.ParentEmail,
                Role = "Parent",
                EmailConfirmed = true
            };

            var parentResult = await userManager.CreateAsync(parentUser, parentPassword);
            if (!parentResult.Succeeded)
            {
                return BadRequest(new { message = "Ошибка при создании учетной записи родителя", errors = parentResult.Errors });
            }

            // Создание профиля родителя
            parent = new Parent
            {
                UserId = parentUser.Id,
                FullName = dto.ParentFullName,
                Email = dto.ParentEmail,
                Phone = dto.ParentPhone ?? string.Empty
            };

            context.Parents.Add(parent);
            await context.SaveChangesAsync();

            logger.LogInformation("Создан новый родитель {ParentEmail}", dto.ParentEmail);
        }

        // Генерация уникального nickname для ученика
        string studentNickname;
        int attempts = 0;
        do
        {
            studentNickname = accountGenerator.GenerateNickname(dto.StudentFullName);
            attempts++;
            if (attempts > 10)
            {
                return StatusCode(500, new { message = "Не удалось сгенерировать уникальный nickname" });
            }
        } while (!await accountGenerator.IsNicknameUniqueAsync(studentNickname));

        // Генерация пароля для ученика
        var studentPassword = accountGenerator.GeneratePassword();

        // Создание учетной записи ученика
        var studentUser = new ApplicationUser
        {
            UserName = studentNickname,
            Email = $"{studentNickname}@edujoy.com", // Технический email
            Role = "Student",
            EmailConfirmed = true
        };

        var studentResult = await userManager.CreateAsync(studentUser, studentPassword);
        if (!studentResult.Succeeded)
        {
            // Откат создания родителя, если он был создан
            if (isNewParent && parent != null)
            {
                var parentUserToDelete = await userManager.FindByIdAsync(parent.UserId);
                if (parentUserToDelete != null)
                {
                    await userManager.DeleteAsync(parentUserToDelete);
                }
                context.Parents.Remove(parent);
                await context.SaveChangesAsync();
            }
            return BadRequest(new { message = "Ошибка при создании учетной записи ученика", errors = studentResult.Errors });
        }

        // Создание профиля ученика
        var student = new Student
        {
            UserId = studentUser.Id,
            FullName = dto.StudentFullName,
            Nickname = studentNickname,
            BirthDate = dto.BirthDate.UtcDateTime,
            GroupId = groupId,
            TeacherId = teacher.Id,
            ParentId = parent.Id,
            Phone = dto.ParentPhone ?? string.Empty,
            ClassOrAge = dto.ClassOrAge
        };

        context.Students.Add(student);
        await context.SaveChangesAsync();

        // Отправка email только если родитель новый
        if (isNewParent)
        {
            await emailService.SendStudentCredentialsAsync(
                dto.ParentEmail,
                dto.ParentFullName,
                dto.StudentFullName,
                studentUser.Email,
                studentPassword,
                parentPassword);

            logger.LogInformation(
                "Созданы учетные записи: Ученик {StudentName} (nickname: {Nickname}), Родитель {ParentName} ({ParentEmail})",
                dto.StudentFullName, studentNickname, dto.ParentFullName, dto.ParentEmail);
        }
        else
        {
            // Для существующего родителя отправляем уведомление о добавлении нового ребёнка
            await emailService.SendNewStudentNotificationAsync(
                dto.ParentEmail,
                parent.FullName,
                dto.StudentFullName,
                studentUser.Email,
                studentPassword);

            logger.LogInformation(
                "Создана учетная запись ученика {StudentName} (nickname: {Nickname}) для существующего родителя {ParentEmail}",
                dto.StudentFullName, studentNickname, dto.ParentEmail);
        }

        var message = isNewParent 
            ? "Учетные записи ученика и родителя успешно созданы. Email с данными для входа отправлен на адрес родителя."
            : $"Ученик успешно добавлен к существующему родителю. Email с данными для входа ученика отправлен на адрес {dto.ParentEmail}.";

        return CreatedAtAction(nameof(GetGroupStudents), new { groupId = groupId }, new StudentCreatedResponseDto
        {
            Id = student.Id,
            FullName = dto.StudentFullName,
            Nickname = studentNickname,
            Password = studentPassword,
            ParentId = parent.Id,
            ParentFullName = parent.FullName,
            ParentEmail = dto.ParentEmail,
            HasParent = true,
            IsNewParent = isNewParent,
            Message = message
        });
    }
}
