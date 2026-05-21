using Task1Framework.Middleware;
using Task1Framework.Services;
using Task1Framework.Models;

var builder = WebApplication.CreateBuilder(args);

// DI
builder.Services.AddSingleton<IItemRepository, ItemRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Конвейер middleware (порядок важен!)
app.UseMiddleware<CorrelationIdMiddleware>();       // 1. ID запроса
app.UseMiddleware<ExceptionHandlingMiddleware>();   // 2. Превращение исключений в ErrorResponse
app.UseMiddleware<RequestTimingMiddleware>();       // 3. Замер времени
app.UseMiddleware<RequestLoggingMiddleware>();      // 4. Логирование запроса/ответа

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----- Эндпоинты -----
app.MapGet("/api/items", async (IItemRepository repo, string? nameFilter, string? sortBy) =>
{
    var items = await repo.GetAllAsync(nameFilter, sortBy);
    return Results.Ok(items);
});

app.MapGet("/api/items/{id:int}", async (int id, IItemRepository repo) =>
{
    var item = await repo.GetByIdAsync(id);
    if (item is null) throw new KeyNotFoundException($"Item with id {id} not found.");
    return Results.Ok(item);
});

app.MapPost("/api/items", async (CreateItemRequest request, IItemRepository repo) =>
{
    var item = await repo.AddAsync(request);
    return Results.Created($"/api/items/{item.Id}", item);
});

app.Run();

// Необходимо для тестов (если когда-нибудь вернётесь к ним)
public partial class Program { }