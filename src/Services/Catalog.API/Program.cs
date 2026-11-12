using Catalog.API.Data;
using Catalog.API.Messaging;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CatalogContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<RabbitMqPricePublisher>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// Los contenedores pueden tardar unos segundos en aceptar conexiones.
for (var attempt = 1; attempt <= 12; attempt++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<CatalogContext>();
        await database.Database.EnsureCreatedAsync();
        break;
    }
    catch (Exception) when (attempt < 12)
    {
        await Task.Delay(TimeSpan.FromSeconds(5));
    }
}

app.Run();
