# Документация API - Модуль фиксации выполнения уроков

## Описание
Модуль позволяет ученикам отмечать уроки как пройденные, а родителям и преподавателям - просматривать прогресс выполнения.

## Роли и разрешения

| Роль     | Возможности                                    |
|----------|-----------------------------------------------|
| Student  | Отмечает урок как "пройден"                   |
| Parent   | Только просматривает статус выполнения        |
| Teacher  | Просматривает статус учеников группы          |

---

## 1. Создание урока (Teacher)

**Endpoint:** `POST /api/lessons`

**Авторизация:** Bearer Token (роль Teacher)

**Request:**
```json
{
  "groupId": 1,
  "title": "Деление дробей",
  "description": "Повторение темы дробей",
  "type": "theory"
}
```

**Типы уроков:**
- `theory` - теория
- `practice` - практика
- `test` - тест
- `homework` - домашнее задание

**Response (201 Created):**
```json
{
  "lessonId": 101,
  "message": "Lesson successfully created and assigned to the group"
}
```

**Возможные ошибки:**
- `401 Unauthorized` - нет токена или токен недействителен
- `404 Not Found` - группа не найдена или не принадлежит преподавателю

---

## 2. Получение уроков группы (Teacher)

**Endpoint:** `GET /api/teacher/groups/{groupId}/lessons`

**Авторизация:** Bearer Token (роль Teacher)

**Response (200 OK):**
```json
{
  "groupId": 1,
  "groupName": "5A Математика",
  "lessons": [
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение темы дробей",
      "type": "theory",
      "createdAt": "2024-10-18T12:00:00Z"
    }
  ]
}
```

---

## 3. Получение уроков ученика (Student)

**Endpoint:** `GET /api/student/lessons`

**Авторизация:** Bearer Token (роль Student)

**Response (200 OK):**
```json
{
  "studentId": 45,
  "groupId": 12,
  "groupName": "5A Математика",
  "lessons": [
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение темы дробей",
      "type": "theory",
      "isCompleted": true
    },
    {
      "lessonId": 102,
      "title": "Умножение дробей",
      "description": "Практика умножения",
      "type": "practice",
      "isCompleted": false
    }
  ]
}
```

**Примечание:** 
- `isCompleted` показывает, завершил ли ученик данный урок
- Уроки сортируются по дате создания (новые первыми)

---

## 4. Отметка урока как пройденного (Student)

**Endpoint:** `POST /api/student/lessons/{lessonId}/complete`

**Авторизация:** Bearer Token (роль Student)

**Request:** Без тела запроса (lessonId передается в URL)

**Response (200 OK):**
```json
{
  "lessonId": 101,
  "completed": true,
  "message": "Lesson marked as completed"
}
```

**При повторной отметке:**
```json
{
  "lessonId": 101,
  "completed": true,
  "message": "Lesson was already marked as completed"
}
```

**Возможные ошибки:**
- `400 Bad Request` - ученик не привязан к группе
- `404 Not Found` - урок не найден или не принадлежит группе ученика
- `401 Unauthorized` - нет токена или токен недействителен

---

## 5. Получение прогресса группы (Teacher)

**Endpoint:** `GET /api/teacher/groups/{groupId}/progress`

**Авторизация:** Bearer Token (роль Teacher)

**Response (200 OK):**
```json
{
  "groupId": 12,
  "groupName": "5A Математика",
  "students": [
    {
      "studentId": 45,
      "studentName": "Алиев Арсен",
      "completedLessons": [
        {
          "lessonId": 101,
          "title": "Деление дробей"
        },
        {
          "lessonId": 102,
          "title": "Умножение дробей"
        }
      ]
    },
    {
      "studentId": 46,
      "studentName": "Иванова Мария",
      "completedLessons": [
        {
          "lessonId": 101,
          "title": "Деление дробей"
        }
      ]
    }
  ]
}
```

**Примечание:**
- Ученики сортируются по имени (алфавитный порядок)
- Показываются только завершенные уроки каждого ученика
- Для подсчета "1/5 уроков" нужно сравнить длину `completedLessons` с общим количеством уроков группы

---

## 6. Получение уроков ребенка (Parent)

**Endpoint:** `GET /api/parent/students/{studentId}/lessons`

**Авторизация:** Bearer Token (роль Parent)

**Response (200 OK):**
```json
{
  "studentId": 45,
  "groupId": 12,
  "groupName": "5A Математика",
  "lessons": [
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение темы дробей",
      "type": "theory",
      "isCompleted": true
    },
    {
      "lessonId": 102,
      "title": "Умножение дробей",
      "description": "Практика умножения",
      "type": "practice",
      "isCompleted": false
    }
  ]
}
```

**Возможные ошибки:**
- `404 Not Found` - ученик не найден или не является ребенком родителя
- `401 Unauthorized` - нет токена или токен недействителен

**Примечание:**
- Родитель может просматривать прогресс только своих детей
- Формат ответа идентичен эндпоинту для ученика
- Родитель НЕ может отмечать уроки как пройденные

---

## Правила и ограничения

| Правило                  | Описание                                                  |
|--------------------------|-----------------------------------------------------------|
| Повторная отметка        | Если урок уже пройден, повторная отметка возвращает успех |
| Сброс прогресса          | Недоступен в MVP                                          |
| Частичное выполнение     | Нет - урок либо пройден (1), либо нет (0)                |
| Уникальность             | Один ученик не может отметить один урок дважды (БД)       |

---

## Примеры использования

### Сценарий 1: Ученик выполняет урок

1. Ученик получает список уроков: `GET /api/student/lessons`
2. Видит урок с `isCompleted: false`
3. Завершает урок: `POST /api/student/lessons/101/complete`
4. Получает подтверждение: `{ "completed": true, "message": "Lesson marked as completed" }`

### Сценарий 2: Родитель проверяет прогресс

1. Родитель получает список детей: `GET /api/parent/dashboard`
2. Выбирает ребенка и получает его уроки: `GET /api/parent/students/45/lessons`
3. Видит статус каждого урока (`isCompleted: true/false`)

### Сценарий 3: Преподаватель проверяет прогресс группы

1. Преподаватель получает прогресс: `GET /api/teacher/groups/12/progress`
2. Видит список учеников с завершенными уроками
3. Подсчитывает прогресс: "Арсен — 2/5 уроков"

---

## База данных

### Таблица LessonCompletions

```sql
CREATE TABLE "LessonCompletions" (
    "Id" SERIAL PRIMARY KEY,
    "StudentId" INTEGER NOT NULL,
    "LessonId" INTEGER NOT NULL,
    "CompletedAt" TIMESTAMP WITH TIME ZONE NOT NULL,
    CONSTRAINT "FK_LessonCompletions_Students" 
        FOREIGN KEY ("StudentId") REFERENCES "Students" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_LessonCompletions_Lessons" 
        FOREIGN KEY ("LessonId") REFERENCES "Lessons" ("Id") ON DELETE CASCADE
);

-- Уникальный индекс: ученик не может отметить урок дважды
CREATE UNIQUE INDEX "IX_LessonCompletions_StudentId_LessonId" 
    ON "LessonCompletions" ("StudentId", "LessonId");
```

---

## Расширения для будущих версий

1. **Временные метрики:**
   - Время начала урока
   - Время завершения
   - Затраченное время

2. **Оценки:**
   - Оценка за урок
   - Комментарии преподавателя

3. **Частичное выполнение:**
   - Процент выполнения (0-100%)
   - Прогресс по разделам урока

4. **Сброс прогресса:**
   - Возможность отменить выполнение
   - История изменений статуса
