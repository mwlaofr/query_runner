using System.Data;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using QueryRunner;

string vpnEmUso = "GCP";
string dataInicial = "2025-03-01 00:00:00";
string dataFinal = "2025-03-31 23:59:59";

List<DatabaseConfig> databasesSQL = new List<DatabaseConfig>();
List<string> lines = new List<string>();

var builder = WebApplication.CreateBuilder(args);

// --- CONFIGURAÇÃO DE SERVIÇOS ---


// Sessão
builder.Services.AddDistributedMemoryCache(); // Necessário para usar sessões
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Injeção de dependência
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<ConnectionService>();
builder.Services.AddScoped<ConnectionRepository>();
builder.Services.AddScoped<ExecutionRepository>();
builder.Services.AddSingleton<QueryRepository>();
builder.Services.AddSingleton<DatabaseService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy.WithOrigins("http://localhost:3000") // ou o domínio do seu front
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// --- CONFIGURAÇÃO DE PIPELINE HTTP ---
app.UseSession(); // ⚠️ OBRIGATÓRIO para usar HttpContext.Session
app.UseHttpsRedirection();
app.UseCors("AllowFrontend");




app.UseAuthorization();

app.MapControllers();
var dbService = app.Services.GetRequiredService<DatabaseService>();

app.Run();
