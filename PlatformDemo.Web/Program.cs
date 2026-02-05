using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data;
using PlatformDemo.Web.Data;

// ============================================
// Application Builder Configuration
// ============================================
var builder = WebApplication.CreateBuilder(args);

// Add MVC services to the container
builder.Services.AddControllersWithViews();

// Configure Entity Framework Core with SQL Server (LocalDB)
// Design Decision: Using LocalDB for easy setup and portability
// In production, this would be replaced with a full SQL Server connection
builder.Services.AddDbContext<PlatformDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions =>
        {
            // Enable retry on failure for transient errors
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        }));

var app = builder.Build();

// ============================================
// Database Initialization and Seeding
// ============================================
// Design Decision: Database seeding is performed at application startup
// to ensure sample data is available for demonstration purposes.
// In production, migrations and seeding would be handled differently.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<PlatformDbContext>();

        // Ensure database is created
        context.Database.EnsureCreated();

        // Seed sample data
        DbInitializer.Initialize(context);

        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Database initialized and seeded successfully.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing the database.");
        throw; // Re-throw to prevent app from starting with bad state
    }
}

// ============================================
// HTTP Request Pipeline Configuration
// ============================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // HSTS for production security
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Configure default route to ServicePlans/Index
// Design Decision: Setting ServicePlans as the default controller
// since the primary requirement is to display the service plans list
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ServicePlans}/{action=Index}/{id?}");

app.Run();