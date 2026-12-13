using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Подключаем базу данных
builder.Services.AddDbContext<AppDbContext>();

// Включаем контроллеры
builder.Services.AddControllers();

var app = builder.Build();

// Создаем базу при запуске
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Включаем маршруты
app.MapControllers();

app.Run();