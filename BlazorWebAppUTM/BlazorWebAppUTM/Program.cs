using BlazorWebAppUTM.Client.Pages;
using BlazorWebAppUTM.Components;
using BlazorWebAppUTM.Data;
using BlazorWebAppUTM.Services;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Register ASP.NET Core Identity
// builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
// {
//     options.SignIn.RequireConfirmedAccount = false;
//     // You can configure other options here if needed
// })
// .AddEntityFrameworkStores<ApplicationDbContext>();

// Add MediatR for CQRS
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Register BookService
builder.Services.AddScoped<IBookService, BookService>();

var app = builder.Build();

// Single logger instance for the initialization logic to avoid shadowing conflicts
var logger = app.Services.GetRequiredService<ILogger<Program>>();

// Ensure database is up to date with migrations or created from model
try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // use the shared logger variable declared above

    logger.LogInformation("Startup: ensuring database exists and schema is present...");

    // Try to create database/schema from model unconditionally so we don't depend on EF migrations existing
    try
    {
        await context.Database.EnsureCreatedAsync();
        logger.LogInformation("EnsureCreated completed.");
    }
    catch (Exception exEnsure)
    {
        logger.LogError(exEnsure, "EnsureCreated failed");
    }

    // Open a DB connection and check for Books table existence
    try
    {
        var conn = context.Database.GetDbConnection();
        await conn.OpenAsync();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.Books','U') IS NOT NULL THEN 1 ELSE 0 END";
        var scalar = await cmd.ExecuteScalarAsync();
        var exists = scalar != null && Convert.ToInt32(scalar) == 1;
        if (exists)
        {
            logger.LogInformation("Books table exists in database {Database}.", conn.Database);
        }
        else
        {
            logger.LogWarning("Books table not found in database {Database}. Attempting to create table via raw SQL.", conn.Database);
            // Create Books table manually
            using var createCmd = conn.CreateCommand();
            createCmd.CommandText = @"IF OBJECT_ID(N'dbo.Books','U') IS NULL
BEGIN
CREATE TABLE [dbo].[Books](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Title] NVARCHAR(MAX) NULL,
    [Author] NVARCHAR(MAX) NULL,
    [Genre] NVARCHAR(MAX) NULL,
    [Isbn] NVARCHAR(MAX) NULL,
    [Dummy] NVARCHAR(MAX) NULL,
    [Dummy2] NVARCHAR(MAX) NULL
)
END";
            await createCmd.ExecuteNonQueryAsync();

            // Re-check
            using var verifyCmd = conn.CreateCommand();
            verifyCmd.CommandText = "SELECT CASE WHEN OBJECT_ID(N'dbo.Books','U') IS NOT NULL THEN 1 ELSE 0 END";
            var verify = await verifyCmd.ExecuteScalarAsync();
            var nowExists = verify != null && Convert.ToInt32(verify) == 1;
            if (nowExists)
                logger.LogInformation("Books table successfully created.");
            else
                logger.LogError("Failed to create Books table.");
        }

        await conn.CloseAsync();
    }
    catch (Exception exDbCheck)
    {
        // use shared logger
        logger.LogError(exDbCheck, "Failed to check or create Books table. Connection string: {ConnectionString}", connectionString);
    }
}
catch (Exception ex)
{
    // use shared logger
    logger.LogError(ex, "Failed during database initialization.");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorWebAppUTM.Client._Imports).Assembly);

// Remove Identity endpoints

app.Run();
