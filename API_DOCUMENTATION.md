# API Документация EduJoy

Базовый URL: `/api`

## Оглавление
1. [Аутентификация](#аутентификация)
2. [Преподаватели](#преподаватели)
3. [Родители](#родители)
4. [Ученики](#ученики)
5. [Группы](#группы)
6. [Уроки](#уроки)
7. [AI Помощник](#ai-помощник)
8. [Типы данных](#типы-данных)

---

## Аутентификация

### POST `/api/auth/register-teacher`
Регистрация нового преподавателя

**Request Body:**
```json
{
  "fullName": "string",
  "email": "string",
  "password": "string",
  "phone": "string",
  "organizationName": "string"
}
```

**Success Response (200):**
```json
{
  "token": "string",
  "userId": "string",
  "email": "string",
  "role": "Teacher",
  "fullName": "string"
}
```

**Error Response (400):**
```json
{
  "message": "Пользователь с таким email уже существует"
}
```

---

### POST `/api/auth/login`
Вход в систему

**Request Body:**
```json
{
  "email": "string",      // для преподавателей и родителей - email, для учеников - nickname
  "password": "string"
}
```

**Success Response (200):**
```json
{
  "token": "string",
  "userId": "string",
  "email": "string",
  "role": "string",       // "Teacher" | "Parent" | "Student"
  "fullName": "string"
}
```

**Error Responses:**

401 Unauthorized:
```json
{
  "message": "Неверный логин или пароль"
}
```

401 Unauthorized (деактивированный аккаунт):
```json
{
  "message": "Ваш аккаунт деактивирован"
}
```

---

### POST `/api/auth/change-password`
Смена пароля (требуется авторизация)

**Headers:**
```
Authorization: Bearer {token}
```

**Request Body:**
```json
{
  "currentPassword": "string",
  "newPassword": "string"     // минимум 6 символов
}
```

**Success Response (200):**
```json
{
  "message": "Пароль успешно изменен"
}
```

**Error Response (400):**
```json
{
  "message": "Ошибка при смене пароля",
  "errors": []
}
```

---

## Преподаватели

### GET `/api/teacher/dashboard`
Получение данных дашборда преподавателя

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**Success Response (200):**
```json
{
  "totalGroups": 5,
  "totalStudents": 45,
  "groups": [
    {
      "groupId": 1,
      "groupName": "Группа 1А",
      "studentsCount": 10
    },
    {
      "groupId": 2,
      "groupName": "Группа 2Б",
      "studentsCount": 12
    }
  ]
}
```

**Error Responses:**

401 Unauthorized:
```json
{
  "message": "Пользователь не авторизован"
}
```

404 Not Found:
```json
{
  "message": "Профиль преподавателя не найден"
}
```

---

## Родители

### GET `/api/parents/my-children`
Получение списка детей родителя

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Parent

**Success Response (200):**
```json
[
  {
    "id": 1,
    "fullName": "Иванов Иван Иванович",
    "nickname": "ivan123",
    "birthDate": "2010-05-15T00:00:00Z",
    "classOrAge": "7 класс",
    "groupName": "Группа 1А",
    "parentFullName": "Иванова Мария Петровна",
    "parentEmail": "maria@example.com",
    "hasParent": true,
    "createdAt": "2025-01-15T10:30:00Z",
    "groupId": 1
  }
]
```

**Error Responses:**

401 Unauthorized:
```json
{
  "message": "Пользователь не авторизован"
}
```

404 Not Found:
```json
{
  "message": "Профиль родителя не найден"
}
```

---

### GET `/api/parents/my-children/{id}`
Получение информации о конкретном ребенке

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Parent

**URL Parameters:**
- `id` (integer) - ID ученика

**Success Response (200):**
```json
{
  "id": 1,
  "fullName": "Иванов Иван Иванович",
  "nickname": "ivan123",
  "birthDate": "2010-05-15T00:00:00Z",
  "classOrAge": "7 класс",
  "groupName": "Группа 1А",
  "parentFullName": "Иванова Мария Петровна",
  "parentEmail": "maria@example.com",
  "hasParent": true,
  "createdAt": "2025-01-15T10:30:00Z",
  "groupId": 1
}
```

**Error Responses:**

404 Not Found:
```json
{
  "message": "Ученик не найден или не является вашим ребенком"
}
```

---

### GET `/api/parent/dashboard`
Получение данных дашборда родителя

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Parent

**Success Response (200):**
```json
{
  "parentId": 1,
  "parentName": "Иванова Мария Петровна",
  "children": [
    {
      "studentId": 1,
      "studentName": "Иванов Иван Иванович",
      "nickname": "ivan123",
      "groupName": "Группа 1А",
      "teacherName": "Петров Петр Петрович"
    }
  ]
}
```

---

## Ученики

### GET `/api/student/dashboard`
Получение данных дашборда ученика

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Student

**Success Response (200):**
```json
{
  "studentId": 1,
  "studentName": "Иванов Иван Иванович",
  "nickname": "ivan123",
  "group": {
    "groupId": 1,
    "groupName": "Группа 1А",
    "teacherName": "Петров Петр Петрович"
  },
  "lessons": []
}
```

**Note:** Поле `group` может быть `null`, если ученик не привязан к группе.

---

## Группы

### POST `/api/groups`
Создание новой группы

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**Request Body:**
```json
{
  "name": "Группа 1А",
  "description": "Описание группы (опционально)"
}
```

**Success Response (201 Created):**
```json
{
  "id": 1,
  "name": "Группа 1А",
  "description": "Описание группы",
  "createdAt": "2025-01-15T10:30:00Z",
  "studentsCount": 0
}
```

**Error Response (404):**
```json
{
  "message": "Профиль преподавателя не найден"
}
```

---

### GET `/api/groups`
Получение списка всех групп преподавателя

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**Success Response (200):**
```json
[
  {
    "id": 1,
    "name": "Группа 1А",
    "description": "Описание группы",
    "createdAt": "2025-01-15T10:30:00Z",
    "studentsCount": 10
  },
  {
    "id": 2,
    "name": "Группа 2Б",
    "description": "Другая группа",
    "createdAt": "2025-01-16T11:00:00Z",
    "studentsCount": 12
  }
]
```

---

### GET `/api/groups/{id}`
Получение информации о конкретной группе

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**URL Parameters:**
- `id` (integer) - ID группы

**Success Response (200):**
```json
{
  "id": 1,
  "name": "Группа 1А",
  "description": "Описание группы",
  "createdAt": "2025-01-15T10:30:00Z",
  "studentsCount": 10
}
```

**Error Response (404):**
```json
{
  "message": "Группа не найдена"
}
```

---

### GET `/api/groups/{groupId}/students`
Получение списка учеников в группе

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**URL Parameters:**
- `groupId` (integer) - ID группы

**Success Response (200):**
```json
[
  {
    "id": 1,
    "fullName": "Иванов Иван Иванович",
    "nickname": "ivan123",
    "birthDate": "2010-05-15T00:00:00Z",
    "classOrAge": "7 класс",
    "groupName": "Группа 1А",
    "parentFullName": "Иванова Мария Петровна",
    "parentEmail": "maria@example.com",
    "hasParent": true,
    "createdAt": "2025-01-15T10:30:00Z",
    "groupId": 1
  }
]
```

**Error Response (404):**
```json
{
  "message": "Группа не найдена"
}
```

---

### POST `/api/groups/{groupId}/students`
Добавление ученика в группу (с автоматическим созданием учетных записей)

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**URL Parameters:**
- `groupId` (integer) - ID группы

**Request Body:**
```json
{
  "studentFullName": "Иванов Иван Иванович",
  "birthDate": "2010-05-15T00:00:00Z",
  "classOrAge": "7 класс",
  "parentFullName": "Иванова Мария Петровна",
  "parentEmail": "maria@example.com",
  "parentPhone": "+7 900 123 45 67"
}
```

**Success Response (201 Created):**

Для нового родителя:
```json
{
  "id": 1,
  "fullName": "Иванов Иван Иванович",
  "nickname": "ivan123",
  "password": "Abc12345",
  "parentId": 1,
  "parentFullName": "Иванова Мария Петровна",
  "parentEmail": "maria@example.com",
  "hasParent": true,
  "isNewParent": true,
  "message": "Учетные записи ученика и родителя успешно созданы. Email с данными для входа отправлен на адрес родителя."
}
```

Для существующего родителя:
```json
{
  "id": 2,
  "fullName": "Иванов Петр Иванович",
  "nickname": "petr456",
  "password": "Xyz67890",
  "parentId": 1,
  "parentFullName": "Иванова Мария Петровна",
  "parentEmail": "maria@example.com",
  "hasParent": true,
  "isNewParent": false,
  "message": "Ученик успешно добавлен к существующему родителю. Email с данными для входа ученика отправлен на адрес maria@example.com."
}
```

**Error Responses:**

404 Not Found:
```json
{
  "message": "Группа не найдена"
}
```

400 Bad Request (email занят не родителем):
```json
{
  "message": "Email занят пользователем, который не является родителем"
}
```

400 Bad Request (ошибка создания):
```json
{
  "message": "Ошибка при создании учетной записи родителя",
  "errors": []
}
```

500 Internal Server Error:
```json
{
  "message": "Не удалось сгенерировать уникальный nickname"
}
```

---

## Уроки

### POST `/api/lessons`
Создание нового урока и назначение его на группу

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**Request Body:**
```json
{
  "groupId": 12,
  "title": "Деление дробей",
  "description": "Повторение дробей и простые упражнения",
  "type": "theory"
}
```

**Validation:**
- `type` должен быть одним из: `theory`, `practice`, `test`, `homework`
- `title` - максимум 200 символов
- `description` - максимум 1000 символов

**Success Response (201 Created):**
```json
{
  "lessonId": 101,
  "message": "Lesson successfully created and assigned to the group"
}
```

**Error Responses:**

404 Not Found:
```json
{
  "message": "Группа не найдена или не принадлежит вам"
}
```

400 Bad Request:
```json
{
  "type": ["Тип урока должен быть: theory, practice, test или homework"]
}
```

---

### GET `/api/teacher/groups/{groupId}/lessons`
Получение списка уроков группы

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Teacher

**URL Parameters:**
- `groupId` (integer) - ID группы

**Success Response (200):**
```json
{
  "groupId": 12,
  "groupName": "5A Математика",
  "lessons": [
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение дробей и простые упражнения",
      "type": "theory",
      "createdAt": "2025-02-20T12:00:00Z"
    }
  ]
}
```

**Note:** Уроки сортируются по дате создания (новые первыми).

**Error Response (404):**
```json
{
  "message": "Группа не найдена или не принадлежит вам"
}
```

---

### GET `/api/student/lessons`
Получение списка уроков ученика

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Student

**Success Response (200):**
```json
{
  "studentId": 45,
  "groupId": 12,
  "groupName": "5A Математика",
  "lessons": [
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение дробей и простые упражнения",
      "type": "theory",
      "isCompleted": false
    }
  ]
}
```

**Note:**
- Возвращаются уроки группы ученика
- Поле `isCompleted` показывает, завершен ли урок учеником (в текущей версии всегда `false`)
- Если ученик не привязан к группе, возвращается пустой массив уроков

**Error Response (404):**
```json
{
  "message": "Профиль ученика не найден"
}
```

---

### GET `/api/parents/child/{studentId}/lessons`
Получение списка уроков ребенка

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Parent

**URL Parameters:**
- `studentId` (integer) - ID ученика (ребенка)

**Success Response (200):**
```json
{
  "studentId": 45,
  "studentName": "Алиев Арсен",
  "groupId": 12,
  "groupName": "5A Математика",
  "lessons": [
    {
      "lessonId": 101,
      "title": "Деление дробей",
      "description": "Повторение дробей и простые упражнения",
      "type": "theory",
      "createdAt": "2025-02-20T12:00:00Z"
    }
  ]
}
```

**Note:**
- Родитель может просматривать только уроки своих детей
- Если ребенок не привязан к группе, возвращается пустой массив уроков

**Error Responses:**

404 Not Found:
```json
{
  "message": "Ученик не найден или не является вашим ребенком"
}
```

401 Unauthorized:
```json
{
  "message": "Пользователь не авторизован"
}
```

---

## AI Помощник

AI Помощник доступен только для учеников (роль Student) и работает в контексте конкретного урока. Система использует Google Gemini AI для генерации упрощенных объяснений и ответов на вопросы учеников.

### POST `/api/student/lessons/{lessonId}/ai/explain`
Получить упрощенное объяснение темы урока от AI

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Student

**URL Parameters:**
- `lessonId` (integer) - ID урока

**Request Body:**
```json
{
  "lessonId": 101
}
```

**Success Response (200):**
```json
{
  "lessonId": 101,
  "explanation": "Упрощённое объяснение темы в доступной форме для ребенка. AI использует простые примеры из жизни и понятный язык."
}
```

**Принцип работы:**
- AI получает название урока, его тип и описание
- Генерирует объяснение простым языком для школьника
- Использует понятные примеры из жизни
- Избегает сложных терминов или объясняет их просто
- Ответ составляет 3-5 абзацев

**Error Responses:**

401 Unauthorized:
```json
{
  "message": "Пользователь не авторизован"
}
```

404 Not Found (урок не найден):
```json
{
  "message": "Урок не найден или не принадлежит вашей группе"
}
```

400 Bad Request (ученик не в группе):
```json
{
  "message": "Вы не привязаны к группе"
}
```

500 Internal Server Error:
```json
{
  "message": "Не удалось получить объяснение от AI. Попробуйте позже."
}
```

---

### POST `/api/student/lessons/{lessonId}/ai/ask`
Задать вопрос AI в контексте урока

**Headers:**
```
Authorization: Bearer {token}
```

**Role:** Student

**URL Parameters:**
- `lessonId` (integer) - ID урока

**Request Body:**
```json
{
  "lessonId": 101,
  "question": "Почему при делении дробей нужно переворачивать вторую дробь?"
}
```

**Validation:**
- `question` - минимум 3 символа
- `question` - максимум 500 символов
- `lessonId` в URL должен совпадать с `lessonId` в body

**Success Response (200):**
```json
{
  "lessonId": 101,
  "answer": "Вторую дробь переворачивают, потому что деление дробей заменяется умножением на обратную дробь. Это правило помогает сократить вычисления и упростить выражение. Давай рассмотрим пример..."
}
```

**Принцип работы:**
- AI анализирует вопрос в контексте урока
- Если вопрос связан с темой - дает подробный ответ
- Если вопрос не связан с темой - вежливо направляет обратно к теме урока
- Ответ составляет 2-4 абзаца
- Используется дружелюбный тон

**Пример ответа на вопрос вне темы:**
```json
{
  "lessonId": 101,
  "answer": "Этот вопрос выходит за рамки нашего урока. Давай обсудим тему: Деление дробей."
}
```

**Error Responses:**

400 Bad Request (пустой вопрос):
```json
{
  "question": ["Вопрос обязателен"]
}
```

400 Bad Request (несовпадение lessonId):
```json
{
  "message": "LessonId в URL и в теле запроса не совпадают"
}
```

403 Forbidden (доступ к чужому уроку):
```json
{
  "message": "Урок не найден или не принадлежит вашей группе"
}
```

500 Internal Server Error:
```json
{
  "message": "Не удалось получить ответ от AI. Попробуйте позже."
}
```

**Примечания:**
- AI работает только в рамках урока, к которому имеет доступ ученик
- Родители могут просматривать объяснения, но не могут задавать вопросы
- Каждый запрос обрабатывается независимо (нет истории диалога на backend)
- История чата должна храниться на фронтенде

---

## Типы данных

### AuthResponseDto
```typescript
interface AuthResponseDto {
  token: string;          // JWT токен
  userId: string;         // ID пользователя
  email: string;          // Email пользователя
  role: string;           // "Teacher" | "Parent" | "Student"
  fullName: string;       // Полное имя
}
```

### StudentResponseDto
```typescript
interface StudentResponseDto {
  id: number;
  fullName: string;
  nickname: string;
  birthDate: string;      // ISO 8601 format
  classOrAge: string | null;
  groupName: string | null;
  parentFullName: string | null;
  parentEmail: string | null;
  hasParent: boolean;
  createdAt: string;      // ISO 8601 format
  groupId: number;
}
```

### StudentCreatedResponseDto
```typescript
interface StudentCreatedResponseDto {
  id: number;
  fullName: string;
  nickname: string;
  password: string;       // Временный пароль для первого входа
  parentId: number;
  parentFullName: string;
  parentEmail: string;
  hasParent: boolean;
  isNewParent: boolean;   // true если родитель был создан вместе с учеником
  message: string;        // Описание результата операции
}
```

### GroupResponseDto
```typescript
interface GroupResponseDto {
  id: number;
  name: string;
  description: string;
  createdAt: string;      // ISO 8601 format
  studentsCount: number;
}
```

### TeacherDashboardDto
```typescript
interface TeacherDashboardDto {
  totalGroups: number;
  totalStudents: number;
  groups: TeacherGroupDto[];
}

interface TeacherGroupDto {
  groupId: number;
  groupName: string;
  studentsCount: number;
}
```

### ParentDashboardDto
```typescript
interface ParentDashboardDto {
  parentId: number;
  parentName: string;
  children: ParentChildDto[];
}

interface ParentChildDto {
  studentId: number;
  studentName: string;
  nickname: string;
  groupName: string | null;
  teacherName: string | null;
}
```

### StudentDashboardDto
```typescript
interface StudentDashboardDto {
  studentId: number;
  studentName: string;
  nickname: string;
  group: StudentGroupInfoDto | null;
  lessons: any[];         // Пока пустой массив
}

interface StudentGroupInfoDto {
  groupId: number;
  groupName: string;
  teacherName: string;
}
```

### Lesson DTOs

```typescript
// DTO для создания урока
interface CreateLessonDto {
  groupId: number;
  title: string;          // максимум 200 символов
  description: string;    // максимум 1000 символов
  type: "theory" | "practice" | "test" | "homework";
}

// DTO для ответа при создании урока
interface CreateLessonResponseDto {
  lessonId: number;
  message: string;
}

// DTO для урока (общий)
interface LessonDto {
  lessonId: number;
  title: string;
  description: string;
  type: string;
  createdAt: string;      // ISO 8601 format
}

// DTO для урока с информацией о выполнении (Student)
interface StudentLessonDto {
  lessonId: number;
  title: string;
  description: string;
  type: string;
  isCompleted: boolean;   // в текущей версии всегда false
}

// DTO для списка уроков группы (Teacher)
interface TeacherGroupLessonsDto {
  groupId: number;
  groupName: string;
  lessons: LessonDto[];
}

// DTO для списка уроков ученика (Student)
interface StudentLessonsDto {
  studentId: number;
  groupId: number;
  groupName: string;
  lessons: StudentLessonDto[];
}

// DTO для списка уроков ребенка (Parent)
interface ParentChildLessonsDto {
  studentId: number;
  studentName: string;
  groupId: number;
  groupName: string;
  lessons: LessonDto[];
}
```

---

## Коды ошибок

- **200 OK** - Успешный запрос
- **201 Created** - Ресурс успешно создан
- **400 Bad Request** - Неверные данные в запросе
- **401 Unauthorized** - Требуется авторизация или неверные учетные данные
- **403 Forbidden** - Недостаточно прав для выполнения операции
- **404 Not Found** - Ресурс не найден
- **500 Internal Server Error** - Внутренняя ошибка сервера

---

## Примечания

1. **Авторизация**: Все эндпоинты, кроме `/api/auth/*`, требуют JWT токен в заголовке `Authorization: Bearer {token}`

2. **Роли**:
   - `Teacher` - доступ к управлению группами и ученикам
   - `Parent` - доступ к информации о своих детях
   - `Student` - доступ к своему дашборду и урокам

3. **Формат дат**: Все даты возвращаются в формате ISO 8601 (например: `2025-01-15T10:30:00Z`)

4. **Email уведомления**: При создании новых учетных записей родителей и учеников автоматически отправляются email с учетными данными

5. **Генерация паролей**: Пароли генерируются автоматически при создании учеников и новых родителей. Пользователи могут изменить пароль через эндпоинт `/api/auth/change-password`

6. **Уникальность nickname**: Система автоматически генерирует уникальные nickname для учеников на основе их полного имени