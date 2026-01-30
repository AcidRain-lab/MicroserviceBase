var builder = WebApplication.CreateBuilder(args);

// Добавляем поддержку MVC (Контроллеры и Представления)
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// В .NET 8.0 используем классический метод для статических файлов (CSS, JS)
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Стандартный маршрут MVC без лишних параметров
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();