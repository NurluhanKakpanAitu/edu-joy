using Microsoft.AspNetCore.Identity;

namespace EduJoy.Models;

public class ApplicationUser : IdentityUser
{
    public string Role { get; set; } = string.Empty; // Teacher, Parent, Student
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public Teacher? Teacher { get; set; }
    public Parent? Parent { get; set; }
}
