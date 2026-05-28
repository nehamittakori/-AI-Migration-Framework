# AI-Driven .NET Legacy Application Migration Framework

## Complete Step-by-Step Implementation Guide (v2 — Revised)

---

## 1. Project Vision

### Objective

Build an AI-powered migration framework capable of:

- Analyzing legacy .NET applications using **both AI and Roslyn-based static analysis**
- Understanding architecture, dependencies, and risk areas
- Migrating applications to modern .NET versions
- Auto-fixing compilation issues via a build→error→fix loop
- Generating enterprise-grade migration reports
- Reducing manual modernization effort by 60–80%

### How This Differs from .NET Upgrade Assistant

Microsoft's [.NET Upgrade Assistant](https://learn.microsoft.com/en-us/dotnet/core/porting/upgrade-assistant-overview) handles project file conversion and some API replacements. This framework goes beyond by:

- Using LLM-powered **semantic understanding** of business logic
- Providing **architecture-aware** transformation (not just API swaps)
- Implementing a **self-healing build loop** (auto-fix compilation errors)
- Generating **migration risk reports** and **dependency graphs**
- Storing reusable **migration skill files** for repeatable enterprise use

---

## 2. Final Goal of the POC

The POC should demonstrate:

```
Legacy ASP.NET Web Forms Application (.NET Framework 4.8)
 ↓
Roslyn Static Analyzer + AI Analysis Engine
 ↓
Migration Skill Engine (YAML rules)
 ↓
Automated Code Transformation
 ↓
Build Validation + Auto Fix Loop (max 5 iterations)
 ↓
Functional Test Validation
 ↓
Modern ASP.NET Core 9 Application
```

---

## 3. Recommended Technology Stack

### Legacy Application Stack

| Component       | Technology                              |
|-----------------|-----------------------------------------|
| Framework       | ASP.NET Web Forms (**.NET Framework 4.8**) |
| UI              | ASPX Pages                              |
| Backend         | Code Behind (.aspx.cs)                  |
| Database        | SQL Server (LocalDB for POC)            |
| ORM             | ADO.NET (raw SqlConnection/SqlCommand)  |
| Authentication  | Forms Authentication                    |
| Config          | Web.config                              |
| Hosting         | IIS / IIS Express                       |

> **Why .NET Framework 4.8 instead of 4.0?** Most real enterprise legacy apps run on 4.5–4.8. Using 4.8 gives a realistic migration surface while still having all the legacy patterns (Web Forms, System.Web, etc.). .NET 4.0 is rarely seen in production today.

### Modern Target Stack

| Component   | Technology                          |
|-------------|-------------------------------------|
| Framework   | ASP.NET Core 9 (or 8 LTS)          |
| API         | ASP.NET Core Web API + Minimal APIs |
| Frontend    | Razor Pages (initially), React (later) |
| Database    | SQL Server                          |
| ORM         | Entity Framework Core 9             |
| Auth        | ASP.NET Core Identity + JWT         |
| Config      | appsettings.json + User Secrets     |
| Hosting     | Docker/Linux Ready, Kestrel         |

> **Note:** .NET 9 is current. If you need long-term support, use .NET 8 LTS. For a POC showcasing latest capabilities, .NET 9 is recommended.

---

## 4. Project Phases

| Phase   | Goal                                    | Duration  |
|---------|-----------------------------------------|-----------|
| Phase 1 | Build Legacy Application                | Week 1–2  |
| Phase 2 | Create Migration Skill Files            | Week 2–3  |
| Phase 3 | Build AI + Roslyn Analysis Engine       | Week 3–5  |
| Phase 4 | Build Transformation Engine             | Week 5–7  |
| Phase 5 | Build Validation + Auto Fix Loop        | Week 7–8  |
| Phase 6 | Functional Testing                      | Week 8–9  |
| Phase 7 | Reporting Engine                        | Week 9–10 |
| Phase 8 | Enterprise Enhancements + Final Demo    | Week 10–12|

> **Timeline: 10–12 weeks** (revised from 8 weeks to be realistic for a single developer or small team).

---

## 5. Phase 1 — Build Legacy Application

### Objective

Create a realistic old enterprise-style e-commerce application with intentional legacy patterns.

### 5.1 Create Solution Structure

```
LegacyEcommerce/
│
├── LegacyEcommerce.sln
├── LegacyEcommerce.Web/          ← ASP.NET Web Forms project
├── LegacyEcommerce.Business/     ← Business logic layer
├── LegacyEcommerce.Data/         ← Data access layer (ADO.NET)
├── LegacyEcommerce.Models/       ← Shared models/entities
├── LegacyEcommerce.Utilities/    ← Static helper classes
└── Database/
    └── Scripts/                   ← SQL scripts + stored procedures
```

### 5.2 Create Modules

#### Module 1 — Products

Features:
- Product listing with GridView
- Product details page
- Product search (postback-based)
- Category filtering via DropDownList

Pages:
- `Products.aspx` / `Products.aspx.cs`
- `ProductDetails.aspx` / `ProductDetails.aspx.cs`

#### Module 2 — Cart

Features:
- Add to cart (Session-based)
- Remove from cart
- Update quantities
- Cart total calculation in code-behind

Pages:
- `Cart.aspx` / `Cart.aspx.cs`

#### Module 3 — Orders

Features:
- Checkout flow
- Order history (GridView)
- Order summary with ViewState

Pages:
- `Orders.aspx` / `Orders.aspx.cs`
- `Checkout.aspx` / `Checkout.aspx.cs`

#### Module 4 — Users

Features:
- Login (Forms Authentication)
- Registration
- User profile

Pages:
- `Login.aspx` / `Login.aspx.cs`
- `Register.aspx` / `Register.aspx.cs`
- `Profile.aspx` / `Profile.aspx.cs`

### 5.3 Add Legacy Enterprise Characteristics

> **This is CRITICAL for POC realism.** The legacy app must contain enough anti-patterns for the AI migration engine to demonstrate value.

#### Must Include

**Web.config Usage**
```xml
<appSettings>
  <add key="ConnectionString" value="Server=.;Database=EcommerceDB;Integrated Security=true;" />
  <add key="SmtpServer" value="smtp.company.com" />
  <add key="MaxPageSize" value="50" />
</appSettings>
```

**Session Usage**
```csharp
Session["Cart"] = cart;
Session["UserId"] = userId;
Session["UserRole"] = role;
```

**Code Behind Logic (business logic in UI layer)**
```csharp
protected void btnCheckout_Click(object sender, EventArgs e)
{
    // Business logic directly in code-behind — this is a migration target
    var cart = (List<CartItem>)Session["Cart"];
    decimal total = 0;
    foreach (var item in cart)
    {
        total += item.Price * item.Quantity;
    }
    // Direct DB call from UI
    using (var conn = new SqlConnection(ConfigurationManager.AppSettings["ConnectionString"]))
    {
        conn.Open();
        var cmd = new SqlCommand("sp_CreateOrder", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@UserId", Session["UserId"]);
        cmd.Parameters.AddWithValue("@Total", total);
        cmd.ExecuteNonQuery();
    }
}
```

**Old ADO.NET Usage**
```csharp
SqlConnection conn = new SqlConnection(connStr);
SqlCommand cmd = new SqlCommand("SELECT * FROM Products WHERE CategoryId = " + categoryId, conn);
DataTable dt = new DataTable();
SqlDataAdapter adapter = new SqlDataAdapter(cmd);
adapter.Fill(dt);
```

**Hardcoded SQL (including SQL injection vulnerability)**
```csharp
string query = "SELECT * FROM Products WHERE Name LIKE '%" + searchText + "%'";
```

**Stored Procedures**
Create:
- `sp_GetProducts`
- `sp_GetProductById`
- `sp_CreateOrder`
- `sp_GetOrdersByUser`
- `sp_LoginUser`
- `sp_RegisterUser`

**Tight Coupling**
Add:
- Static utility classes (`DatabaseHelper.cs`, `EmailHelper.cs`, `StringHelper.cs`)
- Direct DB calls from UI code-behind
- Business logic mixed into ASPX event handlers
- Shared static state

**Old Authentication**
```xml
<authentication mode="Forms">
  <forms loginUrl="~/Login.aspx" timeout="30" />
</authentication>
```

### 5.4 Add Intentional Code Smells

> These help train and evaluate the AI migration engine's ability to detect and modernize patterns.

Add:
- **Large methods** (200+ line event handlers)
- **Duplicate logic** (same DB query in multiple code-behind files)
- **Static utility classes** with static state
- **Synchronous-only APIs** (no async/await anywhere)
- **Inline SQL** with string concatenation
- **XML serialization** for data contracts
- **`Thread.Sleep()`** for simulated delays
- **Hardcoded magic strings and numbers**
- **ViewState abuse** for complex objects
- **`Response.Redirect()` / `Server.Transfer()`** for navigation
- **No dependency injection** — everything is `new`'d up directly
- **No interfaces** — concrete class references everywhere

### 5.5 Database Setup

```sql
-- Create database script (Database/Scripts/CreateDatabase.sql)
CREATE DATABASE EcommerceDB;
GO

-- Create tables
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    Price DECIMAL(18,2) NOT NULL,
    CategoryId INT,
    ImageUrl NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    Email NVARCHAR(200),
    CreatedDate DATETIME DEFAULT GETDATE()
);

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    TotalAmount DECIMAL(18,2),
    OrderDate DATETIME DEFAULT GETDATE(),
    Status NVARCHAR(50) DEFAULT 'Pending'
);

CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT FOREIGN KEY REFERENCES Orders(OrderId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT,
    UnitPrice DECIMAL(18,2)
);

-- Seed data script (Database/Scripts/SeedData.sql)
INSERT INTO Categories VALUES ('Electronics'), ('Books'), ('Clothing'), ('Home');
INSERT INTO Products (Name, Description, Price, CategoryId)
VALUES
    ('Laptop Pro', 'High performance laptop', 999.99, 1),
    ('C# in Depth', 'Advanced C# programming', 49.99, 2),
    ('Winter Jacket', 'Warm winter jacket', 79.99, 3);
-- ... add 20+ products for realism
```

### 5.6 Validation Checklist

Ensure before moving to Phase 2:

- [ ] Solution builds successfully in Visual Studio
- [ ] Application runs in IIS Express
- [ ] All 4 modules work end-to-end
- [ ] Mock/seed data loads correctly
- [ ] Forms Authentication login/logout works
- [ ] Cart persists across pages via Session
- [ ] At least 3 stored procedures are used
- [ ] Code-behind files contain business logic (intentionally)
- [ ] At least 2 SQL injection vulnerabilities exist (intentionally)
- [ ] No async/await used anywhere

---

## 6. Phase 2 — Create Migration Skill Files

### Objective

Create reusable, declarative migration instructions that guide the AI engine.

### 6.1 Create Skill File Structure

```
MigrationSkills/
│
├── MasterSkill.yaml              ← Orchestrates all sub-skills
├── AnalyzeSkill.yaml             ← Detection rules
├── ProjectMigrationSkill.yaml    ← csproj conversion rules
├── ConfigMigrationSkill.yaml     ← Web.config → appsettings.json
├── ApiMigrationSkill.yaml        ← System.Web API replacements
├── EFMigrationSkill.yaml         ← ADO.NET → EF Core
├── AuthMigrationSkill.yaml       ← Forms Auth → Identity + JWT
├── AsyncMigrationSkill.yaml      ← Sync → Async conversion
├── ValidationSkill.yaml          ← Build validation rules
├── CommonErrors.yaml             ← Known error→fix mappings
└── PackageMapping.yaml           ← NuGet package replacements
```

### 6.2 Master Skill File

```yaml
# MasterSkill.yaml
MigrationSkill:
  Name: "ASP.NET Web Forms to ASP.NET Core Migration"
  SourceFramework: ".NET Framework 4.8"
  TargetFramework: ".NET 9"
  Strategy: "module-by-module"
  MaxAutoFixIterations: 5
  GitSnapshotBeforeTransform: true  # Rollback safety

  Analyze:
    - DetectWebForms
    - DetectSessionUsage
    - DetectSystemWeb
    - DetectADOdotNET
    - DetectStoredProcedures
    - DetectViewStateUsage
    - DetectFormsAuthentication
    - DetectStaticHelpers
    - DetectSqlInjection
    - DetectSyncOnlyMethods

  TransformSequence:
    - ConvertCsproj
    - ConvertWebConfigToAppSettings
    - ConvertCodeBehindToServices
    - ConvertASPXToRazorPages
    - ConvertADOdotNETToEFCore
    - ConvertSessionToDistributedCache
    - ConvertFormsAuthToIdentityJWT
    - ConvertSyncToAsync
    - ReplaceSystemWebAPIs
    - WireUpDependencyInjection

  Validate:
    - BuildValidation
    - NuGetRestoreValidation
    - RouteValidation
    - FunctionalValidation
```

### 6.3 Common Errors Mapping (NEW)

```yaml
# CommonErrors.yaml — Maps known build errors to automated fixes
CommonErrors:
  - code: "CS0234"
    pattern: "'Web' does not exist in the namespace 'System'"
    fix: "Remove 'using System.Web;' and replace with ASP.NET Core equivalents"
    replacement_usings:
      - "Microsoft.AspNetCore.Http"
      - "Microsoft.AspNetCore.Mvc"

  - code: "CS0246"
    pattern: "The type or namespace name 'SqlConnection' could not be found"
    fix: "Add 'using Microsoft.Data.SqlClient;' or replace with EF Core DbContext"
    nuget_package: "Microsoft.Data.SqlClient"

  - code: "CS0103"
    pattern: "The name 'ConfigurationManager' does not exist"
    fix: "Replace with IConfiguration injection"
    replacement_pattern: |
      // Before: ConfigurationManager.AppSettings["key"]
      // After:  _configuration["key"] or _configuration.GetValue<string>("key")

  - code: "CS0246"
    pattern: "The type or namespace name 'Page' could not be found"
    fix: "Convert Web Forms Page to Razor PageModel or Controller"

  - code: "CS0246"
    pattern: "The type or namespace name 'ViewState'"
    fix: "Replace ViewState with TempData, model binding, or hidden fields"

  - code: "CS1061"
    pattern: "'HttpContext' does not contain a definition for 'Current'"
    fix: "Inject IHttpContextAccessor via DI"
```

### 6.4 Package Mapping Rules

```yaml
# PackageMapping.yaml
Packages:
  # Framework references to remove
  System.Web:
    action: remove
    replaceWith:
      - "Microsoft.AspNetCore.Http"
      - "Microsoft.AspNetCore.Mvc"

  System.Web.Optimization:
    action: remove
    replaceWith: "WebOptimizer.Core"

  # NuGet package upgrades
  Newtonsoft.Json:
    action: replace
    replaceWith: "System.Text.Json"
    notes: "Use System.Text.Json for new code; keep Newtonsoft only if complex serialization needed"

  EntityFramework:
    action: replace
    replaceWith: "Microsoft.EntityFrameworkCore.SqlServer"
    version: "9.0.*"

  System.Data.SqlClient:
    action: replace
    replaceWith: "Microsoft.Data.SqlClient"

  # New packages to add
  AddPackages:
    - "Microsoft.AspNetCore.Identity.EntityFrameworkCore"
    - "Microsoft.AspNetCore.Authentication.JwtBearer"
    - "Microsoft.EntityFrameworkCore.Tools"
    - "Swashbuckle.AspNetCore"  # Swagger
```

### 6.5 API Replacement Rules

```yaml
# ApiMigrationSkill.yaml
ApiReplacements:
  - old: "HttpContext.Current"
    new: "IHttpContextAccessor (inject via DI)"
    example:
      before: "var user = HttpContext.Current.User;"
      after: "var user = _httpContextAccessor.HttpContext.User;"

  - old: "ConfigurationManager.AppSettings[\"key\"]"
    new: "IConfiguration (inject via DI)"
    example:
      before: "var connStr = ConfigurationManager.AppSettings[\"ConnectionString\"];"
      after: "var connStr = _configuration.GetConnectionString(\"Default\");"

  - old: "Session[\"key\"]"
    new: "IDistributedCache or claim-based (depending on data type)"
    notes: |
      Session["Cart"] → IDistributedCache (transient shopping data)
      Session["UserId"] → JWT claims (auth identity data)
      Session["UserRole"] → JWT claims or policy-based auth

  - old: "Response.Redirect(url)"
    new: "return RedirectToPage(url) or return Redirect(url)"

  - old: "Server.MapPath(path)"
    new: "IWebHostEnvironment.ContentRootPath or WebRootPath"

  - old: "FormsAuthentication.SetAuthCookie()"
    new: "SignInManager.PasswordSignInAsync() + JWT token generation"

  - old: "Request.QueryString[\"id\"]"
    new: "[FromQuery] parameter binding or route parameter"

  - old: "Request.Form[\"field\"]"
    new: "[FromForm] model binding"
```

---

## 7. Phase 3 — Build AI + Roslyn Analysis Engine

### Objective

Build a **hybrid analysis system** that combines Roslyn static analysis (deterministic, accurate) with AI semantic understanding (contextual, architecture-aware).

> **Why hybrid?** LLMs hallucinate. Roslyn doesn't. Use Roslyn for accurate detection of patterns (counts, locations, types), then use AI for understanding business logic context and generating migration plans.

### 7.1 Roslyn Analyzer Component (Deterministic)

Build a .NET console app or library that uses `Microsoft.CodeAnalysis` to:

```csharp
// RoslynAnalyzer/Analyzers/LegacyPatternDetector.cs
public class LegacyPatternDetector
{
    public AnalysisResult Analyze(string solutionPath)
    {
        // Parse solution using Roslyn
        // Detect: System.Web usages, Session access, SqlConnection,
        //         ConfigurationManager, ViewState, static helpers, etc.
        // Return structured results with file paths and line numbers
    }
}
```

What Roslyn detects:
- **Exact counts** of legacy API usages (System.Web, Session, etc.)
- **File paths and line numbers** for each occurrence
- **Dependency graph** (which class calls which)
- **Method signatures** (sync vs async)
- **NuGet package references** from csproj
- **SQL injection patterns** (string concatenation in SQL)

### 7.2 AI Analysis Component (Semantic)

The AI layer receives Roslyn's structured output and adds:
- **Business logic understanding** — what does each module do?
- **Migration complexity scoring** — how hard is each file to migrate?
- **Risk assessment** — which transformations might break functionality?
- **Architecture recommendations** — suggested target structure

### 7.3 Architecture Inventory Output

```json
{
  "solution": "LegacyEcommerce.sln",
  "framework": ".NET Framework 4.8",
  "projects": 5,
  "analysis": {
    "aspxPages": 9,
    "codeBehindFiles": 9,
    "serverControls": 34,
    "sessionUsages": 12,
    "viewStateUsages": 5,
    "storedProcedures": 6,
    "syncOnlyMethods": 22,
    "sqlInjectionRisks": 3,
    "staticHelperClasses": 4,
    "systemWebReferences": 47,
    "configManagerUsages": 8,
    "formsAuthUsages": 4
  },
  "complexityScore": 7.2,  // 1-10 scale
  "estimatedMigrationHours": {
    "manual": 120,
    "aiAssisted": 35
  }
}
```

### 7.4 Dependency Graph

The analyzer should produce a dependency graph showing:
- UI → Business layer dependencies
- Business → Data layer dependencies
- Data → Database dependencies
- Config dependencies (Web.config keys used where)
- Cross-cutting concerns (logging, auth, session)

Output format: JSON adjacency list + optional Mermaid diagram.

### 7.5 Risk Report

```json
{
  "highRisk": [
    {
      "item": "ViewState-heavy pages (Checkout.aspx)",
      "reason": "Complex object serialization in ViewState — no direct equivalent in ASP.NET Core",
      "recommendation": "Convert to TempData + model binding"
    },
    {
      "item": "Dynamic controls in Products.aspx",
      "reason": "Server controls added programmatically — requires manual Razor conversion",
      "recommendation": "Convert to Razor components with conditional rendering"
    },
    {
      "item": "Reflection usage in Utilities",
      "reason": "May break with framework change",
      "recommendation": "Review and test each reflection call"
    }
  ],
  "mediumRisk": [
    {
      "item": "Stored procedures (6 total)",
      "reason": "Need EF Core mapping or Dapper integration",
      "recommendation": "Map to EF Core DbContext methods"
    }
  ],
  "lowRisk": [
    {
      "item": "Static helper classes",
      "reason": "Straightforward conversion to DI services",
      "recommendation": "Convert to injectable services with interfaces"
    }
  ]
}
```

---

## 8. Phase 4 — Build Transformation Engine

### Objective

Automatically transform legacy code into modern code, **module by module**, with git snapshots for rollback safety.

### 8.1 Transformation Flow

```
Git Snapshot (tag: pre-transform-{module})
 ↓
Analyze Module (Roslyn + AI)
 ↓
Plan Transformation (ordered steps)
 ↓
Transform Code
 ↓
Build (dotnet build)
 ↓
If errors → Auto Fix Loop (Phase 5, max 5 iterations)
 ↓
If build passes → Run Tests
 ↓
Git Snapshot (tag: post-transform-{module})
 ↓
Next Module
```

> **Rollback Strategy:** Before each module transformation, create a git tag. If the auto-fix loop exceeds 5 iterations without a clean build, revert to the tag and flag the module for manual review.

### 8.2 Token/Context Window Management (CRITICAL)

> Large legacy files (500+ lines) will exceed LLM context limits. You MUST implement a chunking strategy.

**Strategy:**
1. **File-level chunking** — Process one file at a time, not the whole project
2. **Method-level extraction** — For files > 300 lines, extract and transform individual methods
3. **Sliding context window** — Include surrounding context (class declaration, usings, referenced types) when transforming a method
4. **Two-pass approach:**
   - Pass 1: Structural changes (csproj, config, usings, namespaces)
   - Pass 2: Logic changes (method bodies, API replacements)

### 8.3 Migration Sequence

#### Step 1 — Convert csproj

```xml
<!-- Before: Old .NET Framework project format -->
<?xml version="1.0" encoding="utf-8"?>
<Project ToolsVersion="15.0" ...>
  <PropertyGroup>
    <TargetFrameworkVersion>v4.8</TargetFrameworkVersion>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="System.Web" />
    ...
  </ItemGroup>
</Project>
```

```xml
<!-- After: SDK-style .NET 9 project -->
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.*" />
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="9.0.*" />
  </ItemGroup>
</Project>
```

#### Step 2 — Convert Config

```xml
<!-- Before: Web.config -->
<appSettings>
  <add key="ConnectionString" value="Server=.;Database=EcommerceDB;..." />
  <add key="SmtpServer" value="smtp.company.com" />
</appSettings>
```

```json
// After: appsettings.json
{
  "ConnectionStrings": {
    "Default": "Server=.;Database=EcommerceDB;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "SmtpSettings": {
    "Server": "smtp.company.com"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

#### Step 3 — Replace System.Web APIs

| Before | After |
|--------|-------|
| `HttpContext.Current` | `IHttpContextAccessor` (DI) |
| `ConfigurationManager.AppSettings["key"]` | `IConfiguration` (DI) |
| `Request.QueryString["id"]` | `[FromQuery] int id` |
| `Request.Form["field"]` | `[FromForm] Model model` |
| `Response.Redirect(url)` | `return Redirect(url)` |
| `Server.MapPath("~/path")` | `IWebHostEnvironment.WebRootPath` |

#### Step 4 — Convert Session State

> **Important:** Session and JWT solve different problems. Don't replace all Session usage with JWT.

| Session Usage | Modern Replacement | Reason |
|---------------|-------------------|--------|
| `Session["Cart"]` | **IDistributedCache** (Redis) | Shopping cart is transient user data |
| `Session["UserId"]` | **JWT Claims** (`ClaimTypes.NameIdentifier`) | Auth identity belongs in token |
| `Session["UserRole"]` | **JWT Claims** (`ClaimTypes.Role`) | Auth roles belong in token |
| `Session["TempMessage"]` | **TempData** | One-time display messages |

#### Step 5 — Convert ADO.NET to EF Core

```csharp
// Before: Raw ADO.NET
using (var conn = new SqlConnection(connStr))
{
    conn.Open();
    var cmd = new SqlCommand("SELECT * FROM Products", conn);
    var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        products.Add(new Product
        {
            Id = (int)reader["ProductId"],
            Name = reader["Name"].ToString()
        });
    }
}
```

```csharp
// After: EF Core
public class ProductService : IProductService
{
    private readonly EcommerceDbContext _context;

    public ProductService(EcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
    }
}
```

#### Step 6 — Convert Sync Methods to Async

```csharp
// Before
public List<Product> GetProducts()
{
    // synchronous DB call
}

// After
public async Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken = default)
{
    return await _context.Products.ToListAsync(cancellationToken);
}
```

#### Step 7 — Wire Up Dependency Injection

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddDbContext<EcommerceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddDistributedMemoryCache(); // Replace with Redis in production
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { /* JWT config */ });

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

---

## 9. Phase 5 — Build Validation + Auto Fix Loop

### Objective

Create a **self-healing migration pipeline** that automatically fixes compilation errors.

### 9.1 Build Validation Pipeline

```bash
dotnet restore
dotnet build --no-restore 2>&1 | tee build-output.log
```

Capture and parse:
- Compilation errors (CS####)
- Warnings
- Missing NuGet packages
- Namespace resolution failures

### 9.2 Auto Fix Loop

```
┌─────────────┐
│  dotnet build│
└──────┬──────┘
       │
   ┌───▼───┐
   │Errors?│──No──→ ✅ BUILD PASSED → Continue to Phase 6
   └───┬───┘
       │Yes
       │
   ┌───▼─────────────────────┐
   │ Iteration < 5?          │──No──→ ❌ FLAG FOR MANUAL REVIEW
   └───┬─────────────────────┘       (git revert to pre-transform tag)
       │Yes
       │
   ┌───▼─────────────────────┐
   │ Check CommonErrors.yaml │
   │ for known error→fix     │
   └───┬─────────────────────┘
       │
   ┌───▼──────────────────┐
   │ Known fix found?     │──Yes──→ Apply deterministic fix → Rebuild
   └───┬──────────────────┘
       │No
       │
   ┌───▼──────────────────┐
   │ Send to AI with:     │
   │ - Error message      │
   │ - Source file context │
   │ - Target framework   │
   │ - Skill file rules   │
   └───┬──────────────────┘
       │
   ┌───▼──────────────────┐
   │ AI generates fix     │
   │ Apply fix            │
   │ Rebuild              │
   └──────────────────────┘
```

### 9.3 Error Categorization

| Error Type         | Example                               | Auto-Fix Strategy           |
|-------------------|---------------------------------------|-----------------------------|
| Missing Namespace  | `CS0234: 'Web' does not exist...`     | CommonErrors.yaml lookup    |
| Package Errors     | `NU1101: Unable to find package...`   | PackageMapping.yaml lookup  |
| API Errors         | `CS1061: 'HttpContext' does not...`   | ApiMigrationSkill.yaml      |
| Config Errors      | `CS0103: 'ConfigurationManager'...`   | ConfigMigrationSkill.yaml   |
| Type Errors        | `CS0246: type 'Page' not found`       | AI-generated fix            |
| Runtime Errors     | Null references (caught in tests)     | AI-generated fix            |

---

## 10. Phase 6 — Functional Testing

### Objective

Ensure the migrated application behaves identically to the legacy version.

### 10.1 Test Types

#### Unit Tests (xUnit + Moq)

Validate:
- Business logic (ProductService, OrderService, etc.)
- Service layer methods
- Data layer (EF Core queries via in-memory provider)

```csharp
[Fact]
public async Task GetProductsAsync_ReturnsAllProducts()
{
    // Arrange
    var context = CreateInMemoryContext();
    var service = new ProductService(context);

    // Act
    var products = await service.GetProductsAsync();

    // Assert
    Assert.NotEmpty(products);
}
```

#### API Tests (WebApplicationFactory)

Validate:
- All routes return correct status codes
- Response payloads match expected schema
- Authentication/authorization works
- Error responses are correct

#### UI Tests (Playwright — optional for POC)

Validate:
- Login flow
- Cart add/remove flow
- Checkout flow end-to-end

### 10.2 Regression Testing Matrix

| Feature          | Legacy Behavior    | Migrated Behavior  | Status |
|-----------------|-------------------|--------------------|--------|
| Product listing  | Returns all items | Same count + data  | ☐      |
| Product search   | Filters by name   | Same results       | ☐      |
| Add to cart      | Persists in session| Persists in cache  | ☐      |
| Checkout         | Creates order     | Same order created | ☐      |
| Login            | Forms auth cookie | JWT token          | ☐      |
| Order history    | Shows user orders | Same order list    | ☐      |

---

## 11. Phase 7 — Reporting Engine

### Objective

Generate enterprise-grade migration reports.

### 11.1 Migration Summary Report

```json
{
  "migrationId": "MIG-2026-001",
  "timestamp": "2026-05-23T22:00:00Z",
  "source": {
    "framework": ".NET Framework 4.8",
    "solution": "LegacyEcommerce.sln",
    "projects": 5
  },
  "target": {
    "framework": ".NET 9",
    "solution": "ModernEcommerce.sln",
    "projects": 3
  },
  "metrics": {
    "filesAnalyzed": 45,
    "filesConverted": 38,
    "filesRequiringManualReview": 7,
    "errorsAutoFixed": 64,
    "autoFixIterationsUsed": 3,
    "buildStatus": "PASSED",
    "testsPassed": 42,
    "testsFailed": 0
  },
  "migrationDuration": "2h 34m",
  "estimatedManualEffortSaved": "85 hours"
}
```

### 11.2 Risk Report

Include:
- High-risk modules with specific file references
- Manual intervention areas with clear instructions
- Unsupported API usages that couldn't be auto-converted
- Security improvements made (SQL injection fixes, etc.)
- Performance improvements (async conversion impact)

### 11.3 Before/After Architecture Diagram

```
BEFORE:                              AFTER:
┌──────────────────┐                ┌──────────────────────┐
│  ASPX Pages      │                │  Razor Pages / API   │
│  (Code Behind)   │                │  Controllers         │
├──────────────────┤                ├──────────────────────┤
│  Business Layer  │                │  Services (DI)       │
│  (Static classes)│                │  (Interfaces + Impl) │
├──────────────────┤                ├──────────────────────┤
│  Data Layer      │                │  EF Core DbContext   │
│  (ADO.NET)       │                │  (Async, LINQ)       │
├──────────────────┤                ├──────────────────────┤
│  SQL Server      │                │  SQL Server          │
│  (Stored Procs)  │                │  (EF Migrations)     │
├──────────────────┤                ├──────────────────────┤
│  Web.config      │                │  appsettings.json    │
│  Forms Auth      │                │  JWT + Identity      │
│  Session State   │                │  Distributed Cache   │
│  IIS Only        │                │  Kestrel / Docker    │
└──────────────────┘                └──────────────────────┘
```

---

## 12. Phase 8 — Enterprise Enhancements + Final Demo

### 12.1 AI Agent Pipeline Architecture

```
Legacy App (input)
 ↓
┌─────────────────────────┐
│  1. Analyzer Agent       │  ← Roslyn + AI: scan, detect, inventory
│     (Deterministic + AI) │
└──────────┬──────────────┘
           ↓
┌──────────┴──────────────┐
│  2. Migration Planner    │  ← AI: generate ordered migration plan
│     Agent                │     using skill files
└──────────┬──────────────┘
           ↓
┌──────────┴──────────────┐
│  3. Transformation Agent │  ← AI: execute code transformations
│     (Module by module)   │     with chunking strategy
└──────────┬──────────────┘
           ↓
┌──────────┴──────────────┐
│  4. Build Validator Agent│  ← Deterministic: dotnet build + parse
└──────────┬──────────────┘
           ↓
┌──────────┴──────────────┐
│  5. Auto Fix Agent       │  ← Hybrid: CommonErrors.yaml first,
│     (Max 5 iterations)   │     then AI for unknown errors
└──────────┬──────────────┘
           ↓
┌──────────┴──────────────┐
│  6. Test Runner Agent    │  ← Deterministic: run tests, report
└──────────┬──────────────┘
           ↓
┌──────────┴──────────────┐
│  7. Report Generator     │  ← AI + Templates: generate reports
└──────────────────────────┘
```

### 12.2 Demo Script

1. Show legacy app running (IIS Express)
2. Run analyzer → show inventory + risk report
3. Trigger migration → show module-by-module progress
4. Show auto-fix loop in action (error → fix → rebuild)
5. Show migrated app running (Kestrel)
6. Show side-by-side functional comparison
7. Show migration report with metrics

---

## 13. Recommended Technologies

| Area               | Technology                    | Notes                                      |
|--------------------|-------------------------------|--------------------------------------------|
| LLM                | Azure OpenAI (GPT-4o / GPT-4.1) | Use GPT-4o for speed, GPT-4.1 for accuracy |
| AI Orchestration   | Semantic Kernel               | .NET native, good for agent pipelines      |
| Static Analysis    | **Roslyn (Microsoft.CodeAnalysis)** | Deterministic code scanning — essential    |
| Embeddings         | Azure OpenAI Embeddings       | For skill file retrieval if library grows   |
| Vector DB          | **SQLite + vector extension** (POC) | Start simple; add Pinecone in enterprise   |
| Build Automation   | dotnet CLI + MSBuild          | For build/test loop                        |
| CI/CD              | Azure DevOps Pipelines        | Or GitHub Actions                          |
| Functional Tests   | xUnit + Playwright            |                                            |
| Backend            | ASP.NET Core 9                |                                            |
| Database           | SQL Server (LocalDB for POC)  |                                            |

---

## 14. Recommended Repository Structure

```
AI-Migration-Framework/
│
├── src/
│   ├── Analyzer/                  ← Roslyn analyzer + AI analysis
│   │   ├── RoslynAnalyzer/
│   │   └── AIAnalyzer/
│   ├── Orchestrator/              ← Semantic Kernel agent pipeline
│   ├── Transformer/               ← Code transformation engine
│   ├── Validator/                 ← Build + test validation
│   └── Reporter/                  ← Report generation
│
├── skills/
│   ├── MasterSkill.yaml
│   ├── AnalyzeSkill.yaml
│   ├── CommonErrors.yaml
│   ├── PackageMapping.yaml
│   └── ... (other skill files)
│
├── samples/
│   ├── LegacyEcommerce/          ← Sample legacy app (Phase 1)
│   └── ModernEcommerce/          ← Expected output (reference)
│
├── tests/
│   ├── Analyzer.Tests/
│   ├── Transformer.Tests/
│   └── Integration.Tests/
│
├── docs/
│   └── guide.md                   ← This document
│
├── reports/                       ← Generated migration reports
├── build-logs/                    ← Build output logs
├── AI-Migration-Framework.sln
└── README.md
```

---

## 15. Prompt Engineering Strategy

### BAD Prompt
```
Migrate this app to .NET 9
```

### GOOD Prompt
```
You are a .NET migration expert. Analyze the provided ASP.NET Web Forms
code-behind file.

Context:
- Source: .NET Framework 4.8, ASP.NET Web Forms
- Target: .NET 9, ASP.NET Core Razor Pages
- This file is: Products.aspx.cs (Product listing page)

Tasks:
1. Preserve ALL business logic exactly
2. Convert Web Forms event handlers to Razor PageModel methods
3. Replace System.Web dependencies with ASP.NET Core equivalents
4. Convert ADO.NET data access to EF Core async methods
5. Add proper dependency injection
6. Convert sync methods to async
7. Return compile-ready C# code only

Rules:
- Do NOT add placeholder comments like "// TODO"
- Do NOT skip any method
- Include all required using statements
- Use IActionResult return types for page handlers
```

### Chunking Prompt (for large files)
```
I'm migrating a large code-behind file method by method.

Class context:
- Class: ProductsPage : System.Web.UI.Page
- Fields: [list fields]
- This class uses: Session, ConfigurationManager, SqlConnection

Transform ONLY this method:
[paste single method]

Keep the method signature compatible with the target class structure.
Return only the transformed method body.
```

---

## 16. Enterprise Best Practices

### NEVER:
- Attempt one-shot full-solution migration
- Skip build validation after transformation
- Ignore dependency mapping
- Skip testing
- Send entire solutions to LLM in one prompt
- Trust AI output without build verification

### ALWAYS:
- Migrate **module-by-module**
- **Git snapshot** before each transformation
- Validate build after **every** transformation step
- Use **Roslyn for detection**, AI for transformation
- Store migration patterns in **reusable skill files**
- Maintain migration reports
- Set a **max iteration cap** on auto-fix loops (5)
- **Chunk large files** for LLM processing
- Keep a **rollback path** for every transformation

---

## 17. Expected POC Outcome

At the end of the POC, the system should:

- ✅ Analyze a legacy ASP.NET Web Forms application in < 2 minutes
- ✅ Detect migration complexity with 95%+ accuracy (via Roslyn)
- ✅ Generate ordered migration plans per module
- ✅ Automatically transform 80%+ of code without manual intervention
- ✅ Fix build issues automatically (60%+ error resolution rate)
- ✅ Pass all functional regression tests
- ✅ Generate comprehensive modernization reports
- ✅ Reduce estimated migration effort by 60–80%

---

## 18. Long-Term Enterprise Vision

Future enhancements (post-POC):

| Enhancement                    | Complexity | Value |
|-------------------------------|-----------|-------|
| Multi-solution migration       | Medium    | High  |
| WCF to gRPC/REST migration    | High      | High  |
| VB.NET → C# conversion        | Medium    | Medium|
| WinForms → Blazor/MAUI        | High      | High  |
| Cloud-native modernization     | High      | High  |
| Kubernetes deployment gen      | Medium    | Medium|
| Security vulnerability fix     | Medium    | High  |
| Performance optimization agent | Medium    | Medium|
| Fine-tuned model for .NET migration | High | High  |

---

## 19. Key Differences from Original Guide (v1 → v2)

| Area | v1 | v2 (This Guide) |
|------|-----|-----------------|
| Source Framework | .NET 4.0 | **.NET 4.8** (realistic) |
| Target Framework | .NET 8 | **.NET 9** (current) |
| Analysis Engine | AI only | **Roslyn + AI hybrid** |
| Session Migration | All → JWT | **JWT for auth, Distributed Cache for data** |
| Vector DB | Pinecone | **SQLite for POC**, Pinecone later |
| Error Handling | Not specified | **CommonErrors.yaml** with known fixes |
| Rollback Strategy | None | **Git snapshots** before each transform |
| Context Management | Not addressed | **Chunking strategy** for large files |
| Timeline | 8 weeks | **10–12 weeks** (realistic) |
| Auto-fix Loop | Unlimited | **Max 5 iterations** with fallback |
| .NET Upgrade Assistant | Not mentioned | **Referenced as baseline** |
| Database Setup | Not included | **Full SQL scripts included** |

---

## 20. Final Recommendation

**Start small, validate continuously, and gradually increase migration complexity.**

Focus your first sprint on:
1. Build the legacy app (Phase 1) — this is your test fixture
2. Get one module (Products) migrating end-to-end
3. Then expand to Cart, Orders, Users

The framework's value is proven when it can migrate a module, fix its own build errors, and pass functional tests — all without human intervention.
