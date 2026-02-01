using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MobileMessenger.WEB.Models;
using MobileMessenger.WEB.Models.Interfaces;
using MobileMessenger.WEB.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, //Проверять издателя
            ValidIssuer = AuthOptions.ISSUER, //Издатель
            ValidateAudience = true, //Проверять слушателя
            ValidAudience = AuthOptions.AUDIENCE, //Слушатель
            ValidateLifetime = true, //Проверять длительность жизни токена
            IssuerSigningKey = AuthOptions.GetSymmetricSecurityKey(), //Секретный ключ
            ValidateIssuerSigningKey = true, //Проверять секретный ключ
        };
    });
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string? connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<CourseAppContext>(options => options.UseSqlServer(connection));

builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IChatService, ChatService>();





var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
