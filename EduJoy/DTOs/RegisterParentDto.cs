using System.ComponentModel.DataAnnotations;

namespace EduJoy.DTOs;

public class RegisterParentDto
{
    [Required(ErrorMessage = "ФИО обязательно")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обязателен")]
    [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Токен приглашения обязателен")]
    public string Token { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
}
