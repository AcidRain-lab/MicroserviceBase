using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// 1. Стандартные сервисы для API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Используем стандартный Swagger для 8.0

// 2. Подключение к Redis
try
{
    var multiplexer = ConnectionMultiplexer.Connect("redis");
    builder.Services.AddSingleton<IConnectionMultiplexer>(multiplexer);
}
catch (Exception ex)
{
    Console.WriteLine($"---> Ошибка Redis: {ex.Message}");
}

var app = builder.Build();

// 3. Настройка конвейера (Pipeline)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();