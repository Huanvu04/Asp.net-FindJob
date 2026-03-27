using FindJob.Data;
using FindJob.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure logging - Chỉ dùng console và debug, không dùng file log
builder.Logging.ClearProviders();

// Dùng SimpleConsole để đảm bảo log được xuất ra ngay
builder.Logging.AddSimpleConsole(options =>
{
    options.IncludeScopes = true;
    options.SingleLine = false;
    options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
});
builder.Logging.AddDebug();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Log configuration
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Information);
builder.Logging.AddFilter("FindJob", LogLevel.Debug);
builder.Logging.AddFilter("FindJob.Areas.Candidate", LogLevel.Debug);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
    options.LogTo(Console.WriteLine, LogLevel.Information);
    options.EnableSensitiveDataLogging(); // Chỉ dùng trong development
    options.EnableDetailedErrors(); // Chỉ dùng trong development
});

// Add services
builder.Services.AddScoped<FindJob.Services.NotificationService>();
builder.Services.AddScoped<FindJob.Services.EmailService>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;
});

// Configure request size limits for file uploads
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 15 * 1024 * 1024; // 15MB (lớn hơn 10MB limit để cho phép overhead)
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartHeadersLengthLimit = int.MaxValue;
});

builder.Services.AddControllersWithViews(options =>
{
    // Tăng request size limit
    options.MaxModelBindingCollectionSize = int.MaxValue;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Tăng request body size limit
app.Use(async (context, next) =>
{
    context.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpMaxRequestBodySizeFeature>()!
        .MaxRequestBodySize = 15 * 1024 * 1024; // 15MB
    await next();
});

// Global exception handler - log tất cả exceptions
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Microsoft.AspNetCore.Http.BadHttpRequestException ex) when (ex.Message.Contains("Request body too large"))
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Request body too large. Path: {Path}, Method: {Method}, ContentLength: {ContentLength}", 
            context.Request.Path, context.Request.Method, context.Request.ContentLength);
        
        if (!context.Response.HasStarted)
        {
            context.Response.StatusCode = 413; // Payload Too Large
            await context.Response.WriteAsync("File quá lớn! Kích thước tối đa là 10MB.");
        }
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception occurred. Path: {Path}, Method: {Method}, Exception: {ExceptionMessage}, StackTrace: {StackTrace}", 
            context.Request.Path, context.Request.Method, ex.Message, ex.StackTrace);
        
        // Force flush log để đảm bảo log được ghi
        try
        {
            await Task.Delay(100); // Cho logger kịp ghi
        }
        catch { }
        
        if (!context.Response.HasStarted)
        {
            if (app.Environment.IsDevelopment())
            {
                // Trong development, trả về error page thay vì crash
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync($"<h1>Lỗi xảy ra</h1><p>{ex.Message}</p><pre>{ex.StackTrace}</pre>");
            }
            else
            {
                context.Response.Redirect("/Home/Error");
            }
        }
    }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    // Development: Show detailed error pages
    app.UseDeveloperExceptionPage();
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Seed roles - wrapped in try-catch to handle schema issues gracefully
try
{
    using (var scope = app.Services.CreateScope())
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var roleLogger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        var roles = new[] { "Admin", "Employer", "Candidate" };
        
        foreach (var role in roles)
        {
            try
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            catch (Exception ex)
            {
                roleLogger.LogError(ex, "Error creating role {Role}. Please run the UpdateIdentitySchema.sql script first.", role);
            }
        }
    }
}
catch (Exception ex)
{
    var roleSeedLogger = app.Services.GetRequiredService<ILogger<Program>>();
    roleSeedLogger.LogError(ex, "Error seeding roles. Please ensure the database schema is updated. Run Scripts/UpdateIdentitySchema.sql");
}

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Log khi ứng dụng start
var startupLogger = app.Services.GetRequiredService<ILogger<Program>>();
startupLogger.LogInformation("=========================================");
startupLogger.LogInformation("Application starting...");
startupLogger.LogInformation("Environment: {Environment}", app.Environment.EnvironmentName);
startupLogger.LogInformation("=========================================");
Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application starting...");

// Đăng ký event handlers để log shutdown - Dùng Console.WriteLine để đảm bảo log được xuất
var applicationLifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
applicationLifetime.ApplicationStopping.Register(() =>
{
    var stopMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application is stopping...";
    Console.WriteLine(stopMessage);
    try
    {
        startupLogger.LogInformation(stopMessage);
    }
    catch { } // Ignore nếu logger đã bị dispose
});

applicationLifetime.ApplicationStopped.Register(() =>
{
    var stoppedMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application has stopped.";
    Console.WriteLine(stoppedMessage);
    try
    {
        startupLogger.LogInformation(stoppedMessage);
    }
    catch { } // Ignore nếu logger đã bị dispose
});

// Xử lý unhandled exceptions ở thread pool
TaskScheduler.UnobservedTaskException += (sender, e) =>
{
    var errorMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Unobserved task exception occurred: {e.Exception}";
    Console.WriteLine(errorMessage);
    Console.WriteLine($"StackTrace: {e.Exception.StackTrace}");
    try
    {
        startupLogger.LogError(e.Exception, "Unobserved task exception occurred");
    }
    catch { }
    e.SetObserved();
};

// Xử lý unhandled exceptions ở main thread
AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    var exception = e.ExceptionObject as Exception;
    var errorMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Unhandled exception occurred in AppDomain: {exception?.Message ?? "Unknown"}";
    Console.WriteLine(errorMessage);
    if (exception != null)
    {
        Console.WriteLine($"Exception Type: {exception.GetType().Name}");
        Console.WriteLine($"StackTrace: {exception.StackTrace}");
    }
    try
    {
        startupLogger.LogError(exception, "Unhandled exception occurred in AppDomain");
    }
    catch { }
};

try
{
    var startRunMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Starting application run...";
    startupLogger.LogInformation(startRunMessage);
    Console.WriteLine(startRunMessage);
    app.Run();
}
catch (Exception ex)
{
    var fatalErrorMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Fatal error occurred during application run: {ex.Message}";
    Console.WriteLine(fatalErrorMessage);
    Console.WriteLine($"Exception Type: {ex.GetType().Name}");
    Console.WriteLine($"StackTrace: {ex.StackTrace}");
    startupLogger.LogError(ex, "Fatal error occurred during application run");
    throw;
}
finally
{
    var completedMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Application run completed.";
    Console.WriteLine(completedMessage);
    try
    {
        startupLogger.LogInformation(completedMessage);
    }
    catch { }
}
