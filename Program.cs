using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Services;
using Catering.Mvc.Hubs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

// Database connection
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequiredLength = 6;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// SignalR for live call system
builder.Services.AddSignalR();

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Logging service
builder.Services.AddScoped<ILoggingService, LoggingService>();

// Email service
builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();

// PDF service
builder.Services.AddScoped<IPdfDocumentService, PdfDocumentService>();

// Google Maps services
builder.Services.Configure<GoogleMapsSettings>(
    builder.Configuration.GetSection("GoogleMaps"));

builder.Services.AddHttpClient<IGoogleMapsService, GoogleMapsService>();

var app = builder.Build();

// Global error logging middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        using var scope = app.Services.CreateScope();
        var loggingService = scope.ServiceProvider.GetRequiredService<ILoggingService>();

        string? userEmail = context.User?.Identity?.IsAuthenticated == true
            ? context.User.Identity.Name
            : null;

        await loggingService.LogAsync(
            logType: "Error",
            message: ex.Message,
            userEmail: userEmail,
            relatedEntityType: "System",
            relatedEntityId: null);

        throw;
    }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

// SignalR hub route for live call system
app.MapHub<CallHub>("/callHub");

// ROLE AND DEMO DATA SEED
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles = { "Admin", "Caretaker", "User" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    await CateringSeedData.SeedAsync(scope.ServiceProvider);
}

app.Run();