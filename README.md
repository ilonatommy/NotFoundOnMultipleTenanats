# Multi-Tenant Blazor WebAssembly Sample

A showcase application demonstrating multi-tenant architecture with custom 404 handling in Blazor WebAssembly (.NET 10).

## Overview

This sample demonstrates how to implement:
- **Multi-tenant routing** with path-based tenant identification
- **Tenant-specific 404 pages** with proper context preservation
- **Selective status code re-execution** to handle different types of requests appropriately

## Architecture

### Multi-Tenancy

The application supports **2 tenants** without a database:

- **Tenant1**: Accessible at root path `/`
  - Tenant ID: 1
  - Name: "Tenant1"
  
- **Tenant2**: Accessible at `/site2`
  - Tenant ID: 2  
  - Name: "Tenant2"

Each tenant has:
- Isolated tenant context
- Custom 404 NotFound pages
- Tenant-specific navigation
- Separate employee data (in-memory)

### 404 Handling Strategy

The application implements **intelligent 404 handling** that behaves differently based on the request type:

#### ✅ UI Routes → Tenant-Specific HTML NotFound Pages
- `/unknown-page` → Shows Tenant1 NotFound page
- `/site2/unknown-page` → Shows Tenant2 NotFound page
- Full HTML page with navigation and tenant context preserved

#### ✅ API Routes → Network-Level 404 (No HTML)
- `/api/nonexistent` → Returns raw 404 (bypasses re-execution)
- `/api/products/999` → Returns JSON 404 response
- No HTML NotFound page rendered

#### ✅ Static Files → Network-Level 404 (No HTML)
- `/nonexistent.js` → Returns raw 404
- `/missing-styles.css` → Returns raw 404
- `/_framework/missing.js` → Returns raw 404
- Browser receives `ERR_HTTP_RESPONSE_CODE_FAILURE`

### Key Middleware Components

**1. Status Code Pages with Re-Execution**
```csharp
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
```
- Intercepts 404 responses
- Re-executes request to `/not-found` page
- Creates new service scope to preserve tenant context

**2. Selective Re-Execution Bypass**
```csharp
app.Use(async (context, next) =>
{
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
```
Disables re-execution for:
- API endpoints (`/api/*`)
- Framework files (`/_framework/*`, `/_content/*`)
- Static files (`.js`, `.css`, `.png`, etc.)

**3. Tenant Path Adjustment**
```csharp
app.Use(async (context, next) =>
{
    var reExecuteFeature = context.Features.Get<IStatusCodeReExecuteFeature>();
    if (reExecuteFeature != null)
    {
        var tenantAlias = pathProvider.GetTenantAlias(reExecuteFeature.OriginalPath);
        context.Request.Path = new PathString($"/{tenantAlias}/not-found");
    }
    await next();
});
```
- Detects tenant from original 404 path
- Adjusts re-execution path to tenant-specific NotFound route
- Preserves tenant context during re-execution

## Testing

Test scenarios are documented in **[Testing.md](../Testing.md)**.

## Running the Application

1. **Build the project**:
   ```bash
   cd WasmApp
   dotnet build
   ```

2. **Run the application**:
   ```bash
   dotnet run --project WasmApp
   ```

3. **Access the tenants**:
   - Tenant1: http://localhost:5271/
   - Tenant2: http://localhost:5271/site2

4. **Test 404 pages**:
   - Tenant1 404: http://localhost:5271/unknown-page
   - Tenant2 404: http://localhost:5271/site2/unknown-page

5. **Test API endpoints**:
   - Valid: http://localhost:5271/api/products/1
   - 404 JSON: http://localhost:5271/api/products/999
   - 404 Network: http://localhost:5271/api/nonexistent

## Requirements

- .NET 10 SDK (Preview)
- ASP.NET Core
- Blazor WebAssembly

## Notes

- This is a **sample/showcase application** for learning purposes
- No database - all data is in-memory
- Uses path-based tenant routing (production apps might use host-based routing)
- Simplified tenant provider without authentication/authorization
- Middleware demonstrates core concepts with minimal dependencies
