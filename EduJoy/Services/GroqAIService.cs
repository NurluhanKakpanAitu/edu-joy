using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using EduJoy.Models;

namespace EduJoy.Services;

/// <summary>
/// AI сервис использующий Groq API (бесплатный и быстрый)
/// Модель: llama-3.1-70b-versatile
/// Лимиты: 30 req/min, 14,400 req/day
/// </summary>
public class GroqAiService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<GroqAiService> _logger;
    private static readonly SemaphoreSlim RateLimiter = new(1, 1);
    private static DateTime _lastRequestTime = DateTime.MinValue;
    private const int MinMillisecondsBetweenRequests = 2000; // 2 секунды между запросами (безопасный интервал)
    
    private const string BaseUrl = "https://api.groq.com/openai/v1/chat/completions";
    private const string Model = "llama-3.1-8b-instant"; // Или "mixtral-8x7b-32768"

    public GroqAiService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<GroqAiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("GroqClient");
        var apiKey = configuration["Groq:ApiKey"]
                     ?? throw new InvalidOperationException("Groq API ключ не найден в конфигурации. Получите ключ на https://console.groq.com");
        _logger = logger;

        // Настройка HttpClient для Groq
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<string> ExplainLessonAsync(Lesson lesson)
    {
        try
        {
            var prompt = $"""
                          Объясни тему "{lesson.Title}" простым языком для школьника.
                          
                          Описание: {lesson.Description}
                          
                          Требования:
                          - Используй примеры из жизни
                          - Избегай сложных терминов
                          - Будь кратким (3-4 абзаца)
                          - Пиши на русском языке
                          """;

            var explanation = await GenerateContentAsync(prompt);

            _logger.LogInformation(
                "AI объяснение сгенерировано для урока {LessonId}: {Title}",
                lesson.Id, lesson.Title);

            return explanation;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при генерации объяснения для урока {LessonId}", lesson.Id);
            throw new Exception("Не удалось получить объяснение от AI. Попробуйте позже.");
        }
    }

    public async Task<string> AskQuestionAsync(Lesson lesson, string question)
    {
        try
        {
            var prompt = $"""
                          Урок: {lesson.Title}
                          
                          Вопрос ученика: {question}
                          
                          Ответь кратко и понятно для школьника (2-3 абзаца). 
                          Если вопрос не по теме урока, вежливо скажи об этом.
                          Используй примеры. Пиши на русском языке.
                          """;

            var answer = await GenerateContentAsync(prompt);

            _logger.LogInformation(
                "AI ответил на вопрос для урока {LessonId}. Вопрос: {Question}",
                lesson.Id, question);

            return answer;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Ошибка при ответе на вопрос для урока {LessonId}. Вопрос: {Question}",
                lesson.Id, question);
            throw new Exception("Не удалось получить ответ от AI. Попробуйте позже.");
        }
    }

    private async Task<string> GenerateContentAsync(string prompt)
    {
        // Rate limiting: ограничиваем количество запросов
        await RateLimiter.WaitAsync();
        try
        {
            var timeSinceLastRequest = DateTime.UtcNow - _lastRequestTime;
            var millisecondsToWait = MinMillisecondsBetweenRequests - (int)timeSinceLastRequest.TotalMilliseconds;
            
            if (millisecondsToWait > 0)
            {
                _logger.LogDebug("Ожидание {Milliseconds}ms перед следующим запросом к Groq API", millisecondsToWait);
                await Task.Delay(millisecondsToWait);
            }

            _lastRequestTime = DateTime.UtcNow;
        }
        finally
        {
            RateLimiter.Release();
        }

        // Retry логика: пытаемся 3 раза с экспоненциальной задержкой
        int maxRetries = 3;
        for (int attempt = 0; attempt < maxRetries; attempt++)
        {
            try
            {
                var requestBody = new
                {
                    model = Model,
                    messages = new[]
                    {
                        new
                        {
                            role = "system",
                            content = "Ты - дружелюбный помощник для школьников на образовательной платформе EduJoy. Отвечай кратко, понятно и на русском языке."
                        },
                        new
                        {
                            role = "user",
                            content = prompt
                        }
                    },
                    temperature = 0.7,
                    max_tokens = 1024,
                    top_p = 0.9,
                    stream = false
                };

                var jsonContent = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(BaseUrl, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // Проверяем, это ли rate limit ошибка
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        var retryAfter = response.Headers.RetryAfter?.Delta?.TotalSeconds ?? Math.Pow(2, attempt + 2);
                        
                        if (attempt < maxRetries - 1)
                        {
                            _logger.LogWarning(
                                "Rate limit достигнут. Попытка {Attempt}/{MaxRetries}. Ожидание {Seconds} секунд.",
                                attempt + 1, maxRetries, retryAfter);
                            
                            await Task.Delay(TimeSpan.FromSeconds(retryAfter));
                            continue; // Повторяем попытку
                        }
                    }

                    _logger.LogError(
                        "Groq API вернул ошибку. Status: {StatusCode}, Response: {Response}",
                        response.StatusCode, responseContent);
                    
                    throw new Exception($"Ошибка API Groq: {response.StatusCode}. Попробуйте позже.");
                }

                using var document = JsonDocument.Parse(responseContent);

                // Проверяем наличие choices
                if (!document.RootElement.TryGetProperty("choices", out var choices) || 
                    choices.GetArrayLength() == 0)
                {
                    _logger.LogWarning("Groq API не вернул choices. Response: {Response}", responseContent);
                    throw new Exception("AI не смог сгенерировать ответ. Попробуйте переформулировать запрос.");
                }

                var text = choices[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return text?.Trim() ?? "Извините, не удалось сгенерировать ответ.";
            }
            catch (HttpRequestException ex)
            {
                if (attempt < maxRetries - 1)
                {
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, attempt + 1));
                    _logger.LogWarning(ex, 
                        "Ошибка сети при запросе к Groq. Попытка {Attempt}/{MaxRetries}. Ожидание {Seconds} секунд.",
                        attempt + 1, maxRetries, delay.TotalSeconds);
                    await Task.Delay(delay);
                    continue;
                }
                throw new Exception("Не удалось подключиться к AI сервису. Проверьте подключение к интернету.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Timeout при запросе к Groq API");
                throw new Exception("AI сервис не ответил вовремя. Попробуйте позже.");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Ошибка парсинга JSON ответа от Groq API");
                throw new Exception("Получен некорректный ответ от AI сервиса.");
            }
        }

        throw new Exception("Не удалось получить ответ от AI после нескольких попыток.");
    }
}
