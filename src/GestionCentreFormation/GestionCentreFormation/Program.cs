using System.Globalization;
using GestionCentreFormation.Data;
using GestionCentreFormation.Models;
using GestionCentreFormation.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Base de données SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est introuvable.");
// Journal d'audit : l'intercepteur enregistre chaque changement avec l'utilisateur connecté
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuditInterceptor>();
builder.Services.AddScoped<JournalAudit>();

builder.Services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
    options.UseSqlServer(connectionString)
           .AddInterceptors(serviceProvider.GetRequiredService<AuditInterceptor>()));

// Authentification avec ASP.NET Core Identity (mots de passe hachés, rôles)
builder.Services.AddIdentity<Utilisateur, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.SignIn.RequireConfirmedAccount = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Compte/Connexion";
    options.LogoutPath = "/Compte/Deconnexion";
    options.AccessDeniedPath = "/Compte/AccesRefuse";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;
});

// Une politique d'autorisation par rôle
builder.Services.AddAuthorization(options =>
{
    foreach (var role in Roles.Tous)
    {
        options.AddPolicy(role, policy => policy.RequireRole(role));
    }
});

// Chaque dossier de pages est réservé à un rôle
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Responsable", Roles.Responsable);
    options.Conventions.AuthorizeFolder("/Candidat", Roles.Candidat);
    options.Conventions.AuthorizeFolder("/Formateur", Roles.Formateur);
});

var app = builder.Build();

// Culture française avec le point comme séparateur décimal (compatible avec les champs number du navigateur)
var culture = (CultureInfo)CultureInfo.GetCultureInfo("fr-FR").Clone();
culture.NumberFormat.NumberDecimalSeparator = ".";
culture.NumberFormat.CurrencyDecimalSeparator = ".";
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new List<CultureInfo> { culture },
    SupportedUICultures = new List<CultureInfo> { culture }
};
localizationOptions.RequestCultureProviders.Clear();

// Création de la base, des rôles et des données de démonstration
using (var scope = app.Services.CreateScope())
{
    await DonneesInitiales.InitialiserAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
