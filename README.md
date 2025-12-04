# TODO - Ülesannete haldamise API

> REST API õpilaste ülesannete haldamiseks

.NET versioon: 10.0 | Litsents: MIT | Staatus: tootmiseks valmis

Täisfunktsionaalne REST API õpilaste ülesannete haldamiseks koos kasutajate toega, autentimisega, otsinguga ja täieliku CRUD funktsionaalsusega.

---

## Sisukord

- [Funktsioonid](#funktsioonid)
- [Tehnoloogiad](#tehnoloogiad)
- [Kiire alustamine](#kiire-alustamine)
- [API lõpp-punktid](#api-lõpp-punktid)
- [Dokumentatsioon](#dokumentatsioon)
- [Kasutamise näited](#kasutamise-näited)
- [Projekti struktuur](#projekti-struktuur)

---

## Funktsioonid

### Backend
- Täielik REST API kõigi CRUD operatsioonidega
- JWT autentimine Bearer tokenitega
- Otsing kõigi tekstiväljade järgi
- Tulemuste lehekülgede jaotamine ja sorteerimine
- Swagger UI - interaktiivne dokumentatsioon
- SQLite andmebaas - automaatne loomine käivitamisel
- Turvalisus - BCrypt paroolide räsimine
- Rollid - Kasutaja ja Admin
- Sisendandmete valideerimine
- CORS tugi

### Frontend
- Kaasaegne UI - kaunis kohanduv liides
- Täielik integratsioon REST API-ga
- Registreerimine/Sisselogimine - kasutajate haldamine
- CRUD operatsioonid - loomine, lugemine, muutmine, kustutamine
- Reaalajas otsing - kohene otsing debounce'iga
- Filtreerimine - staatuse järgi, sorteerimine
- Statistika - selge näitajate paneel
- Toast teated - ilusad hüpikteated
- Kohanduv disain - töötab kõigil seadmetel

---

## Tehnoloogiad

| Tehnoloogia | Versioon | Otstarve |
|-----------|--------|-----------|
| ASP.NET Core | 10.0 | Veebiraamistik |
| Entity Framework Core | 10.0 | ORM andmebaasiga töötamiseks |
| SQLite | - | Andmebaas |
| JWT Bearer | 10.0 | Autentimine |
| BCrypt.Net | 4.0.3 | Paroolide räsimine |
| Swashbuckle | 6.8.1 | Swagger/OpenAPI dokumentatsioon |

---

## 🚀 Быстрый старт

### Предварительные требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Python 3.x (для запуска frontend сервера) или любой HTTP сервер
- Любой редактор кода (рекомендуется VS Code или Visual Studio)

### Установка и запуск

#### Backend API

```bash
# 1. Клонируйте репозиторий
git clone <repository-url>

# 2. Перейдите в папку проекта
cd todo-project-b/todo-project-b

# 3. Запустите проект
dotnet run
```

#### Frontend Web App

```bash
# 1. Откройте новый терминал
# 2. Перейдите в папку frontend
cd todo-project-b/frontend

# 3. Запустите HTTP сервер
python -m http.server 8080

# Или используйте любой другой HTTP сервер
# npm install -g http-server
# http-server -p 8080
```

### Открыть приложение

После запуска обоих серверов:
- **Web App**: http://localhost:8080/index.html
- **API Swagger**: http://localhost:5249/docs
- **Health Check**: http://localhost:5249/health

База данных `todo.db` создастся автоматически при первом запуске backend.

---

## API lõpp-punktid

### Autentimine

| Meetod | Lõpp-punkt | Kirjeldus | Auth |
|-------|----------|----------|------|
| POST | `/auth/register` | Registreeri uus kasutaja | Ei |
| POST | `/auth/login` | Logi sisse (hangi JWT token) | Ei |
| GET | `/auth/me` | Hangi praeguse kasutaja andmed | Jah |

### Ülesanded

| Meetod | Lõpp-punkt | Kirjeldus | Auth |
|-------|----------|----------|------|
| POST | `/tasks` | Loo uus ülesanne | Jah |
| GET | `/tasks` | Hangi kõik ülesanded (paginatsiooniga) | Jah |
| GET | `/tasks/{id}` | Hangi ülesanne ID järgi | Jah |
| PUT | `/tasks/{id}` | Täielik ülesande uuendamine | Jah |
| PATCH | `/tasks/{id}` | Osaline ülesande uuendamine | Jah |
| DELETE | `/tasks/{id}` | Kustuta ülesanne | Jah |
| GET | `/tasks/search?q={keyword}` | Otsi ülesandeid märksõna järgi | Jah |

**Paginatsiooni parameetrid GET /tasks jaoks:**
- `page` - lehe number (vaikimisi: 1)
- `limit` - kirjete arv (vaikimisi: 20)
- `sortBy` - sorteerimise väli: `deadline`, `title`
- `order` - järjekord: `asc`, `desc`

### Administreerimine

| Meetod | Lõpp-punkt | Kirjeldus | Auth |
|-------|----------|----------|------|
| GET | `/admin/users` | Hangi kõik kasutajad | Jah Admin |
| DELETE | `/admin/users/{id}` | Kustuta kasutaja | Jah Admin |

### Süsteem

| Meetod | Lõpp-punkt | Kirjeldus | Auth |
|-------|----------|----------|------|
| GET | `/health` | Kontrolli API töökorras olekut | Ei |
| GET | `/docs` | Swagger UI dokumentatsioon | Ei |

---

## 📚 Документация

В проекте есть подробная документация:

| Файл | Описание |
|------|----------|
| **Backend** ||
| **[API_REFERENCE.md](API_REFERENCE.md)** | 📖 Полный справочник по всем эндпоинтам с примерами |
| **[TESTING.md](TESTING.md)** | 🧪 Руководство по тестированию через Swagger, curl, REST Client |
| **[PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)** | 🏗️ Архитектура проекта, описание компонентов |
| **[PROJECT_SUMMARY.md](PROJECT_SUMMARY.md)** | ✅ Краткое резюме проекта и checklist |
| **Frontend** ||
| **[frontend/README.md](frontend/README.md)** | 🎨 Документация фронтенда |
| **[FRONTEND_GUIDE.md](FRONTEND_GUIDE.md)** | 📱 Руководство пользователя |
| **[FULL_PROJECT_INFO.md](FULL_PROJECT_INFO.md)** | 📦 Полная информация о проекте |

---

## 💡 Примеры использования

### 1️⃣ Регистрация пользователя

```http
POST /auth/register
Content-Type: application/json

{
  "email": "student@example.com",
  "password": "password123"
}
```

**Ответ (201 Created):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "email": "student@example.com",
    "isAdmin": false
  }
}
```

---

### Ülesande loomine

```http
POST /tasks
Authorization: Bearer {sinu-token}
Content-Type: application/json

{
  "title": "Matemaatika kodutöö",
  "description": "Lahenda ülesanded 1-10 lehekülg 45",
  "deadline": "2025-12-15T23:59:59Z",
  "subject": "Matemaatika",
  "type": "homework",
  "status": "pending",
  "comments": "Ära unusta ülesanne 7"
}
```

**Ülesannete tüübid:**
- `homework` - Kodutöö
- `essay` - Essee
- `practical` - Praktiline töö
- `exam` - Eksam
- `project` - Projekt

**Staatused:**
- `pending` - Ootel
- `in-progress` - Pooleli
- `completed` - Valmis

---

### Kõigi ülesannete hankimine sorteerimisega

```http
GET /tasks?page=1&limit=10&sortBy=deadline&order=asc
Authorization: Bearer {sinu-token}
```

---

### Ülesannete otsimine

```http
GET /tasks/search?q=matemaatika
Authorization: Bearer {sinu-token}
```

Otsing toimub väljadel: `title`, `description`, `comments`, `subject`, `type`, `status`

---

### Ülesande osaline uuendamine

```http
PATCH /tasks/1
Authorization: Bearer {sinu-token}
Content-Type: application/json

{
  "status": "completed",
  "comments": "Kõik ülesanded tehtud!"
}
```

---

## Projekti struktuur

```
todo-project-b/
├── Controllers/
│   ├── AuthController.cs       # Autentimine ja registreerimine
│   ├── TasksController.cs      # CRUD operatsioonid ülesannetega
│   ├── AdminController.cs      # Admin funktsioonid
│   └── HealthController.cs     # Tervise kontroll
├── Models/
│   ├── User.cs                 # Kasutaja mudel
│   └── TaskItem.cs             # Ülesande mudel
├── DTOs/
│   ├── AuthDTOs.cs             # DTO autentimiseks
│   └── TaskDTOs.cs             # DTO ülesannetele
├── Services/
│   ├── IAuthService.cs         # Teenuse liides
│   └── AuthService.cs          # Auth loogika implementatsioon
├── Data/
│   └── AppDbContext.cs         # Entity Framework kontekst
├── Program.cs                  # Sisendpunkt ja seadistus
├── appsettings.json            # Konfiguratsioon
└── todo-project-b.http         # HTTP testid VS Code jaoks
```

---

## Turvalisus

- **Paroolid**: Räsitud BCrypt'iga (automaatne sool)
- **Autentimine**: JWT tokenid (Bearer skeem)
- **Autoriseerimine**: Automaatne ülesande omaniku kontroll
- **Rollid**: Kasutaja ja Admin erinevate õigustega
- **Valideerimine**: Kõigi sisendandmete kontroll

---

## Testimine

### Swagger UI kaudu (soovitatav)

1. Ava http://localhost:5249/docs
2. Tee registreerimine läbi `POST /auth/register`
3. Kopeeri saadud token
4. Vajuta nuppu **Authorize** lehe ülaosas
5. Sisesta: `Bearer sinu-token-siin`
6. Nüüd saad testida kõiki lõpp-punkte!

### VS Code REST Client kaudu

1. Ava fail `todo-project-b.http`
2. Vajuta **Send Request** iga päringu kohal
3. Tokenid salvestatakse automaatselt päringute vahel

Rohkem infot vt [TESTING.md](TESTING.md)

---

## Andmete struktuur

### Task mudel

```json
{
  "id": 1,
  "title": "Matemaatika kodutöö",
  "description": "Lahenda ülesanded 1-10",
  "deadline": "2025-12-15T23:59:59Z",
  "subject": "Matemaatika",
  "type": "homework",
  "status": "pending",
  "comments": "Tähtis!",
  "createdAt": "2025-12-04T10:00:00Z",
  "updatedAt": "2025-12-04T10:00:00Z",
  "userId": 1
}
```

---

## Administraatori loomine

1. Registreeri tavaline kasutaja
2. Ava andmebaas `todo.db` (näiteks [DB Browser for SQLite](https://sqlitebrowser.org/))
3. Leia tabelis `Users` oma kasutaja
4. Määra väli `IsAdmin` väärtuseks `1`
5. Logi uuesti sisse - nüüd on admin lõpp-punktid kättesaadavad!

---

## Konfiguratsioon

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=todo.db"
  },
  "JwtSettings": {
    "Secret": "Sinu-salajas-võti-vähemalt-32-tähemärki"
  }
}
```

**Tähtis**: Produktsioonis muuda `Secret` unikaalseks ja turvaliseks võtmeks!

---

## Publitseerimine

### Kohalik publitseerimine

```bash
dotnet publish -c Release -o ./publish
```

### Docker (näide)

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY ./publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "todo-project-b.dll"]
```

---

## Litsents

MIT litsents - vt faili [LICENSE](LICENSE)

---

## Kontakt ja tugi

Kui tekivad küsimused:
1. Uuri [dokumentatsiooni](API_REFERENCE.md)
2. Kontrolli [testimisjuhendit](TESTING.md)
3. Vaata näiteid failist [todo-project-b.http](todo-project-b/todo-project-b.http)

---

**Versioon:** 1.0  
**Kuupäev:** Detsember 2025  
**Staatus:** Tootmiseks valmis
