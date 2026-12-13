# Реєстр зауважень і тікети Tech Debt (ПЗ 16)

Джерела: коментарі code review (`code-review-pz15.md`), ESLint, .NET-аналізатори, npm audit, `dotnet list package --vulnerable`, OWASP ZAP, Trivy.

| ID | Тікет | Сортування | Контекст (Why) | План змін (What) | Definition of Done | Статус |
| --- | --- | --- | --- | --- | --- | --- |
| TD-01 / B-01 | Модуль Tests: відхиляти повторний questionId | Must Fix | дублікат ключа в `ToDictionary` дає 500 | перевірка `GroupBy` перед словником, відповідь 400 | curl із двома відповідями на питання 1 повертає 400 | Done, `fe64a3f` |
| TD-02 | Модуль Tests: винести підрахунок у TestScoringService | Should Fix | логіка в контролері, неможливо протестувати без БД | клас `TestScoringService`, реєстрація в DI, виклик з контролера | збірка без попереджень, результат тесту не змінився | Done, `fe64a3f` |
| TD-03 | API: метод розширення GetUserId() | Should Fix | той самий виклик у трьох контролерах (DRY) | `ClaimsPrincipalExtensions.GetUserId()`, заміна викликів | у контролерах немає `FindFirstValue` | Done, `ba87275` |
| TD-04 / B-02 | Auth: rate limiting і блокування облікового запису | Must Fix | підбір пароля без обмежень | політика `auth` 5 запитів/хв, lockout 5 спроб / 15 хв | 6-та спроба за хвилину 429, вхід після 5 невдалих 423 | Done, `93e0259` |
| TD-05 / B-03 | Infra: секрети з docker-compose.yml у .env | Must Fix | паролі в Git | змінні `${...:?}`, `.env.example`, порт БД лише 127.0.0.1 | `docker compose config` без `.env` зупиняється з підказкою | Done, `bfc7509` |
| TD-06 / B-08 | Front-end: розбити App.jsx на сторінки й компоненти | Should Fix (Tech Debt) | 252 рядки, 33 `useState`, 3 попередження ESLint | `pages/`, `components/`, react-router, хуки `useApi` | ESLint 0 попереджень, App.jsx ≤ 80 рядків (KPI-4) | Open, тиждень 3 |
| TD-07 / B-05 | БД: міграції EF Core замість EnsureCreated | Must Fix (Tech Debt) | нові дані не застосовуються без видалення бази | `InitialCreate`, `Database.MigrateAsync()` | зміна seed застосовується без `down -v` | Open, тиждень 1 частини 2 |
| TD-08 | Auth: JWT у httpOnly cookie | Discuss (Tech Debt) | токен доступний JavaScript | cookie + CSRF-захист на обох сторонах | токена немає в `localStorage` | Won't у частині 2, пом'якшено CSP |
| N-01 | Іконка модуля за slug (B-16) | Nitpick | емодзі за індексом списку | словник `SITUATION_ICONS` | після пошуку іконка правильна | Done, `400bcfa` |
| N-02 | CA1304/CA1311 культура в ToUpper | Nitpick | попередження аналізатора | `ToUpperInvariant()` поза запитом | 0 попереджень збірки | Done, `71c1510` |
