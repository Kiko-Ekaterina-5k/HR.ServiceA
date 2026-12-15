
using HR.ServiceA.Services;
using HR.ServiceA.Services.Employees;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Регистрация сервисов приложения
builder.Services.AddScoped<RiskService>();
builder.Services.AddSingleton<LoadService>();
builder.Services.AddSingleton<ScoreService>();

// HTTP-клиент для получения рыночных зарплат
builder.Services.AddHttpClient<SalaryMarketService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile =
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();
