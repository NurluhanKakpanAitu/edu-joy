using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EduJoy.Services;

public class EmailService(
    ILogger<EmailService> logger,
    IConfiguration configuration,
    IHostEnvironment environment)
    : IEmailService
{

    public async Task SendStudentCredentialsAsync(
        string parentEmail,
        string parentFullName,
        string studentFullName,
        string studentNickname,
        string studentPassword,
        string parentPassword)
    {
        var loginUrl = $"{configuration["AppUrl"]}/login";

        var emailBody = $"""
                         Здравствуйте, {parentFullName}!

                         Для вашего ребенка {studentFullName} была создана учетная запись в образовательной платформе EduJoy.

                         ═══════════════════════════════════
                         ДАННЫЕ ДЛЯ ВХОДА УЧЕНИКА
                         ═══════════════════════════════════
                         Логин (email): {studentNickname}
                         Пароль: {studentPassword}

                         ═══════════════════════════════════
                         ДАННЫЕ ДЛЯ ВХОДА РОДИТЕЛЯ
                         ═══════════════════════════════════
                         Логин (email): {parentEmail}
                         Пароль: {parentPassword}

                         ═══════════════════════════════════

                         Ссылка для входа: {loginUrl}

                         Вы можете войти в систему как родитель, используя ваш email и пароль, чтобы следить за прогрессом вашего ребенка.

                         Ваш ребенок может войти, используя nickname и пароль, чтобы получить доступ к урокам и играм.

                         ⚠️ ВАЖНО: Рекомендуем сменить пароли после первого входа в систему для безопасности.

                         С уважением,
                         Команда EduJoy
                         Образовательная платформа

                         """;

        // Проверяем, включена ли отправка email
        var emailEnabled = configuration.GetValue<bool>("Smtp:Enabled", true);

        if (!emailEnabled)
        {
            logger.LogWarning(
                "📧 Email-отправка ОТКЛЮЧЕНА в конфигурации. " +
                "Данные для входа (сохраните их):\n" +
                "═══════════════════════════════════\n" +
                "Родитель: {ParentEmail}\n" +
                "Пароль родителя: {ParentPassword}\n" +
                "Ученик: {StudentNickname}\n" +
                "Пароль ученика: {StudentPassword}\n" +
                "═══════════════════════════════════\n" +
                "{EmailBody}",
                parentEmail, parentPassword, studentNickname, studentPassword, emailBody);
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("EduJoy - Образовательная платформа", 
                configuration["Smtp:Username"]));
            message.To.Add(new MailboxAddress(parentFullName, parentEmail));
            message.Subject = "Данные для входа в EduJoy";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = emailBody
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            
            // Подключение к SMTP серверу
            await client.ConnectAsync(
                configuration["Smtp:Host"], 
                int.Parse(configuration["Smtp:Port"] ?? "587"),
                SecureSocketOptions.StartTls);

            // Аутентификация
            await client.AuthenticateAsync(
                configuration["Smtp:Username"],
                configuration["Smtp:Password"]);

            // Отправка email
            await client.SendAsync(message);
            
            // Отключение
            await client.DisconnectAsync(true);

            logger.LogInformation(
                "✅ Email с данными для входа успешно отправлен на {Email}. " +
                "Ученик: {StudentName}, Nickname: {Nickname}",
                parentEmail, studentFullName, studentNickname);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "❌ ОШИБКА при отправке email на {Email}. " +
                "Ученик: {StudentName}, Nickname: {Nickname}",
                parentEmail, studentFullName, studentNickname);
            
            // В случае ошибки логируем данные для ручной передачи
            logger.LogWarning(
                "📧 Данные для входа (сохраните и передайте вручную):\n" +
                "═══════════════════════════════════\n" +
                "Родитель: {ParentEmail}\n" +
                "Пароль родителя: {ParentPassword}\n" +
                "Ученик: {StudentNickname}\n" +
                "Пароль ученика: {StudentPassword}\n" +
                "═══════════════════════════════════\n" +
                "Полное письмо:\n{EmailBody}",
                parentEmail, parentPassword, studentNickname, studentPassword, emailBody);
            
            // Не бросаем исключение, чтобы не прерывать создание учетных записей
        }
    }

    public async Task SendNewStudentNotificationAsync(
        string parentEmail,
        string parentFullName,
        string studentFullName,
        string studentNickname,
        string studentPassword)
    {
        var loginUrl = $"{configuration["AppUrl"]}/login";

        var emailBody = $"""
                         Здравствуйте, {parentFullName}!

                         К вашему аккаунту родителя на платформе EduJoy был добавлен новый ученик: {studentFullName}.

                         ═══════════════════════════════════
                         ДАННЫЕ ДЛЯ ВХОДА УЧЕНИКА
                         ═══════════════════════════════════
                         Логин (email): {studentNickname}
                         Пароль: {studentPassword}

                         ═══════════════════════════════════

                         Ваш ребенок может войти в систему, используя nickname и пароль выше.

                         Вы можете войти в свой аккаунт родителя (используя тот же email и пароль, что и раньше), чтобы следить за прогрессом всех ваших детей.

                         ⚠️ ВАЖНО: Рекомендуем сменить пароль ученика после первого входа в систему для безопасности.

                         С уважением,
                         Команда EduJoy
                         Образовательная платформа

                         """;

        // Проверяем, включена ли отправка email
        var emailEnabled = configuration.GetValue("Smtp:Enabled", true);

        if (!emailEnabled)
        {
            logger.LogWarning(
                "📧 Email-отправка ОТКЛЮЧЕНА в конфигурации. " +
                "Данные для входа нового ученика (сохраните их):\n" +
                "═══════════════════════════════════\n" +
                "Родитель (email): {ParentEmail}\n" +
                "Новый ученик: {StudentNickname}\n" +
                "Пароль ученика: {StudentPassword}\n" +
                "═══════════════════════════════════\n" +
                "{EmailBody}",
                parentEmail, studentNickname, studentPassword, emailBody);
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("EduJoy - Образовательная платформа", 
                configuration["Smtp:Username"]));
            message.To.Add(new MailboxAddress(parentFullName, parentEmail));
            message.Subject = "Новый ученик добавлен в EduJoy";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = emailBody
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            
            // Подключение к SMTP серверу
            await client.ConnectAsync(
                configuration["Smtp:Host"], 
                int.Parse(configuration["Smtp:Port"] ?? "587"),
                SecureSocketOptions.StartTls);

            // Аутентификация
            await client.AuthenticateAsync(
                configuration["Smtp:Username"],
                configuration["Smtp:Password"]);

            // Отправка email
            await client.SendAsync(message);
            
            // Отключение
            await client.DisconnectAsync(true);

            logger.LogInformation(
                "✅ Email с данными нового ученика успешно отправлен на {Email}. " +
                "Ученик: {StudentName}, Nickname: {Nickname}",
                parentEmail, studentFullName, studentNickname);
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "❌ ОШИБКА при отправке email на {Email}. " +
                "Ученик: {StudentName}, Nickname: {Nickname}",
                parentEmail, studentFullName, studentNickname);
            
            // В случае ошибки логируем данные для ручной передачи
            logger.LogWarning(
                "📧 Данные для входа нового ученика (сохраните и передайте вручную):\n" +
                "═══════════════════════════════════\n" +
                "Родитель (email): {ParentEmail}\n" +
                "Новый ученик: {StudentNickname}\n" +
                "Пароль ученика: {StudentPassword}\n" +
                "═══════════════════════════════════\n" +
                "Полное письмо:\n{EmailBody}",
                parentEmail, studentNickname, studentPassword, emailBody);
        }
    }
}
