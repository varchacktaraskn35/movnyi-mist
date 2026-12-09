# Мовний міст — инструкции для Claude Code

Учебный веб-проект для изучения украинского языка (уровни A1–A2) по ситуациям:
«У кав'ярні», «У транспорті», «У магазині» и т.д.
Это учебная работа по дисциплине «Технологічна практика». Код проверяет преподаватель,
поэтому он должен быть простым и понятным, без лишней «магии».

## Стек

**Backend** — `backend/MovnyiMist.Api`
- C# / ASP.NET Core Web API (.NET 8), EF Core, PostgreSQL (Npgsql)
- ASP.NET Core Identity + JWT, Swagger
- Docker Compose (`backend/docker-compose.yml`: сервисы `db` — postgres:16, `api` — порт 8080)

**Frontend** — `frontend/`
- React + Vite, **JavaScript (не TypeScript)**, иконки — `lucide-react`
- Без роутера и state-менеджера: вся логика экранов в `src/App.jsx`

## Структура

```
backend/MovnyiMist.Api/
  Controllers/   Auth, Dictionary, Health, Learning, Progress, Tests
  Models/Entities.cs     все сущности (ApplicationUser, Level, Situation, LearningItem,
                         UserDictionaryItem, Test, Question, TestAttempt, TestAnswer, Progress)
  DTOs/                  AuthDtos.cs, TestDtos.cs
  Data/AppDbContext.cs   DbSet'ы, конфигурация модели и сид-данные (HasData)
  Services/TokenService.cs   выпуск JWT
  Middleware/ExceptionHandlingMiddleware.cs   централизованная обработка ошибок
  Program.cs             DI, Identity, JWT, CORS, Swagger, EnsureCreatedAsync()
  MovnyiMist.Api.http    примеры HTTP-запросов

frontend/src/
  App.jsx               экраны и основная логика
  api.js                все запросы к API, работа с JWT в localStorage
  components/Ui.jsx     переиспользуемые UI-компоненты
  styles.css
```

## Запуск

```bash
# Backend (API на http://localhost:8080, Swagger — /swagger)
cd backend
docker compose up --build

# Frontend (http://localhost:5173)
cd frontend
npm install
npm run dev
```

- API для фронтенда по умолчанию: `http://localhost:8080/api` (переменная `VITE_API_URL`).
- Проверка сборки фронтенда: `cd frontend && npm run build`.
- Проверка сборки бэкенда без Docker: `cd backend/MovnyiMist.Api && dotnet build`.

## Важные особенности

- **Схема БД создаётся через `EnsureCreatedAsync()`, миграций нет.** Если меняются сущности
  или сид-данные в `AppDbContext`, существующая база сама не обновится — нужно пересоздать её:
  `cd backend && docker compose down -v && docker compose up --build`
  (флаг `-v` удаляет локальную базу вместе с зарегистрированными пользователями).
  Каждый раз, когда изменение требует пересоздания базы, явно напоминать об этом.
- Новые endpoints добавлять в стиле существующих контроллеров (маршруты `api/...`,
  `[Authorize]` там, где нужен пользователь), а также в `MovnyiMist.Api.http`
  и в список endpoints в `backend/README.md`.
- Новые запросы с фронтенда — только через функции в `src/api.js`, не через `fetch` в компонентах.
- JWT хранится в `localStorage` — это осознанное упрощение для учебного MVP.
- Комментарии в коде, тексты интерфейса и README написаны на украинском — продолжать так же.

## Как работать со мной

1. Прежде чем менять код, коротко (3–5 пунктов) опиши план: какие файлы меняются и почему.
   Если задача неоднозначна, задай 1–2 уточняющих вопроса.
2. Меняй файлы сам и в конце покажи, что изменилось (diff или краткий список по файлам).
   Полный код файла в чат выводить не нужно.
3. Пиши простой и читаемый код, понятный для проверки преподавателем: без лишних абстракций,
   паттернов и библиотек «на будущее». Новые зависимости добавлять только после согласования.
4. После изменений проверь, что проект собирается (`npm run build` / `dotnet build`), если
   это возможно в окружении. Если проверить нельзя — так и напиши.
5. Не коммить в `main` напрямую: делай отдельную ветку и pull request.
