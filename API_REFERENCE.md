# TODO List API - Справочник эндпоинтов

## 📋 Базовый URL
```
http://localhost:5249
```

## 🔐 AUTH / USERS

### Регистрация
```http
POST /auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}
```
**Ответы:**
- `201` - Пользователь создан, возвращается токен
- `400` - Email уже существует

---

### Вход
```http
POST /auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "password123"
}
```
**Ответы:**
- `200` - Успешная авторизация, возвращается JWT токен
- `401` - Неверные credentials

**Ответ:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "isAdmin": false
  }
}
```

---

### Получить данные текущего пользователя
```http
GET /auth/me
Authorization: Bearer {token}
```
**Ответы:**
- `200` - Данные пользователя
- `401` - Не авторизован

---

## 📝 TASKS (CRUD + Search)

> ⚠️ Все эндпоинты требуют авторизацию: `Authorization: Bearer {token}`

### Создать задачу
```http
POST /tasks
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Домашнее задание по математике",
  "description": "Решить задачи 1-10 на странице 45",
  "deadline": "2025-12-15T23:59:59Z",
  "subject": "Математика",
  "type": "homework",
  "status": "pending",
  "comments": "Не забыть про задачу 7"
}
```
**Ответы:**
- `201` - Задача создана
- `400` - Неверные поля
- `401` - Не авторизован

**Типы задач:** `homework`, `essay`, `practical`, `exam`, `project`, `presentation`, `lab`

**Статусы:** `pending`, `in-progress`, `completed`, `cancelled`

---

### Получить все задачи
```http
GET /tasks?page=1&limit=20&sortBy=deadline&order=asc
Authorization: Bearer {token}
```
**Query параметры:**
- `page` (опционально) - Номер страницы (по умолчанию: 1)
- `limit` (опционально) - Количество записей (по умолчанию: 20)
- `sortBy` (опционально) - Поле сортировки: `deadline`, `title`
- `order` (опционально) - Порядок: `asc`, `desc`

**Ответ:** Массив задач пользователя

---

### Получить задачу по ID
```http
GET /tasks/{id}
Authorization: Bearer {token}
```
**Ответы:**
- `200` - Задача найдена
- `404` - Задача не найдена

---

### Обновить задачу (полное обновление)
```http
PUT /tasks/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Обновленное название",
  "description": "Обновленное описание",
  "deadline": "2025-12-20T23:59:59Z",
  "subject": "Математика",
  "type": "homework",
  "status": "in-progress",
  "comments": "Новый комментарий"
}
```
**Ответы:**
- `200` - Задача обновлена
- `403` - Доступ запрещен (чужая задача)
- `404` - Задача не найдена

---

### Частично обновить задачу
```http
PATCH /tasks/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "completed",
  "comments": "Выполнено!"
}
```
Можно отправить только те поля, которые нужно изменить.

**Ответы:**
- `200` - Задача обновлена
- `403` - Доступ запрещен
- `404` - Задача не найдена

---

### Удалить задачу
```http
DELETE /tasks/{id}
Authorization: Bearer {token}
```
**Ответы:**
- `204` - Задача удалена
- `403` - Доступ запрещен
- `404` - Задача не найдена

---

### Поиск задач
```http
GET /tasks/search?q=математика
Authorization: Bearer {token}
```
Поиск выполняется по всем текстовым полям:
- title
- description
- comments
- subject
- type
- status

**Ответ:** Массив найденных задач

---

## 🧑‍💼 ADMIN

> ⚠️ Требуется роль Admin

### Получить всех пользователей
```http
GET /admin/users
Authorization: Bearer {adminToken}
```
**Ответ:** Массив всех пользователей системы

---

### Удалить пользователя
```http
DELETE /admin/users/{id}
Authorization: Bearer {adminToken}
```
**Ответы:**
- `204` - Пользователь удален
- `404` - Пользователь не найден

---

## 🔧 SYSTEM

### Проверка работоспособности
```http
GET /health
```
Не требует авторизации.

**Ответ:**
```json
{
  "status": "healthy",
  "timestamp": "2025-12-04T12:00:00Z",
  "service": "TODO API"
}
```

---

### Документация API (Swagger)
```
GET /docs
```
Открывает интерактивную документацию Swagger UI.

---

## 📊 Структура ответа Task

```json
{
  "id": 1,
  "title": "Домашнее задание по математике",
  "description": "Решить задачи 1-10",
  "deadline": "2025-12-15T23:59:59Z",
  "subject": "Математика",
  "type": "homework",
  "status": "pending",
  "comments": "Важно!",
  "createdAt": "2025-12-04T10:00:00Z",
  "updatedAt": "2025-12-04T10:00:00Z",
  "userId": 1
}
```

---

## 🔑 Авторизация

Все защищенные эндпоинты требуют JWT токен в заголовке:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

Токен получается при регистрации или входе и действителен 7 дней.

---

## 🎯 Примеры использования

### 1. Полный flow создания задачи

```bash
# 1. Регистрация
curl -X POST http://localhost:5249/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"student@example.com","password":"pass123"}'

# 2. Вход (получаем token)
curl -X POST http://localhost:5249/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"student@example.com","password":"pass123"}'

# 3. Создаем задачу (используем token из шага 2)
curl -X POST http://localhost:5249/tasks \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title":"Математика ДЗ",
    "description":"Стр. 45",
    "deadline":"2025-12-15T23:59:59Z",
    "subject":"Математика",
    "type":"homework",
    "status":"pending",
    "comments":""
  }'

# 4. Получаем все задачи
curl -X GET http://localhost:5249/tasks \
  -H "Authorization: Bearer YOUR_TOKEN"
```

---

## ⚠️ Коды ошибок

| Код | Описание |
|-----|----------|
| 200 | OK - Успешный запрос |
| 201 | Created - Ресурс создан |
| 204 | No Content - Удаление успешно |
| 400 | Bad Request - Неверные данные |
| 401 | Unauthorized - Требуется авторизация |
| 403 | Forbidden - Доступ запрещен |
| 404 | Not Found - Ресурс не найден |
| 500 | Internal Server Error - Ошибка сервера |

---

## 📚 Дополнительная информация

- **Swagger UI:** http://localhost:5249/docs
- **База данных:** SQLite (файл `todo.db`)
- **Формат дат:** ISO 8601 (например: `2025-12-15T23:59:59Z`)
- **Кодировка:** UTF-8

---

## 🚀 Быстрый старт

1. Запустите приложение: `dotnet run`
2. Откройте Swagger: http://localhost:5249/docs
3. Зарегистрируйтесь: `POST /auth/register`
4. Скопируйте токен из ответа
5. Нажмите кнопку **Authorize** в Swagger
6. Вставьте: `Bearer ВАШ_ТОКЕН`
7. Создайте задачу: `POST /tasks`
8. Готово! 🎉
