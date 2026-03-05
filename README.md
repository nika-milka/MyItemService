# MyItemService - Демонстрация конвейера Middleware в ASP.NET Core
---
## 🎯 Архитектурная идея

Проект демонстрирует паттерн **"Конвейер обработки запросов" (Middleware Pipeline)** в ASP.NET Core.
Каждый middleware выполняет одну конкретную задачу:

| Middleware | Назначение | Особенности |
|------------|------------|-------------|
| **RequestLoggingMiddleware** | Логирование запросов/ответов | Генерирует RequestId, добавляет в заголовки |
| **ErrorHandlingMiddleware** | Обработка исключений | Единый формат ошибок, маппинг статусов |
| **PerformanceMiddleware** | Измерение производительности | Статистика по эндпоинтам, 95-й перцентиль |

### 🔄 Порядок работы конвейера:
Клиент → RequestLoggingMiddleware (логирование)
→ ErrorHandlingMiddleware (защита)
→ PerformanceMiddleware (секундомер)
→ Контроллер → Репозиторий → Ответ

---

## 💻 Требования к системе

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) или выше
- Любая ОС (Windows, Linux, macOS)
- Браузер для Swagger UI
- PowerShell/curl для тестирования (опционально)

Проверьте установленную версию:
```
dotnet --version
```
 Должно быть 8.0.xxx или выше 

--- 
# 🚀 Запуск проекта
 1. Клонирование и запуск
```
# Клонировать репозиторий
git clone https://gitverse.ru/stasnorman/task1_framework.git
cd MyItemService

# Восстановить зависимости и запустить
dotnet restore
dotnet run
2. После запуска вы увидите:
text
Now listening on: http://localhost:5114
Now listening on: https://localhost:7293
Application started. Press Ctrl+C to shut down.
3. Открыть в браузере:
Swagger UI: http://localhost:5114/swagger
API: http://localhost:5114/api/todoitems
``` 
# 📁 Документация
## 🌐 API Endpoints

Все эндпоинты API доступны по базовому URL: `http://localhost:5114`

| Метод | URL | Описание |
|-------|-----|----------|
| GET | `/api/todoitems` | Получить все задачи |
| GET | `/api/todoitems/{id}` | Получить задачу по ID |
| POST | `/api/todoitems` | Создать новую задачу |
| PUT | `/api/todoitems/{id}` | Обновить задачу |
| DELETE | `/api/todoitems/{id}` | Удалить задачу |
| PATCH | `/api/todoitems/{id}/complete` | Отметить как выполненную |
