using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using GaiaPressBlazorWebAPP.Services;
using GaiaPressBlazorWebAPP.Interfaces;
using GaiaPressCoreV17.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Azure Key Vault (dev uniquement)
if (builder.Environment.IsDevelopment())
{
    try
    {
        builder.Configuration.AddAzureKeyVault(
            new Uri("https://gaiapress-key-vault.vault.azure.net/"),
            new AzureCliCredential());
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur KeyVault (dev) : " + ex);
    }
}

// Blazor Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DisconnectedCircuitMaxRetained = 100;
        options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(5);
        options.JSInteropDefaultCallTimeout = TimeSpan.FromMinutes(3);
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });

// Services personnalisés
builder.Services.AddScoped<ConnectionService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<LocalizationService>();
builder.Services.AddScoped<ChantierState>();
builder.Services.AddScoped<IForageService, ForageService>();   // <-- AJOUTÉ
builder.Services.AddScoped<ITestService, TestService>();       // <-- AJOUTÉ (si utilisé)
builder.Services.AddLocalization();

// Chaîne de connexion unique
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Warmup de la connexion
if (!string.IsNullOrEmpty(connectionString))
{
    try
    {
        using var warmup = new SqlConnection(connectionString);
        warmup.Open();
        Console.WriteLine("Connexion Azure SQL établie (warmup).");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Warmup échoué : " + ex.Message);
    }
}

// DbContext scoped
builder.Services.AddDbContext<GaiaPress_Db_Context>(options =>
{
    options
        .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
        .EnableSensitiveDataLogging();

    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsAssembly("GaiaPressBlazorWebAPP");
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    });
});

// DbContextFactory
builder.Services.AddDbContextFactory<GaiaPress_Db_Context>(options =>
{
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsAssembly("GaiaPressBlazorWebAPP");
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
    });
}, ServiceLifetime.Scoped);

var app = builder.Build();

// Pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<GaiaPressBlazorWebAPP.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();