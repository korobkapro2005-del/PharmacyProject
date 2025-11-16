using Microsoft.EntityFrameworkCore;
using Pharmacy.Server.Data;
using Pharmacy.Server.Services; // Добавили пространство имен для IAuthService/AuthService
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// =========================================================================
// 1. КОНФИГУРАЦИЯ БАЗЫ ДАННЫХ (EF CORE)
// =========================================================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IAdminService, AdminService>();

builder.Services.AddScoped<ISaleService, SaleService>();

// Добавлено: Регистрация сервиса Products
builder.Services.AddScoped<IProductService, ProductService>();

// 2.2. Добавляем схему аутентификации JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // Получаем настройки JWT из appsettings.json
    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
    var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"]);

    options.RequireHttpsMetadata = false; // В продакшене должно быть True
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true, // Проверяем секретный ключ
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true, // Проверяем издателя токена
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true, // Проверяем потребителя токена
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true, // Проверяем срок действия
        ClockSkew = TimeSpan.Zero // Небольшое отклонение времени
    };
});

builder.Services.AddDbContext<PharmacyDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddAuthorization();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
