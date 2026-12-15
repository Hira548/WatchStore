
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using WatchStore.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add DbContext
builder.Services.AddDbContext<WatchDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("WatchConn")));

// Cookie Authentication
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

// Apply database migrations and create default admin
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WatchDbContext>();

    // Apply migrations when enabled in configuration
    if (builder.Configuration.GetValue<bool>(
        "Database:MigrateOnStartup"))
    {
        db.Database.Migrate();
    }

    // Create default admin if one does not exist
    if (!db.Users.Any(u => u.Role == "Admin"))
    {
        var adminEmail =
            builder.Configuration["Admin:Email"]
            ?? "admin@watchstore.com";

        var adminPassword =
            builder.Configuration["Admin:Password"]
            ?? "Admin@123";

        var admin = new AppUser
        {
            FullName = "Admin",
            Email = adminEmail,
            Role = "Admin"
        };

        admin.PasswordHash =
            new PasswordHasher<AppUser>()
            .HashPassword(admin, adminPassword);

        db.Users.Add(admin);
        db.SaveChanges();
    }
}

// Configure HTTP request pipelinecd C:\Users\user\source\repos\WatchStoredocker compose ps
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
