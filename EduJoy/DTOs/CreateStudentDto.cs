using System.ComponentModel.DataAnnotations;

namespace EduJoy.DTOs;

public class CreateStudentDto
{
    [Required(ErrorMessage = "ФИО ученика обязательно")]
    public string StudentFullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата рождения обязательна")]
    public DateTimeOffset BirthDate { get; set; }

    [Required(ErrorMessage = "ФИО родителя обязательно")]
    public string ParentFullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email родителя обязателен")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    public string ParentEmail { get; set; } = string.Empty;

    public string? ParentPhone { get; set; }

    public string? ClassOrAge { get; set; }
}
