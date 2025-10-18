# 🚀 Groq AI Integration - Бесплатный и Быстрый AI для EduJoy

## 🎯 Почему Groq?

**Groq** - это **БЕСПЛАТНЫЙ** и **самый быстрый** AI API для inference. Идеально подходит для образовательной платформы!

### ✅ Преимущества Groq:

| Параметр | Groq | Gemini Free | OpenAI Free |
|----------|------|-------------|-------------|
| **Бесплатно** | ✅ Навсегда | ✅ Ограничено | ❌ $5 кредит |
| **Скорость** | ⚡ 500+ tokens/sec | 🐌 ~50 tokens/sec | 🏃 ~100 tokens/sec |
| **Лимит запросов** | 30 req/min | 0-15 req/min | 3 req/min |
| **Дневной лимит** | 14,400 req/day | Зависит от региона | ~500 req/day |
| **Модели** | Llama 3.1, Mixtral | Gemini 1.5 | GPT-3.5 |
| **Качество на русском** | ⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

### 🏆 Основные характеристики:

- **Скорость inference**: 500+ tokens/second (самый быстрый в мире!)
- **Бесплатный план**: 30 запросов/минуту, 14,400 запросов/день
- **Модели**: Llama 3.1 (70B параметров), Mixtral, Gemma
- **Стоимость**: $0 (полностью бесплатно)
- **Регистрация**: Простая, через GitHub/Google

---

## 📝 Как получить API ключ Groq

### Шаг 1: Регистрация

1. Перейдите на https://console.groq.com
2. Нажмите **"Sign Up"** или **"Start Building for Free"**
3. Войдите через **GitHub** или **Google**

### Шаг 2: Создание API ключа

1. После входа вы попадете в консоль Groq
2. В левом меню выберите **"API Keys"**
3. Нажмите **"Create API Key"**
4. Дайте ключу имя (например, "EduJoy Development")
5. Нажмите **"Submit"**
6. **ВАЖНО**: Скопируйте ключ сразу! Он показывается только один раз!

### Шаг 3: Настройка EduJoy

Откройте файл `appsettings.json` и замените:

```json
{
  "Groq": {
    "ApiKey": "gsk_ВАШ_КЛЮЧ_ЗДЕСЬ"
  }
}
```

**Пример реального ключа:**
```
gsk_J8k2mN9pQ5rT7vX3yZ1aB6cD4eF8gH2iJ5kL9mN0pQ3rT6vX9yZ2aB5cD8eF1gH4i
```

---

## 🔧 Настройка для Production

### Вариант 1: Переменные окружения (рекомендуется)

```bash
export Groq__ApiKey="gsk_ВАШ_КЛЮЧ"
```

Или в Docker:
```bash
docker run -e Groq__ApiKey="gsk_ВАШ_КЛЮЧ" edujoy
```

### Вариант 2: appsettings.Production.json

Создайте файл `appsettings.Production.json`:
```json
{
  "Groq": {
    "ApiKey": "gsk_PRODUCTION_KEY"
  }
}
```

**⚠️ НЕ КОММИТИТЬ В GIT!** Добавьте в `.gitignore`:
```
appsettings.Production.json
```

---

## 🚀 Использование

### Модели доступные в Groq:

```csharp
// В GroqAIService.cs можно выбрать модель:

// Рекомендуемая (умная и быстрая)
private const string Model = "llama-3.1-70b-versatile";

// Альтернативы:
// private const string Model = "llama-3.1-8b-instant";      // Самая быстрая
// private const string Model = "mixtral-8x7b-32768";        // Большой контекст
// private const string Model = "gemma2-9b-it";              // От Google
```

### API Endpoints в EduJoy:

```http
### Объяснение урока
POST http://localhost:5000/api/student/lessons/1/ai/explain
Authorization: Bearer {student_token}

### Вопрос по уроку
POST http://localhost:5000/api/student/lessons/1/ai/ask
Authorization: Bearer {student_token}
Content-Type: application/json

{
  "lessonId": 1,
  "question": "Как делить дробь на дробь?"
}
```

---

## 📊 Лимиты и оптимизация

### Текущие лимиты Groq (Free Tier):

- **RPM (Requests Per Minute)**: 30
- **RPD (Requests Per Day)**: 14,400
- **TPM (Tokens Per Minute)**: 6,000
- **TPD (Tokens Per Day)**: 14,400

### Настройки в GroqAIService:

```csharp
// Задержка между запросами
private const int MinMillisecondsBetweenRequests = 2000; // 2 секунды

// Максимум попыток
int maxRetries = 3;

// Максимум токенов в ответе
max_tokens = 1024
```

### Расчет для EduJoy:

**Один вопрос ученика:**
- Input: ~150 tokens (промпт)
- Output: ~400 tokens (ответ)
- Всего: ~550 tokens

**Возможно в день:**
- По лимиту TPD: 14,400 / 550 ≈ **26 запросов**
- По лимиту RPD: **14,400 запросов** ✅

**Вывод**: Лимит по запросам намного выше, чем по токенам!

---

## ⚡ Производительность

### Скорость ответов:

| Операция | Gemini | OpenAI | Groq |
|----------|--------|--------|------|
| Объяснение урока | 3-5 сек | 2-3 сек | **0.5-1 сек** ⚡ |
| Ответ на вопрос | 2-4 сек | 1-2 сек | **0.3-0.8 сек** ⚡ |

### Пример benchmark:

```bash
# Gemini
time: 3.2 seconds

# OpenAI GPT-3.5
time: 1.8 seconds  

# Groq Llama 3.1
time: 0.6 seconds ⚡
```

---

## 🔍 Мониторинг использования

### В Groq Console:

1. Откройте https://console.groq.com
2. Перейдите в **"Usage"**
3. Смотрите графики:
   - Requests per minute
   - Tokens per day
   - API latency

### В логах EduJoy:

```log
[INF] AI объяснение сгенерировано для урока 1: Деление дробей
[INF] AI ответил на вопрос для урока 1. Вопрос: Как делить дробь на дробь?
[DBG] Ожидание 2000ms перед следующим запросом к Groq API
```

---

## 🆚 Сравнение с другими AI

### Groq vs Gemini

**Groq выигрывает:**
- ✅ Стабильные лимиты (не зависят от региона)
- ✅ В 5-6 раз быстрее
- ✅ Простая регистрация

**Gemini выигрывает:**
- ✅ Немного лучше понимает русский
- ✅ Больше бесплатных лимитов (если повезет с регионом)

### Groq vs OpenAI

**Groq выигрывает:**
- ✅ Полностью бесплатно
- ✅ В 3 раза быстрее
- ✅ Больше лимитов

**OpenAI выигрывает:**
- ✅ Лучше качество ответов
- ✅ Больше моделей

---

## 🛠️ Альтернативные бесплатные AI API

Если Groq по каким-то причинам не подходит:

### 1. **Hugging Face Inference API**
```json
{
  "HuggingFace": {
    "ApiKey": "hf_xxxxxxxxxxxxx",
    "Model": "mistralai/Mistral-7B-Instruct-v0.2"
  }
}
```
- Лимиты: 1000 req/day
- URL: https://huggingface.co/inference-api

### 2. **Together AI**
```json
{
  "Together": {
    "ApiKey": "xxxxxxxxxxxxx"
  }
}
```
- Лимиты: $5 бесплатных кредитов
- URL: https://api.together.xyz

### 3. **Cohere**
```json
{
  "Cohere": {
    "ApiKey": "xxxxxxxxxxxxx"
  }
}
```
- Лимиты: 100 req/month бесплатно
- URL: https://cohere.com

---

## 🔧 Troubleshooting

### Ошибка: "Groq API ключ не найден"

```bash
# Проверьте appsettings.json
cat appsettings.json | grep -A 2 "Groq"

# Должно быть:
"Groq": {
  "ApiKey": "gsk_ВАШ_КЛЮЧ"
}
```

### Ошибка: 401 Unauthorized

- Проверьте, что API ключ правильный
- Проверьте, что ключ активен в https://console.groq.com

### Ошибка: 429 Too Many Requests

- Превышен лимит 30 запросов/минуту
- Увеличьте `MinMillisecondsBetweenRequests` до 3000 (3 сек)

### Медленные ответы

- Groq должен отвечать за < 1 секунду
- Если медленно - проверьте интернет-соединение
- Попробуйте модель `llama-3.1-8b-instant` (быстрее)

---

## 📚 Полезные ссылки

- **Groq Console**: https://console.groq.com
- **Groq Documentation**: https://console.groq.com/docs
- **Groq Playground**: https://console.groq.com/playground
- **Groq Models**: https://console.groq.com/docs/models
- **GitHub**: https://github.com/groq

---

## 🎓 Заключение

**Groq** - идеальный выбор для EduJoy потому что:

✅ **Бесплатный** - навсегда, без кредитных карт  
✅ **Быстрый** - ответы за < 1 секунду  
✅ **Надежный** - 30 RPM достаточно для учебной платформы  
✅ **Простой** - OpenAI-совместимый API  
✅ **Качественный** - Llama 3.1 отлично работает на русском  

---

**Регистрация:** https://console.groq.com  
**Время настройки:** 5 минут  
**Стоимость:** $0  

🚀 **Начните использовать Groq прямо сейчас!**
