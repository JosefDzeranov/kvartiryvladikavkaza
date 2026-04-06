# Web (Next.js)

Frontend для CRM и публичного портала недвижимости.

## Скрипты
- `npm run dev` - локальная разработка
- `npm run build` - production build
- `npm run start` - запуск production build

## Важные переменные
- `NEXT_PUBLIC_API_URL` - публичный URL backend API (каталог)
- `BACKEND_API_URL` - серверный URL backend API (route handlers / server actions)
- `NEXT_PUBLIC_YANDEX_MAPS_KEY` - ключ Яндекс.Карт
- `AUTH_COOKIE_SECURE` - `true/false` для secure-флага auth cookies

## Маршруты
- `/` - главная
- `/catalog` - каталог объектов
- `/catalog/[slug]` - карточка объекта
- `/crm/login` - вход в CRM
- `/crm` - главная CRM
- `/crm/clients` - клиенты
- `/crm/properties` - объекты и загрузка фото

## Route handlers
- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`

## Auth flow
- Вход идет через `POST /api/auth/login`.
- Access/refresh токены хранятся в `HttpOnly` cookies.
- Middleware защищает `/crm/*`.
- При истечении access token серверная CRM-логика использует refresh token для автоматического обновления сессии.
