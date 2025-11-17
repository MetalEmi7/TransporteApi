using Microsoft.EntityFrameworkCore;
using TransporteAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Habilitar Swagger en todos los entornos (no solo en Development)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TransporteApi V1");
    c.RoutePrefix = string.Empty; // Esto hace que Swagger sea la página de inicio (/)
});

// Comentar HTTPS redirection para contenedores (usar HTTP en puerto 8080)
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
