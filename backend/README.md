# Мовний міст — Backend

Навчальна серверна частина вебзастосунку «Мовний міст» (частина 1 практики, доопрацювання в частині 2).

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

## Запуск через Docker (увесь стек)
1. Скопіювати `.env.example` у `.env` і задати власні `POSTGRES_PASSWORD` та `JWT_KEY` (мінімум 32 символи). Файл `.env` у Git не потрапляє.
2. Виконати:
```bash
docker compose up --build -d
```

Піднімаються три контейнери: `db` (PostgreSQL 16), `api` (http://localhost:8080) і `web` (front-end на nginx, http://localhost:5173).

## Відтворюваність (ПЗ 26)
- Версії зафіксовані: .NET SDK 8.0 (`global.json`), NuGet-пакети з транзитивними (`packages.lock.json`, відновлення з `--locked-mode`), Node.js 22 (`engines`, `.nvmrc`), npm-пакети (`package-lock.json`, `npm ci`), базові образи Docker з тегами `8.0`, `22-alpine`, `16-alpine`.
- Хост бази всередині Compose — назва сервісу `db`, а не `localhost` (задається в `docker-compose.yml`).
- Перевірка на чистій машині, де встановлено лише Git і Docker (PowerShell):

```powershell
git clone -b pz26/reproducibility https://github.com/varchacktaraskn35/movnyi-mist.git
cd movnyi-mist\backend
Copy-Item .env.example .env
docker compose up --build -d
docker compose ps
curl.exe http://localhost:8080/api/health/ready
```

Очікується три контейнери у стані `Up` і відповідь `Healthy`; застосунок відкривається на http://localhost:5173.

## Тести і логи
- Модульні тести: `dotnet test MovnyiMist.Tests` (xUnit, покриття — `--collect:"XPlat Code Coverage"`).
- Логи — JSON у stdout через Serilog: `docker compose logs -f api`. Рівні налаштовуються в секції `Serilog` файлів `appsettings*.json`.

## Налаштування через змінні середовища
| Змінна | Призначення |
| --- | --- |
| `POSTGRES_PASSWORD`, `POSTGRES_USER`, `POSTGRES_DB` | доступ до бази |
| `JWT_KEY` | ключ підпису JWT, мінімум 32 байти |
| `ASPNETCORE_ENVIRONMENT` | `Production` за замовчуванням: JSON-логи, без Swagger |
| `FRONTEND_ORIGIN` | дозволене джерело CORS |
| `PUBLIC_API_URL` | адреса API, яку front-end отримує під час збірки |
| `FEATURE_SWAGGER` | прапорець функції: `true` вмикає Swagger UI на `/swagger` |
| `DATABASE_URL` | альтернатива рядку підключення для PaaS (`postgres://user:pass@host:5432/db`) |

Перевірка стану: `GET /api/health` (процес працює) і `GET /api/health/ready` (є з'єднання з БД).

## Розгортання на Render
У корені репозиторію є `render.yaml` (Blueprint): база PostgreSQL, API з Dockerfile і front-end як статичний сайт. JWT-ключ генерує Render, рядок підключення підставляється з бази.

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
