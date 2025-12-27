using AppRestFull.Application.UseCases;
using AppRestFull.Domain.Interfaces;
using AppRestFull.Infrastructure.Data;
using AppRestFull.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== CONFIGURACIÓN DE SERVICIOS =====

// 1. Configurar DbContext con SQL Server Express
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});

// 2. Registrar Repositorios
builder.Services.AddScoped<IPersonRepository, PersonRepository>();

// 3. Registrar Casos de Uso
builder.Services.AddScoped<PersonUseCases>();

// 4. Configurar Controllers
builder.Services.AddControllers();

// 5. Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 6. Configurar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AppRestFull API - Person CRUD",
        Version = "v1",
        Description = "API RESTful para gestión de personas"
    });
});

var app = builder.Build();

// ===== CONFIGURACIÓN DEL PIPELINE =====

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();