using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// .NET Aspire — service discovery, health checks, OpenTelemetry (Pilar A).
builder.AddServiceDefaults();

// EF Core + MySQL (Pomelo). A connection string "mysqldb" é injetada pelo AppHost (Aspire).
var connectionString = builder.Configuration.GetConnectionString("mysqldb")
    ?? "server=localhost;port=3306;database=reentry;user=root;password=root";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Padrão Repository isolado por interfaces (Pilar B).
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ITecnologiaRepository, TecnologiaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Reentry API — ProjetoGS.ApiService", Version = "v1" });
});

var app = builder.Build();

// Cria o schema e popula dados iniciais (idempotente).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.SeedAsync(db);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Endpoints de observabilidade do Aspire (/health, /alive).
app.MapDefaultEndpoints();

app.Run();
