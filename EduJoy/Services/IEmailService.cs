namespace EduJoy.Services;

public interface IEmailService
{
    Task SendStudentCredentialsAsync(
        string parentEmail, 
        string parentFullName,
        string studentFullName,
        string studentNickname, 
        string studentPassword,
        string parentPassword);
    
    Task SendNewStudentNotificationAsync(
        string parentEmail,
        string parentFullName,
        string studentFullName,
        string studentNickname,
        string studentPassword);
}
