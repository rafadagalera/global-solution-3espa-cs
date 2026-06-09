// Reentry — Plataforma de Catálogo da Nova Economia Espacial
// Orquestração central via .NET Aspire (Pilar A do projeto).
// Restrição do projeto: NÃO utilizar Docker. Por isso o MySQL NÃO é provisionado
// como contêiner; conectamos a uma instância MySQL já existente na máquina/servidor
// através de uma connection string declarada em appsettings.json (ConnectionStrings:mysqldb).

var builder = DistributedApplication.CreateBuilder(args);

// Connection string para o MySQL local (MySQL Workbench) — sem contêiner/Docker.
var mysql = builder.AddConnectionString("mysqldb");

// Camada de Dados e Back-End (Pilar B) — ProjetoGS.ApiService
var apiService = builder.AddProject<Projects.ProjetoGS_ApiService>("apiservice")
    .WithReference(mysql)
    .WithHttpHealthCheck("/health");

// Interface e Consumo (Pilar C) — ProjetoGS.Web (ASP.NET Core MVC)
// Consome a API estritamente via HttpClient (service discovery do Aspire).
builder.AddProject<Projects.ProjetoGS_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
