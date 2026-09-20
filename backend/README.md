# Мовний міст — Backend

Навчальна серверна частина вебзастосунку «Мовний міст» для практичного заняття №15 з дисципліни «Технологічна практика. Частина 1».

## Стек
- C# / ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- PostgreSQL
- ASP.NET Core Identity + JWT
- Swagger/OpenAPI
- Docker Compose

## Реалізовані модулі
- реєстрація та вхід користувача;
- JWT-автентифікація;
- рівні A1–A2;
- ситуаційні модулі та навчальні одиниці;
- особистий словник;
- тестування та збереження відповідей;
- визначення помилок;
- прогрес за ситуаційними модулями;
- централізована обробка помилок middleware;
- Swagger-документація API.

## Запуск через Docker
```bash
docker compose up --build
```

Після запуску API доступний на `http://localhost:8080`. У Development Swagger UI доступний за адресою `http://localhost:8080/swagger`.

## Локальний запуск без Docker
1. Встановити .NET 8 SDK та PostgreSQL.
2. Створити БД `movnyi_mist` або змінити connection string в `MovnyiMist.Api/appsettings.json`.
3. Виконати:
```bash
cd MovnyiMist.Api
dotnet restore
dotnet run
```

> Для навчального MVP схема створюється через `EnsureCreatedAsync()`. Для командної/production-розробки рекомендовано перейти на EF Core migrations.

## Основні endpoints
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/levels`
- `GET /api/situations?level=A1`
- `GET /api/situations/{id}/items`
- `GET /api/dictionary` (JWT)
- `POST /api/dictionary/{learningItemId}` (JWT)
- `DELETE /api/dictionary/{learningItemId}` (JWT)
- `GET /api/tests/by-situation/{situationId}`
- `POST /api/tests/{testId}/submit` (JWT)
- `GET /api/progress` (JWT)
- `GET /api/health`

Файл `MovnyiMist.Api/MovnyiMist.Api.http` містить готові приклади HTTP-запитів.

## Оновлені тестові дані

Для модулів «У кав'ярні», «У транспорті» та «У магазині» створено окремі навчальні фрази та окремі тести.

Якщо база вже була створена попередньою версією, `EnsureCreatedAsync()` не оновить seed-дані автоматично. Для навчальної локальної бази після заміни Back-end виконайте:

```bash
docker compose down -v
docker compose up --build
```

Увага: параметр `-v` видалить локальну тестову базу, тому зареєстрованих тестових користувачів потрібно буде створити знову.
