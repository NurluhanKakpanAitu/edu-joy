# Настройка Gemini AI для EduJoy

## Получение API ключа

1. **Перейдите на Google AI Studio**: https://makersuite.google.com/app/apikey

2. **Войдите** в свой Google аккаунт

3. **Нажмите "Get API Key"** или "Create API Key"

4. **Выберите** создание ключа для нового проекта или выберите существующий проект

5. **Скопируйте** сгенерированный API ключ

## Настройка проекта

1. Откройте файл `appsettings.json`

2. Найдите секцию `Gemini`:
```json
"Gemini": {
  "ApiKey": "YOUR_GEMINI_API_KEY_HERE"
}
```

3. Замените `YOUR_GEMINI_API_KEY_HERE` на ваш настоящий API ключ:
```json
"Gemini": {
  "ApiKey": "AIzaSyAbc123DefGhi456JklMno789PqrStu012"
}
```

## Безопасность

**ВАЖНО:** Не коммитьте API ключи в репозиторий!

### Использование User Secrets (рекомендуется для разработки)

```bash
dotnet user-secrets init
dotnet user-secrets set "Gemini:ApiKey" "ваш_api_ключ_здесь"
```

### Использование переменных окружения (для production)

```bash
export Gemini__ApiKey="ваш_api_ключ_здесь"
```

Или добавьте в `.env` файл (не забудьте добавить `.env` в `.gitignore`):
```
GEMINI__APIKEY=ваш_api_ключ_здесь
```

## Лимиты бесплатного tier

Gemini 1.5 Flash (используется в проекте):
- **Бесплатно**: 15 запросов в минуту
- **Бесплатно**: 1 миллион токенов в день
- **Бесплатно**: 1500 запросов в день

Это более чем достаточно для разработки и небольших проектов!

## Проверка работы

После настройки запустите проект:

```bash
dotnet run
```

Попробуйте один из AI endpoints:
- `POST /api/student/lessons/{lessonId}/ai/explain`
- `POST /api/student/lessons/{lessonId}/ai/ask`

## Troubleshooting

### Ошибка: "Gemini API ключ не найден в конфигурации"
- Проверьте, что вы правильно добавили ключ в `appsettings.json`
- Убедитесь, что нет опечаток в названии секции `Gemini`

### Ошибка 400 от API
- Проверьте, что ваш API ключ активен
- Убедитесь, что вы не превысили лимиты

### Ошибка 403 от API
- Проверьте, что API ключ правильный
- Убедитесь, что Google AI API включен для вашего проекта

## Полезные ссылки

- Google AI Studio: https://makersuite.google.com/
- Gemini API Documentation: https://ai.google.dev/docs
- Pricing: https://ai.google.dev/pricing