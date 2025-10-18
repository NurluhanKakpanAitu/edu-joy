namespace EduJoy.Services;

public interface IAccountGeneratorService
{
    string GenerateNickname(string fullName);
    string GeneratePassword();
    Task<bool> IsNicknameUniqueAsync(string nickname);
}
