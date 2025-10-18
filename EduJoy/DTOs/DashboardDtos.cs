namespace EduJoy.DTOs;

// Teacher Dashboard DTOs
public class TeacherDashboardDto
{
    public int TotalGroups { get; set; }
    public int TotalStudents { get; set; }
    public List<TeacherGroupDto> Groups { get; set; } = new List<TeacherGroupDto>();
}

public class TeacherGroupDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int StudentsCount { get; set; }
}

// Student Dashboard DTOs
public class StudentDashboardDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public StudentGroupInfoDto? Group { get; set; }
    public List<object> Lessons { get; set; } = new List<object>(); // Пустой массив пока
}

public class StudentGroupInfoDto
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
}

// Parent Dashboard DTOs
public class ParentDashboardDto
{
    public int ParentId { get; set; }
    public string ParentName { get; set; } = string.Empty;
    public List<ParentChildDto> Children { get; set; } = new List<ParentChildDto>();
}

public class ParentChildDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string? GroupName { get; set; }
    public string? TeacherName { get; set; }
}

// DTO для информации о преподавателе ребенка
public class ChildTeacherInfoDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string? GroupName { get; set; }
    public TeacherContactDto? Teacher { get; set; }
}

public class TeacherContactDto
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
