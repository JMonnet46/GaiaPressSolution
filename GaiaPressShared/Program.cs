using GaiaPressShared.Services;
using GaiaPressShared.Models;
using GaiaPressShared.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// 1. Enregistrement des services (DI)
// =============================================
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EssaiResistanceService>(); // Remplace par le nom exact
builder.Services.AddScoped<EssaiExpansionService>();
builder.Services.AddScoped<EssaiForageService>();
builder.Services.AddScoped<ChantierService>();
builder.Services.AddScoped<ConnectionService>();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<SondeService>();
builder.Services.AddScoped<SolService>();
builder.Services.AddScoped<IForageService, ForageService>();

// =============================================
// 2. Configuration des contrôleurs (API)
// =============================================
builder.Services.AddControllers();

var app = builder.Build();

// =============================================
// 3. Configuration du pipeline HTTP (minimal)
// =============================================
app.UseRouting();
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();