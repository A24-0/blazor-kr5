using BlazorServer.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddRazorPages();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Shared.Product { Name = "Ноутбук", Description = "15.6\", 16 ГБ RAM", Price = 89990, Quantity = 12 },
            new Shared.Product { Name = "Мышь", Description = "Беспроводная", Price = 1290, Quantity = 45 },
            new Shared.Product { Name = "Клавиатура", Description = "Механическая", Price = 4590, Quantity = 20 });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.MapStaticAssets();
app.MapControllers();
app.MapRazorPages();
app.MapFallbackToFile("index.html");

app.Run();
