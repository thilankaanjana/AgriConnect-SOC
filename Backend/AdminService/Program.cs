using AdminService.Data;
using AdminService.Models;
using AdminService.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// STEP 1: Register Database Context (MySQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseMySQL(connectionString));

// STEP 2: Register MemoryCache, Business Logic Layer (BLL) & Inter-Service HttpClients
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAdminProfileService, AdminProfileService>();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddScoped<ITransactionMonitoringService, TransactionMonitoringService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();

builder.Services.AddHttpClient("FarmerService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:FarmerService"] ?? "https://localhost:7231/");
});

builder.Services.AddHttpClient("SupplierService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:SupplierService"] ?? "https://localhost:7232/");
});

builder.Services.AddHttpClient("OfficerService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:OfficerService"] ?? "https://localhost:7233/");
});

// STEP 3: Register API Controllers
builder.Services.AddControllers();

// STEP 4: OpenAPI and JWT Swagger Configuration
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer(
        (document, context, cancellationToken) =>
        {
            document.Components ??= new OpenApiComponents();

            document.Components.SecuritySchemes =
                new Dictionary<string, IOpenApiSecurityScheme>
                {
                    ["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header
                    }
                };

            return Task.CompletedTask;
        });

    options.AddOperationTransformer(
        (operation, context, cancellationToken) =>
        {
            var metadata =
                context.Description.ActionDescriptor
                    .EndpointMetadata;

            bool requiresAuth =
                metadata.OfType<IAuthorizeData>().Any();

            bool allowsAnonymous =
                metadata.OfType<IAllowAnonymous>().Any();

            if (requiresAuth && !allowsAnonymous)
            {
                operation.Security ??=
                    new List<OpenApiSecurityRequirement>();

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer", context.Document)] =
                            new List<string>()
                    });
            }

            return Task.CompletedTask;
        });
});

// STEP 5: CORS for AgriConnect Web UI
builder.Services.AddCors(options =>
{
    options.AddPolicy("AgriConnectUI", policy =>
    {
        policy.WithOrigins(
                "https://localhost:44332",
                "http://localhost:10132"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// STEP 6: Read JWT Settings
var jwtIssuer =
    builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "JWT Issuer is missing.");

var jwtAudience =
    builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "JWT Audience is missing.");

var jwtKey =
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "JWT Key is missing.");

// STEP 7: Decode Base64 Secret Key
var keyBytes = Convert.FromBase64String(jwtKey);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT key must contain at least 32 bytes.");
}

// STEP 8: JWT Authentication
builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                RequireExpirationTime = true,

                ValidateIssuerSigningKey = true,
                RequireSignedTokens = true,

                IssuerSigningKey =
                    new SymmetricSecurityKey(keyBytes),

                ValidAlgorithms = new[]
                {
                    SecurityAlgorithms.HmacSha256
                },

                RoleClaimType = "role",
                NameClaimType = "sub",

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });

// STEP 9: Authorization
builder.Services.AddAuthorization();

// STEP 10: Build Application
var app = builder.Build();

// Seed Default Admin Account if none exists
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AdminDbContext>();
    if (!db.Admins.Any())
    {
        var hasher = new PasswordHasher<Admin>();
        var defaultAdmin = new Admin
        {
            FirstName = "System",
            LastName = "Administrator",
            ContactNo = "0701234567",
            Email = "admin@agriconnect.lk",
            Address = "Colombo 07",
            District = "Colombo",
            AccountStatus = "Active",
            CreatedAt = DateTime.UtcNow
        };
        defaultAdmin.Password = hasher.HashPassword(defaultAdmin, "Admin123!");
        db.Admins.Add(defaultAdmin);
        db.SaveChanges();
    }
}

// STEP 11: Swagger UI - Development Only
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "AdminService API v1");
    });
}

// STEP 12: Middleware
app.UseRouting();

app.UseCors("AgriConnectUI");

app.UseAuthentication();

app.UseAuthorization();

// STEP 13: Map Controllers
app.MapControllers();

// STEP 14: Run API
app.Run();