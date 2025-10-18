using System.ComponentModel.DataAnnotations;

namespace EduJoy.DTOs;

public class CreateGroupDto
{
    [Required(ErrorMessage = "Название группы обязательно")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; } = string.Empty;
}
