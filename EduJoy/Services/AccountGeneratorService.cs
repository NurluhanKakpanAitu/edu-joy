using System.Text;
using EduJoy.Data;
using Microsoft.EntityFrameworkCore;

namespace EduJoy.Services;

public class AccountGeneratorService : IAccountGeneratorService
{
    private readonly ApplicationDbContext _context;
    private const string PasswordChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
    private const string NicknameChars = "abcdefghijklmnopqrstuvwxyz0123456789";

    public AccountGeneratorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public string GenerateNickname(string fullName)
    {
        // Убираем лишние пробелы и приводим к нижнему регистру
        var cleanName = fullName.Trim().ToLowerInvariant();
        
        // Транслитерация для кириллицы
        cleanName = TransliterateToLatin(cleanName);
        
        // Берем первые буквы имени и фамилии
        var parts = cleanName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var baseNickname = parts.Length > 0 ? parts[0] : "user";
        
        // Оставляем только буквы и цифры
        baseNickname = new string(baseNickname.Where(c => char.IsLetterOrDigit(c)).ToArray());
        
        // Ограничиваем длину
        if (baseNickname.Length > 10)
        {
            baseNickname = baseNickname.Substring(0, 10);
        }
        
        // Генерируем случайный суффикс
        var random = new Random();
        var suffix = random.Next(100, 9999).ToString();
        
        return $"{baseNickname}{suffix}";
    }

    public string GeneratePassword()
    {
        var random = new Random();
        var password = new StringBuilder();
        
        // Генерируем пароль из 8-10 символов
        var length = random.Next(8, 11);
        
        for (int i = 0; i < length; i++)
        {
            password.Append(PasswordChars[random.Next(PasswordChars.Length)]);
        }
        
        return password.ToString();
    }

    public async Task<bool> IsNicknameUniqueAsync(string nickname)
    {
        return !await _context.Students.AnyAsync(s => s.Nickname == nickname);
    }

    private string TransliterateToLatin(string text)
    {
        var translitMap = new Dictionary<char, string>
        {
            {'а', "a"}, {'б', "b"}, {'в', "v"}, {'г', "g"}, {'д', "d"},
            {'е', "e"}, {'ё', "yo"}, {'ж', "zh"}, {'з', "z"}, {'и', "i"},
            {'й', "y"}, {'к', "k"}, {'л', "l"}, {'м', "m"}, {'н', "n"},
            {'о', "o"}, {'п', "p"}, {'р', "r"}, {'с', "s"}, {'т', "t"},
            {'у', "u"}, {'ф', "f"}, {'х', "h"}, {'ц', "ts"}, {'ч', "ch"},
            {'ш', "sh"}, {'щ', "sch"}, {'ъ', ""}, {'ы', "y"}, {'ь', ""},
            {'э', "e"}, {'ю', "yu"}, {'я', "ya"},
            {'ә', "a"}, {'ғ', "g"}, {'қ', "k"}, {'ң', "n"}, {'ө', "o"},
            {'ұ', "u"}, {'ү', "u"}, {'һ', "h"}, {'і', "i"}
        };

        var result = new StringBuilder();
        foreach (var c in text)
        {
            if (translitMap.ContainsKey(c))
            {
                result.Append(translitMap[c]);
            }
            else if (char.IsLetterOrDigit(c) || c == ' ')
            {
                result.Append(c);
            }
        }
        
        return result.ToString();
    }
}
