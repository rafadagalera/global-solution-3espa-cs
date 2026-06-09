using Microsoft.AspNetCore.Authentication.Cookies;
using ProjetoGS.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// .NET Aspire — service discovery, resiliência e telemetria (Pilar A).
builder.AddServiceDefaults();

builder.Services.AddControllersWithViews();

// Autenticação por Cookies (Pilar C). O perfil é injetado via Claims.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// HttpClient tipado apontando para a API via service discovery do Aspire.
// "https+http://apiservice" é resolvido para o endpoint real do ProjetoGS.ApiService.
builder.Services.AddHttpClient<IReentryApiClient, ReentryApiClient>(client =>
{
    var baseUrl = builder.Configuration["services:apiservice:https:0"]
                  ?? builder.Configuration["ApiBaseUrl"]
                  ?? "https+http://apiservice";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapDefaultEndpoints();

app.Run();
