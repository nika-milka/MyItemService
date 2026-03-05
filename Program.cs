using MyItemService.Middleware;
using MyItemService.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов в контейнер
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация репозитория как синглтона (одна память на все запросы)
builder.Services.AddSingleton<ITodoRepository, TodoRepository>();

var app = builder.Build();

// Настройка конвейера обработки HTTP запросов
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ПОРЯДОК MIDDLEWARE КРИТИЧЕСКИ ВАЖЕН!
// 1. Логирование - первым, чтобы зафиксировать начало запроса
app.UseMiddleware<RequestLoggingMiddleware>();

// 2. Обработка ошибок - должна быть до основного кода, чтобы поймать все исключения
app.UseMiddleware<ErrorHandlingMiddleware>();

// 3. Измерение производительности - оборачивает выполнение всего следующего конвейера
app.UseMiddleware<PerformanceMiddleware>();

app.UseAuthorization();

// Маршрутизация на контроллеры
app.MapControllers();

app.Run();