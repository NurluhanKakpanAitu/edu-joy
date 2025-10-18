# 📚 EduJoy API - Полная документация

## Базовый URL
```
http://localhost:5000/api
```

---

## 🔐 Аутентификация

Все защищенные эндпоинты требуют JWT токен в заголовке:
```
Authorization: Bearer {token}
```

---

# 1️⃣ АУТЕНТИФИКАЦИЯ (Auth)

## 1.1 Регистрация преподавателя

**POST** `/api/auth/register-teacher`

**Доступ:** Публичный

**Request Body:**
```json
{
  "fullName": "Иванов Иван Иванович",
  "email": "ivan.teacher@school.kz",
  "phone": "+77012345678",
  "organizationName": "Школа №1 Алматы",
  "password": "Teacher123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "ivan.teacher@school.kz",
  "role": "Teacher"
}
```

---

## 1.2 Регистрация родителя

**POST** `/api/auth/register-parent`

**Доступ:** Публичный

**Request Body:**
```json
{
  "fullName": "Петрова Мария Ивановна",
  "email": "petrova.maria@mail.kz",
  "phone": "+77019876543",
  "password": "Parent123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "petrova.maria@mail.kz",
  "role": "Parent"
}
```

---

## 1.3 Вход в систему

**POST** `/api/auth/login`

**Доступ:** Публичный

**Request Body:**
```json
{
  "email": "ivan.teacher@school.kz",
  "password": "Teacher123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "ivan.teacher@school.kz",
  "role": "Teacher"
}
```

---

## 1.4 Смена пароля

**POST** `/api/auth/change-password`

**Доступ:** Требуется авторизация (любая роль)

**Request Body:**
```json
{
  "currentPassword": "OldPassword123",
  "newPassword": "NewPassword456"
}
```

**Response (200 OK):**
```json
{
  "message": "Пароль успешно изменен"
}
```

---

# 2️⃣ ГРУППЫ (Groups) - Teacher

## 2.1 Создание группы

**POST** `/api/groups`

**Роль:** Teacher

**Request Body:**
```json
{
  "name": "Математика 5А",
  "description": "Углубленное изучение математики для 5 класса"
}
```

**Response (201 Created):**
```json
{
  "groupId": 1,
  "message": "Group successfully created"
}
```

---

## 2.2 Получение всех групп преподавателя

**GET** `/api/groups`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "groups": [
    {
      "groupId": 1,
      "name": "Математика 5А",
      "description": "Углубленное изучение математики",
      "studentsCount": 12,
      "createdAt": "2024-10-18T10:30:00Z"
    },
    {
      "groupId": 2,
      "name": "Физика 6Б",
      "description": "Основы физики",
      "studentsCount": 8,
      "createdAt": "2024-10-17T14:20:00Z"
    }
  ]
}
```

---

## 2.3 Получение конкретной группы

**GET** `/api/groups/{groupId}`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "groupId": 1,
  "name": "Математика 5А",
  "description": "Углубленное изучение математики",
  "studentsCount": 12,
  "createdAt": "2024-10-18T10:30:00Z"
}
```

---

## 2.4 Добавление ученика в группу

**POST** `/api/groups/{groupId}/students`

**Роль:** Teacher

**Request Body:**
```json
{
  "studentFullName": "Петров Петр Петрович",
  "birthDate": "2012-05-15",
  "parentFullName": "Петрова Мария Ивановна",
  "parentEmail": "petrova.maria@mail.kz",
  "parentPhone": "+77019876543",
  "classOrAge": "5А класс"
}
```

**Response (201 Created):**
```json
{
  "studentId": 10,
  "studentNickname": "petrov1234",
  "studentPassword": "Abc12345",
  "parentEmail": "petrova.maria@mail.kz",
  "parentPassword": "Xyz98765",
  "message": "Student and parent accounts created successfully. Credentials sent to parent's email."
}
```

---

## 2.5 Получение учеников группы

**GET** `/api/groups/{groupId}/students`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "groupId": 1,
  "groupName": "Математика 5А",
  "students": [
    {
      "studentId": 10,
      "fullName": "Петров Петр Петрович",
      "nickname": "petrov1234",
      "birthDate": "2012-05-15",
      "classOrAge": "5А класс",
      "parentName": "Петрова Мария Ивановна",
      "parentEmail": "petrova.maria@mail.kz",
      "createdAt": "2024-10-18T11:00:00Z"
    }
  ]
}
```

---

# 3️⃣ УРОКИ (Lessons)

## 3.1 Создание урока (Teacher)

**POST** `/api/lessons`

**Роль:** Teacher

**Request Body:**
```json
{
  "groupId": 1,
  "title": "Деление дробей",
  "description": "Повторение темы дробей. Изучим как делить дробь на дробь.",
  "type": "theory"
}
```

**Типы уроков:** `theory`, `practice`, `test`, `homework`

**Response (201 Created):**
```json
{
  "lessonId": 101,
  "message": "Lesson successfully created and assigned to the group"
}
```

---

## 3.2 Получение уроков группы (Teacher)

**GET** `/api/teacher/groups/{groupId}/lessons`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "groupId": 1,
  "groupName": "Математика 5А",
  "lessons": [
    {
      "lessonId": 102,
      "title": "Умножение дробей",
      "description": "Практика умножения",
      "type": "practice",
      "createdAt": "2024-10-18T12:00:00Z"
    },
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение темы дробей",
      "type": "theory",
      "createdAt": "2024-10-18T11:00:00Z"
    }
  ]
}
```

---

## 3.3 Получение уроков ученика (Student)

**GET** `/api/student/lessons`

**Роль:** Student

**Response (200 OK):**
```json
{
  "studentId": 10,
  "groupId": 1,
  "groupName": "Математика 5А",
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

---

## 3.4 Отметить урок как пройденный (Student)

**POST** `/api/student/lessons/{lessonId}/complete`

**Роль:** Student

**Response (200 OK):**
```json
{
  "lessonId": 101,
  "completed": true,
  "earnedPoints": 10,
  "totalPoints": 120,
  "newLevel": 2,
  "newBadge": "Усердный ученик",
  "message": "Lesson marked as completed"
}
```

**При повторной отметке:**
```json
{
  "lessonId": 101,
  "completed": true,
  "earnedPoints": 0,
  "totalPoints": 120,
  "newLevel": 2,
  "newBadge": null,
  "message": "Lesson was already marked as completed"
}
```

---

## 3.5 Получение уроков ребенка (Parent)

**GET** `/api/parent/students/{studentId}/lessons`

**Роль:** Parent

**Response (200 OK):**
```json
{
  "studentId": 10,
  "groupId": 1,
  "groupName": "Математика 5А",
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

---

# 4️⃣ ПРОГРЕСС (Progress)

## 4.1 Получение прогресса группы (Teacher)

**GET** `/api/teacher/groups/{groupId}/progress`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "groupId": 1,
  "groupName": "Математика 5А",
  "students": [
    {
      "studentId": 10,
      "studentName": "Петров Петр Петрович",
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
      "studentId": 11,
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

---

# 5️⃣ ГЕЙМИФИКАЦИЯ (Gamification)

## 5.1 Получение профиля ученика (Student)

**GET** `/api/student/profile`

**Роль:** Student

**Response (200 OK):**
```json
{
  "studentId": 10,
  "nickname": "petrov1234",
  "currentLevel": 2,
  "totalPoints": 120,
  "badges": [
    "Первый шаг",
    "Усердный ученик",
    "Мастер"
  ]
}
```

---

## 5.2 Получение профиля ребенка (Parent)

**GET** `/api/parent/students/{studentId}/profile`

**Роль:** Parent

**Response (200 OK):**
```json
{
  "studentId": 10,
  "studentName": "Петров Петр Петрович",
  "currentLevel": 2,
  "totalPoints": 120,
  "badges": [
    "Первый шаг",
    "Усердный ученик",
    "Мастер"
  ]
}
```

---

## 5.3 Получение геймификации группы (Teacher)

**GET** `/api/teacher/groups/{groupId}/gamification`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "groupId": 1,
  "groupName": "Математика 5А",
  "students": [
    {
      "studentId": 10,
      "studentName": "Петров Петр Петрович",
      "level": 2,
      "points": 120,
      "badgesCount": 3
    },
    {
      "studentId": 11,
      "studentName": "Иванова Мария",
      "level": 1,
      "points": 50,
      "badgesCount": 1
    }
  ]
}
```

**Примечание:** Ученики отсортированы по баллам (от большего к меньшему)

---

# 6️⃣ AI ПОМОЩНИК (AI Assistant)

## 6.1 Объяснение урока

**POST** `/api/student/lessons/{lessonId}/ai/explain`

**Роль:** Student

**Response (200 OK):**
```json
{
  "lessonId": 101,
  "explanation": "Деление дробей - это как делить пиццу! Представь, что у тебя есть половина пиццы (1/2), и ты хочешь разделить её на четверти (1/4). Чтобы это сделать, нужно перевернуть вторую дробь и умножить: 1/2 ÷ 1/4 = 1/2 × 4/1 = 4/2 = 2. Это значит, что в половине пиццы помещается 2 четверти!"
}
```

---

## 6.2 Задать вопрос по уроку

**POST** `/api/student/lessons/{lessonId}/ai/ask`

**Роль:** Student

**Request Body:**
```json
{
  "lessonId": 101,
  "question": "Как делить дробь на дробь?"
}
```

**Response (200 OK):**
```json
{
  "lessonId": 101,
  "answer": "Чтобы разделить дробь на дробь, нужно выполнить три простых шага:\n\n1. Оставь первую дробь как есть\n2. Переверни вторую дробь (числитель становится знаменателем и наоборот)\n3. Умножь первую дробь на перевернутую вторую\n\nНапример: 2/3 ÷ 4/5 = 2/3 × 5/4 = 10/12 = 5/6"
}
```

---

# 7️⃣ DASHBOARD (Главная страница)

## 7.1 Dashboard преподавателя

**GET** `/api/teacher/dashboard`

**Роль:** Teacher

**Response (200 OK):**
```json
{
  "totalGroups": 3,
  "totalStudents": 28,
  "groups": [
    {
      "groupId": 1,
      "groupName": "Математика 5А",
      "studentsCount": 12
    },
    {
      "groupId": 2,
      "groupName": "Физика 6Б",
      "studentsCount": 8
    },
    {
      "groupId": 3,
      "groupName": "Химия 7В",
      "studentsCount": 8
    }
  ]
}
```

---

## 7.2 Dashboard ученика

**GET** `/api/student/dashboard`

**Роль:** Student

**Response (200 OK):**
```json
{
  "studentId": 10,
  "studentName": "Петров Петр Петрович",
  "nickname": "petrov1234",
  "group": {
    "groupId": 1,
    "groupName": "Математика 5А",
    "teacherName": "Иванов Иван Иванович"
  },
  "lessons": []
}
```

---

## 7.3 Dashboard родителя

**GET** `/api/parent/dashboard`

**Роль:** Parent

**Response (200 OK):**
```json
{
  "parentId": 5,
  "parentName": "Петрова Мария Ивановна",
  "children": [
    {
      "studentId": 10,
      "studentName": "Петров Петр Петрович",
      "nickname": "petrov1234",
      "groupName": "Математика 5А",
      "teacherName": "Иванов Иван Иванович"
    },
    {
      "studentId": 11,
      "studentName": "Петров Алексей Петрович",
      "nickname": "petrov5678",
      "groupName": "Физика 6Б",
      "teacherName": "Сидоров Сидор Сидорович"
    }
  ]
}
```

---

# 8️⃣ РОДИТЕЛИ (Parents)

## 8.1 Получение списка детей

**GET** `/api/parents/my-children`

**Роль:** Parent

**Response (200 OK):**
```json
{
  "children": [
    {
      "studentId": 10,
      "fullName": "Петров Петр Петрович",
      "nickname": "petrov1234",
      "birthDate": "2012-05-15",
      "groupName": "Математика 5А",
      "teacherName": "Иванов Иван Иванович"
    }
  ]
}
```

---

## 8.2 Получение информации о конкретном ребенке

**GET** `/api/parents/my-children/{studentId}`

**Роль:** Parent

**Response (200 OK):**
```json
{
  "studentId": 10,
  "fullName": "Петров Петр Петрович",
  "nickname": "petrov1234",
  "birthDate": "2012-05-15",
  "classOrAge": "5А класс",
  "groupName": "Математика 5А",
  "teacherName": "Иванов Иван Иванович",
  "teacherEmail": "ivan.teacher@school.kz"
}
```

---

# 9️⃣ КОДЫ ОШИБОК

## 400 Bad Request
```json
{
  "message": "Validation failed",
  "errors": {
    "Email": ["Email is required"],
    "Password": ["Password must be at least 6 characters"]
  }
}
```

## 401 Unauthorized
```json
{
  "message": "Пользователь не авторизован"
}
```

## 403 Forbidden
```json
{
  "message": "Доступ запрещен"
}
```

## 404 Not Found
```json
{
  "message": "Профиль ученика не найден"
}
```

## 500 Internal Server Error
```json
{
  "message": "Не удалось получить ответ от AI. Попробуйте позже."
}
```

---

# 🔟 ПРИМЕРЫ ИНТЕГРАЦИИ

## Пример 1: Полный цикл работы учителя

### Шаг 1: Регистрация
```http
POST /api/auth/register-teacher
{
  "fullName": "Иванов Иван",
  "email": "ivan@school.kz",
  "password": "Teacher123",
  "phone": "+77012345678",
  "organizationName": "Школа №1"
}
```

### Шаг 2: Создание группы
```http
POST /api/groups
Authorization: Bearer {token}
{
  "name": "Математика 5А",
  "description": "Углубленная математика"
}
```

### Шаг 3: Добавление ученика
```http
POST /api/groups/1/students
Authorization: Bearer {token}
{
  "studentFullName": "Петров Петр",
  "birthDate": "2012-05-15",
  "parentFullName": "Петрова Мария",
  "parentEmail": "maria@mail.kz",
  "parentPhone": "+77019876543"
}
```

### Шаг 4: Создание урока
```http
POST /api/lessons
Authorization: Bearer {token}
{
  "groupId": 1,
  "title": "Деление дробей",
  "description": "Изучаем деление дробей",
  "type": "theory"
}
```

### Шаг 5: Просмотр прогресса
```http
GET /api/teacher/groups/1/progress
Authorization: Bearer {token}
```

---

## Пример 2: Полный цикл работы ученика

### Шаг 1: Вход (логин и пароль получены от учителя)
```http
POST /api/auth/login
{
  "email": "petrov1234",
  "password": "Abc12345"
}
```

### Шаг 2: Получение уроков
```http
GET /api/student/lessons
Authorization: Bearer {token}
```

### Шаг 3: Завершение урока
```http
POST /api/student/lessons/101/complete
Authorization: Bearer {token}
```
Ответ:
```json
{
  "earnedPoints": 10,
  "totalPoints": 10,
  "newLevel": 1,
  "newBadge": "Первый шаг"
}
```

### Шаг 4: Вопрос к AI
```http
POST /api/student/lessons/101/ai/ask
Authorization: Bearer {token}
{
  "lessonId": 101,
  "question": "Как делить дробь на дробь?"
}
```

### Шаг 5: Просмотр профиля
```http
GET /api/student/profile
Authorization: Bearer {token}
```

---

## Пример 3: Полный цикл работы родителя

### Шаг 1: Вход (логин и пароль получены на email)
```http
POST /api/auth/login
{
  "email": "maria@mail.kz",
  "password": "Xyz98765"
}
```

### Шаг 2: Просмотр детей
```http
GET /api/parent/dashboard
Authorization: Bearer {token}
```

### Шаг 3: Просмотр уроков ребенка
```http
GET /api/parent/students/10/lessons
Authorization: Bearer {token}
```

### Шаг 4: Просмотр геймификации ребенка
```http
GET /api/parent/students/10/profile
Authorization: Bearer {token}
```

---

# 🎯 СВОДНАЯ ТАБЛИЦА ЭНДПОИНТОВ

| Метод | Эндпоинт | Роль | Описание |
|-------|----------|------|----------|
| POST | `/api/auth/register-teacher` | Public | Регистрация учителя |
| POST | `/api/auth/register-parent` | Public | Регистрация родителя |
| POST | `/api/auth/login` | Public | Вход в систему |
| POST | `/api/auth/change-password` | Any | Смена пароля |
| POST | `/api/groups` | Teacher | Создание группы |
| GET | `/api/groups` | Teacher | Список групп |
| GET | `/api/groups/{id}` | Teacher | Информация о группе |
| POST | `/api/groups/{id}/students` | Teacher | Добавление ученика |
| GET | `/api/groups/{id}/students` | Teacher | Список учеников группы |
| POST | `/api/lessons` | Teacher | Создание урока |
| GET | `/api/teacher/groups/{id}/lessons` | Teacher | Уроки группы |
| GET | `/api/teacher/groups/{id}/progress` | Teacher | Прогресс группы |
| GET | `/api/teacher/groups/{id}/gamification` | Teacher | Геймификация группы |
| GET | `/api/teacher/dashboard` | Teacher | Dashboard учителя |
| GET | `/api/student/lessons` | Student | Уроки ученика |
| POST | `/api/student/lessons/{id}/complete` | Student | Отметить урок |
| GET | `/api/student/profile` | Student | Профиль ученика |
| GET | `/api/student/dashboard` | Student | Dashboard ученика |
| POST | `/api/student/lessons/{id}/ai/explain` | Student | AI объяснение |
| POST | `/api/student/lessons/{id}/ai/ask` | Student | Вопрос к AI |
| GET | `/api/parent/dashboard` | Parent | Dashboard родителя |
| GET | `/api/parent/students/{id}/lessons` | Parent | Уроки ребенка |
| GET | `/api/parent/students/{id}/profile` | Parent | Профиль ребенка |
| GET | `/api/parents/my-children` | Parent | Список детей |
| GET | `/api/parents/my-children/{id}` | Parent | Информация о ребенке |

---

**📝 Документация обновлена:** 18.10.2024  
**🔧 Версия API:** 1.0  
**🚀 Проект:** EduJoy Educational Platform
