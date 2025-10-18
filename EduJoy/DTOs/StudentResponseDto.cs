namespace EduJoy.DTOs;

public class StudentResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string? ClassOrAge { get; set; }
    public string? GroupName { get; set; }
    public string? ParentFullName { get; set; }
    public string? ParentEmail { get; set; }
    public bool HasParent { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public int GroupId { get; set; }
}

public class StudentCreatedResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int ParentId { get; set; }
    public string ParentFullName { get; set; } = string.Empty;
    public string ParentEmail { get; set; } = string.Empty;
    
    public bool HasParent { get; set; }
    public bool IsNewParent { get; set; }
    public string Message { get; set; } = string.Empty;
}
