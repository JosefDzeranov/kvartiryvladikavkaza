# kvartiryvladikavkaza

CRM + портал недвижимости для проекта https://www.instagram.com/kvartiryvladikavkaza/

## Что реализовано
- Backend на `ASP.NET Core (.NET 10)`:
  - JWT auth (`login`, `refresh`, `logout`, `register`)
  - роли (`Admin`, `Manager`, `Agent`)
  - клиенты, объекты, показы, сделки, лиды
  - аналитика продаж/комиссий
  - публичный каталог с фильтрами
  - загрузка фото объекта в `MinIO (S3)`
  - `EF Core migrations`
  - `FluentValidation` + единый формат ошибок валидации
- Frontend на `Next.js 16`:
  - публичный каталог `/catalog`
  - карточка объекта `/catalog/[slug]`
  - защищенная CRM `/crm/*`
  - вход `/crm/login`
  - server actions для создания клиентов/объектов
  - upload фото объекта из CRM
  - автообновление access token по refresh token
- Инфраструктура (`docker-compose`):
  - PostgreSQL
  - Redis
  - MinIO
  - backend
  - frontend

## Структура
- `src/backend/KVK.Api` - API (`.NET 10`)
- `src/frontend/web` - Next.js приложение
- `infra/docker-compose.yml` - полный локальный стек
- `docs` - проектный план и backlog

## Быстрый старт (весь стек)
```bash
docker compose -f infra/docker-compose.yml up -d --build
```

После запуска:
- Frontend: `http://localhost:3000`
- Backend Swagger: `http://localhost:5000/swagger`
- Backend Health: `http://localhost:5000/health`
- MinIO Console: `http://localhost:9001`

## Быстрый старт (локальный dev вручную)
1. Поднять только инфраструктуру:
```bash
docker compose -f infra/docker-compose.yml up -d postgres redis minio minio-init
```
2. Применить миграции:
```bash
cd src/backend
dotnet ef database update --project KVK.Api --startup-project KVK.Api
```
3. Запустить backend:
```bash
cd src/backend
dotnet run --project KVK.Api --urls http://localhost:5000
```
4. Запустить frontend:
```bash
cd src/frontend/web
npm install
npm run dev
```

## Troubleshooting
- Ошибка `Docker Desktop is unable to start`:
  - убедитесь, что запущен Docker Desktop и активен сервис `com.docker.service`
  - проверьте, что WSL2 включен и дистрибутив `docker-desktop` находится в состоянии `Running`
- В PowerShell может блокироваться `npm.ps1` (ExecutionPolicy):
  - используйте `npm.cmd run dev` и `npm.cmd run build`

## Дефолтный пользователь CRM
Создается автоматически при первом запуске API:
- Email: `admin@kvk.local`
- Password: `Admin123!`

## Переменные окружения
Скопируйте `.env.example` в `.env` и заполните значения.

Ключевые:
- `ConnectionStrings__Default`
- `Jwt__Issuer`, `Jwt__Audience`, `Jwt__Key`
- `Storage__Endpoint`, `Storage__AccessKey`, `Storage__SecretKey`, `Storage__Bucket`
- `Storage__PublicBaseUrl`
- `NEXT_PUBLIC_API_URL`
- `BACKEND_API_URL`
- `NEXT_PUBLIC_YANDEX_MAPS_KEY`
- `AUTH_COOKIE_SECURE`

## Основные API маршруты
- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/auth/logout`
- `POST /api/auth/register` (только Admin)
- `GET /api/auth/me`
- `GET/POST/PUT /api/clients`
- `GET/POST/PUT /api/properties`
- `POST /api/properties/{id}/media`
- `POST /api/properties/{id}/media/upload` (`multipart/form-data`)
- `GET/POST/PATCH /api/viewings`
- `GET/POST/PATCH /api/deals`
- `GET /api/catalog/properties`
- `GET /api/catalog/properties/{slug}`
- `POST /api/integrations/instagram/webhook`
- `GET /api/analytics/sales`
- `GET /api/analytics/commissions`

## Импорт объектов из Instagram
Импортирует последние посты аккаунта в CRM как объекты недвижимости:
```bash
python scripts/import_instagram_to_crm.py --limit 10
```

Результат импорта сохраняется в:
- `docs/instagram-import-sample.json`
