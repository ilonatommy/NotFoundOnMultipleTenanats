using WasmApp.Client.Pages;
using WasmApp.Components;
using WasmApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Register tenant services
builder.Services.AddScoped<ITenantProvider, TenantProvider>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddSingleton<TenantNotFoundPathProvider>();

// Add controllers for API
builder.Services.AddControllers();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Apply status code pages with re-execution to /not-found
// This also sets the route to page that should be rendered on NavigationManager.NotFound() call
string notFoundRoute = "/not-found";
app.UseStatusCodePagesWithReExecute(notFoundRoute, createScopeForStatusCodePages: true);

// Disable status code pages for API and framework paths that don't have endpoints
// This middleware must run AFTER UseStatusCodePagesWithReExecute (so feature exists)
// and set Enabled=false BEFORE calling next() (so StatusCodePagesMiddleware sees it)
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;
    
    // Disable re-execution for these paths BEFORE calling next()
    if (ShouldSkipStatusCodeReExecution(path))
    {
        var statusCodeFeature = context.Features.Get<IStatusCodePagesFeature>();
        if (statusCodeFeature != null)
        {
            statusCodeFeature.Enabled = false;
        }
    }
    
    await next();
});

// Tenant adjustment middleware - for ALL requests (initial AND re-execution)
app.Use(async (context, next) =>
{
    var reExecuteFeature = context.Features.Get<IStatusCodeReExecuteFeature>();
    if (reExecuteFeature != null &&
        context.Response.StatusCode == 404 &&
        string.Equals(context.Request.Path.Value, notFoundRoute, StringComparison.OrdinalIgnoreCase))
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("404 Middleware triggered. Original path: {OriginalPath}", 
            reExecuteFeature.OriginalPath);

        var pathProvider = context.RequestServices.GetRequiredService<TenantNotFoundPathProvider>();
        var tenantAlias = pathProvider.GetTenantAlias(reExecuteFeature.OriginalPath);

        if (!string.IsNullOrEmpty(tenantAlias))
        {
            var originalPath = context.Request.Path;
            context.Request.Path = new PathString($"/{tenantAlias}/not-found");
            logger.LogInformation("Adjusted path to {NewPath}", context.Request.Path);
            
            try
            {
                await next();
            }
            finally
            {
                context.Request.Path = originalPath;
            }
            return;
        }
    }

    await next();
});

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers(); // Map API controllers
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(WasmApp.Client._Imports).Assembly);

app.Run();

// Check if a path should skip status code re-execution
// Skip re-execution for:
// 1. API endpoints for controllers e.g. /api/
// 2. Framework files (/_framework/, /_content/)
// 3. Static files (by extension)
static bool ShouldSkipStatusCodeReExecution(string path)
{
    return path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) ||
           path.StartsWith("/_framework/", StringComparison.OrdinalIgnoreCase) ||
           path.StartsWith("/_content/", StringComparison.OrdinalIgnoreCase) ||
           HasStaticFileExtension(path);
}

// Helper function to detect static file extensions
static bool HasStaticFileExtension(string path)
{
    var extension = Path.GetExtension(path);
    if (string.IsNullOrEmpty(extension)) return false;
    
    // Common static file extensions
    var staticExtensions = new[]
    {
        ".js", ".css", ".map", ".json",
        ".jpg", ".jpeg", ".png", ".gif", ".svg", ".webp", ".ico",
        ".woff", ".woff2", ".ttf", ".eot", ".otf",
        ".mp4", ".webm", ".ogg", ".mp3", ".wav",
        ".pdf", ".txt", ".xml"
    };
    
    return staticExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
}