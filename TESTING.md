# Руководство по тестированию TODO List API

## Запуск приложения

1. Откройте терминал в папке проекта
2. Выполните команду:
```bash
dotnet run
```

3. Приложение запустится на `http://localhost:5249`
4. Swagger UI доступен по адресу: `http://localhost:5249/docs`

## Тестирование через Swagger UI

### 1. Регистрация пользователя

1. Откройте `http://localhost:5249/docs`
2. Найдите раздел **Auth**
3. Раскройте `POST /auth/register`
4. Нажмите **Try it out**
5. Введите данные:
```json
{
  "email": "student@example.com",
  "password": "password123"
}
```
6. Нажмите **Execute**
7. Скопируйте значение `token` из ответа

### 2. Авторизация

1. В верхней части Swagger UI нажмите кнопку **Authorize** 🔓
2. Введите: `Bearer ВАШ_ТОКЕН` (где ВАШ_ТОКЕН - скопированный токен)
3. Нажмите **Authorize**, затем **Close**

### 3. Создание задачи

1. Найдите раздел **Tasks**
2. Раскройте `POST /tasks`
3. Нажмите **Try it out**
4. Введите данные задачи:
```json
{
  "title": "Домашнее задание по математике",
  "description": "Решить задачи 1-10",
  "deadline": "2025-12-15T23:59:59Z",
  "subject": "Математика",
  "type": "homework",
  "status": "pending",
  "comments": "Важно!"
}
```
5. Нажмите **Execute**

### 4. Получение всех задач

1. Раскройте `GET /tasks`
2. Нажмите **Try it out**
3. Можете указать параметры пагинации:
   - `page`: 1
   - `limit`: 20
   - `sortBy`: deadline
   - `order`: asc
4. Нажмите **Execute**

### 5. Поиск задач

1. Раскройте `GET /tasks/search`
2. Нажмите **Try it out**
3. В поле `q` введите ключевое слово: "математика"
4. Нажмите **Execute**

### 6. Обновление задачи

**Полное обновление (PUT):**
1. Раскройте `PUT /tasks/{id}`
2. Введите ID задачи (например, 1)
3. Обновите данные задачи
4. Нажмите **Execute**

**Частичное обновление (PATCH):**
1. Раскройте `PATCH /tasks/{id}`
2. Введите ID задачи
3. Укажите только поля для изменения:
```json
{
  "status": "completed"
}
```
4. Нажмите **Execute**

### 7. Удаление задачи

1. Раскройте `DELETE /tasks/{id}`
2. Введите ID задачи
3. Нажмите **Execute**

## Тестирование через VS Code REST Client

Если у вас установлено расширение REST Client для VS Code:

1. Откройте файл `todo-project-b.http`
2. Нажмите на ссылку **Send Request** над каждым запросом
3. Запросы выполняются последовательно:
   - Сначала зарегистрируйтесь
   - Затем войдите (токен сохранится автоматически)
   - Используйте токен для остальных запросов

## Тестирование через curl

### Регистрация
```bash
curl -X POST http://localhost:5249/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"student@example.com","password":"password123"}'
```

### Вход
```bash
curl -X POST http://localhost:5249/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"student@example.com","password":"password123"}'
```

Скопируйте токен из ответа и используйте его в следующих запросах.

### Создание задачи
```bash
curl -X POST http://localhost:5249/tasks \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer ВАШ_ТОКЕН" \
  -d '{
    "title":"Домашнее задание",
    "description":"Решить задачи",
    "deadline":"2025-12-15T23:59:59Z",
    "subject":"Математика",
    "type":"homework",
    "status":"pending",
    "comments":"Важно"
  }'
```

### Получение всех задач
```bash
curl -X GET http://localhost:5249/tasks \
  -H "Authorization: Bearer ВАШ_ТОКЕН"
```

### Поиск
```bash
curl -X GET "http://localhost:5249/tasks/search?q=математика" \
  -H "Authorization: Bearer ВАШ_ТОКЕН"
```

## Создание администратора

1. Зарегистрируйте обычного пользователя
2. Откройте базу данных `todo.db` (например, с помощью DB Browser for SQLite)
3. В таблице `Users` найдите вашего пользователя
4. Установите поле `IsAdmin` в значение `1` (true)
5. Войдите заново - теперь у вас есть доступ к админским эндпоинтам

## Проверка здоровья API

Простой GET запрос без авторизации:
```
GET http://localhost:5249/health
```

## Типы задач

- **homework** - Домашнее задание
- **essay** - Эссе
- **practical** - Практическая работа
- **exam** - Экзамен
- **project** - Проект
- **presentation** - Презентация
- **lab** - Лабораторная работа

## Статусы задач

- **pending** - Ожидает выполнения
- **in-progress** - В процессе
- **completed** - Выполнено
- **cancelled** - Отменено

## Предметы (примеры)

- Математика
- История
- Физика
- Химия
- Биология
- Литература
- Английский язык
- Информатика
- География

## Структура базы данных

База данных SQLite создается автоматически при первом запуске:
- Файл: `todo.db`
- Таблицы: `Users`, `Tasks`

Для просмотра данных используйте:
- DB Browser for SQLite
- SQLite Studio
- Расширение SQLite для VS Code
