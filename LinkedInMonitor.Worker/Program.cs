using LinkedInMonitor.Worker;
using LinkedInMonitor.Application.Services;
using LinkedInMonitor.Infrastructure.Persistence;
using LinkedInMonitor.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// 1. Pegar as chaves de API que você configurou nos User Secrets
var googleApiKey = builder.Configuration["Google:ApiKey"];
var googleCx = builder.Configuration["Google:SearchEngineId"];
var telegramToken = builder.Configuration["Telegram:Token"];
var telegramChatId = builder.Configuration["Telegram:ChatId"];

// 2. Configurar o Banco de Dados (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=linkedin_monitor.db"));

// 3. Registrar os Serviços (Injeção de Dependência)
// Usamos AddSingleton ou AddScoped dependendo da necessidade
builder.Services.AddSingleton<GoogleSearchService>(sp =>
    new GoogleSearchService(googleApiKey!, googleCx!));

builder.Services.AddSingleton<TelegramNotificationService>(sp =>
    new TelegramNotificationService(telegramToken!, telegramChatId!));

builder.Services.AddScoped<MonitorService>();

// 4. Registrar o Worker (O serviço que roda em loop)
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

// 5. Garantir que o Banco de Dados seja criado na primeira vez
using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

host.Run();