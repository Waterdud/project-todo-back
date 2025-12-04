# Структура проекта TODO List API

## Архитектура

Проект построен на основе **чистой архитектуры** с разделением на слои:

```
todo-project-b/
├── Controllers/          # API контроллеры (слой представления)
├── Models/              # Модели данных (сущности)
├── DTOs/                # Data Transfer Objects (объекты передачи данных)
├── Services/            # Бизнес-логика и сервисы
├── Data/                # Контекст базы данных
├── Properties/          # Настройки запуска
└── Program.cs           # Точка входа приложения
```

## Описание компонентов

### Controllers (Контроллеры)

**AuthController.cs**
- `POST /auth/register` - Регистрация нового пользователя
- `POST /auth/login` - Вход в систему
- `GET /auth/me` - Получение данных текущего пользователя

**TasksController.cs**
- `POST /tasks` - Создание задачи
- `GET /tasks` - Получение всех задач с пагинацией
- `GET /tasks/{id}` - Получение задачи по ID
- `PUT /tasks/{id}` - Полное обновление задачи
- `PATCH /tasks/{id}` - Частичное обновление задачи
- `DELETE /tasks/{id}` - Удаление задачи
- `GET /tasks/search` - Поиск задач по ключевому слову

**AdminController.cs**
- `GET /admin/users` - Получение всех пользователей (только админ)
- `DELETE /admin/users/{id}` - Удаление пользователя (только админ)

**HealthController.cs**
- `GET /health` - Проверка работоспособности API

### Models (Модели)

**User.cs**
```csharp
- Id: int
- Email: string
- PasswordHash: string
- IsAdmin: bool
- CreatedAt: DateTime
- Tasks: ICollection<TaskItem>
```

**TaskItem.cs**
```csharp
- Id: int
- Title: string
- Description: string
- Deadline: DateTime
- Subject: string
- Type: string
- Status: string
- Comments: string
- CreatedAt: DateTime
- UpdatedAt: DateTime
- UserId: int
- User: User
```

### DTOs (Data Transfer Objects)

**AuthDTOs.cs**
- `RegisterRequest` - Данные для регистрации
- `LoginRequest` - Данные для входа
- `AuthResponse` - Ответ с токеном и данными пользователя
- `UserDTO` - Публичные данные пользователя

**TaskDTOs.cs**
- `CreateTaskRequest` - Данные для создания задачи
- `UpdateTaskRequest` - Данные для частичного обновления
- `TaskResponse` - Ответ с данными задачи

### Services (Сервисы)

**IAuthService.cs / AuthService.cs**
- `Register()` - Регистрация пользователя с хешированием пароля
- `Login()` - Проверка credentials и выдача JWT токена
- `GenerateJwtToken()` - Генерация JWT токена

### Data (Доступ к данным)

**AppDbContext.cs**
- Контекст Entity Framework Core
- Конфигурация моделей и связей
- Настройка индексов и ограничений

## Технологии и библиотеки

### Основные
- **ASP.NET Core 10.0** - Web framework
- **Entity Framework Core 10.0** - ORM
- **SQLite** - База данных

### Безопасность
- **BCrypt.Net-Next** - Хеширование паролей
- **JWT Bearer Authentication** - Аутентификация
- **System.IdentityModel.Tokens.Jwt** - Работа с JWT

### Документация
- **Swashbuckle.AspNetCore** - Swagger/OpenAPI документация

## База данных

### Таблица Users
```sql
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Email TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    IsAdmin INTEGER NOT NULL DEFAULT 0,
    CreatedAt TEXT NOT NULL
);

CREATE UNIQUE INDEX IX_Users_Email ON Users (Email);
```

### Таблица Tasks
```sql
CREATE TABLE Tasks (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Description TEXT,
    Deadline TEXT NOT NULL,
    Subject TEXT,
    Type TEXT,
    Status TEXT NOT NULL,
    Comments TEXT,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,
    UserId INTEGER NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE
);

CREATE INDEX IX_Tasks_UserId ON Tasks (UserId);
```

## Безопасность

### Хеширование паролей
Используется **BCrypt** с автоматической генерацией соли:
```csharp
var hash = BCrypt.Net.BCrypt.HashPassword(password);
var isValid = BCrypt.Net.BCrypt.Verify(password, hash);
```

### JWT Аутентификация
- Токен действителен 7 дней
- Содержит claims: UserId, Email, Role
- Подписан симметричным ключом (HMAC-SHA256)

### Авторизация
- **[Authorize]** - Требуется авторизация
- **[Authorize(Roles = "Admin")]** - Требуется роль Admin
- Автоматическая проверка принадлежности задач пользователю

## Конфигурация

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=todo.db"
  },
  "JwtSettings": {
    "Secret": "YourSuperSecretKey..."
  }
}
```

### Переменные окружения (опционально)
- `ASPNETCORE_ENVIRONMENT` - Development / Production
- `ConnectionStrings__DefaultConnection` - Строка подключения к БД
- `JwtSettings__Secret` - Секретный ключ JWT

## CORS

По умолчанию разрешены все источники (AllowAll policy).
Для продакшена рекомендуется настроить конкретные домены:

```csharp
options.AddPolicy("Production", policy =>
{
    policy.WithOrigins("https://yourdomain.com")
          .AllowAnyMethod()
          .AllowAnyHeader();
});
```

## Логирование

Используется встроенный логгер ASP.NET Core:
- **Information** - Основные события
- **Warning** - Предупреждения
- **Error** - Ошибки

В Development режиме дополнительно логируются SQL команды EF Core.

## Валидация

### На уровне модели (Data Annotations)
- Required, MaxLength в моделях Entity Framework

### На уровне контроллера
- Проверка ModelState
- Проверка принадлежности ресурсов пользователю
- Проверка существования записей

## Обработка ошибок

Все ошибки возвращаются в стандартном формате:
```json
{
  "message": "Описание ошибки"
}
```

HTTP коды ответов:
- **200 OK** - Успешная операция
- **201 Created** - Ресурс создан
- **204 No Content** - Удаление выполнено
- **400 Bad Request** - Неверные данные
- **401 Unauthorized** - Не авторизован
- **403 Forbidden** - Доступ запрещен
- **404 Not Found** - Ресурс не найден

## Расширение функциональности

### Добавление нового эндпоинта

1. Создайте метод в контроллере:
```csharp
[HttpGet("custom")]
public IActionResult CustomEndpoint()
{
    return Ok(new { message = "Custom endpoint" });
}
```

2. Добавьте документацию:
```csharp
/// <summary>
/// Custom endpoint description
/// </summary>
```

### Добавление нового поля в модель

1. Обновите модель (например, `TaskItem.cs`)
2. Создайте миграцию (если используете миграции):
```bash
dotnet ef migrations add AddNewField
dotnet ef database update
```

3. Или удалите БД и пересоздайте:
```bash
Remove-Item todo.db
dotnet run
```

### Добавление нового сервиса

1. Создайте интерфейс в `Services/`
2. Реализуйте сервис
3. Зарегистрируйте в `Program.cs`:
```csharp
builder.Services.AddScoped<IYourService, YourService>();
```

## Производительность

### Оптимизации
- Использование асинхронных методов (async/await)
- Индексы на часто запрашиваемых полях (Email, UserId)
- Пагинация для больших списков
- Eager/Lazy loading в EF Core по необходимости

### Кэширование
Можно добавить:
```csharp
builder.Services.AddMemoryCache();
builder.Services.AddResponseCaching();
```

## Тестирование

### Unit тесты
Рекомендуется использовать:
- xUnit / NUnit
- Moq для мокирования
- FluentAssertions для assertions

### Integration тесты
- WebApplicationFactory для тестирования API
- In-Memory Database для тестов

## Деплой

### Подготовка к продакшену

1. Измените JWT Secret на безопасный
2. Настройте CORS для конкретных доменов
3. Используйте настоящую БД (PostgreSQL, SQL Server)
4. Добавьте HTTPS редирект
5. Настройте логирование (Serilog, NLog)
6. Добавьте Rate Limiting
7. Включите валидацию входных данных

### Публикация
```bash
dotnet publish -c Release -o ./publish
```

### Docker (опционально)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY ./publish .
ENTRYPOINT ["dotnet", "todo-project-b.dll"]
```

## Полезные команды

```bash
# Сборка проекта
dotnet build

# Запуск проекта
dotnet run

# Очистка
dotnet clean

# Восстановление пакетов
dotnet restore

# Публикация
dotnet publish -c Release

# Миграции (если настроены)
dotnet ef migrations add InitialCreate
dotnet ef database update
```
