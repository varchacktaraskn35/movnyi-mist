# Мовний міст — Front-end

React + Vite клієнтська частина навчального вебзастосунку «Мовний міст».

## Вимоги

- Node.js 20+
- запущений Back-end з практичного заняття №15 на `http://localhost:8080`

## Запуск

```bash
npm install
npm run dev
```

Відкрити: `http://localhost:5173`

Back-end Swagger: `http://localhost:8080/swagger`

## Налаштування API

За замовчуванням використовується `http://localhost:8080/api`.
За потреби створіть `.env`:

```env
VITE_API_URL=http://localhost:8080/api
```

## Реалізовані екрани

- перелік ситуаційних модулів A1–A2;
- навчальні фрази з перекладом і контекстом;
- реєстрація та вхід;
- особистий словник;
- тестування;
- прогрес користувача;
- стани завантаження, помилки та успішні дії;
- адаптивний дизайн для desktop/tablet/mobile.

## API

Front-end використовує наявний REST API:

- `GET /api/levels`
- `GET /api/situations?level=A1`
- `GET /api/situations/{id}/items`
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET/POST/DELETE /api/dictionary`
- `GET /api/tests/by-situation/{id}`
- `POST /api/tests/{id}/submit`
- `GET /api/progress`

JWT зберігається у `localStorage` лише для навчального MVP. Для production-проєкту варто застосувати більш захищену схему з короткоживучими access token та HttpOnly refresh-cookie.

## Виправлення

- виправлено втрату фокусу в полях входу/реєстрації під час введення тексту;
- поля форми тепер можна заповнювати звичайним набором з клавіатури, без вставки через Ctrl+V.
