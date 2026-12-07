using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OfficerService.Data;
using OfficerService.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Database Context (MySQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<OfficerDbContext>(options =>
    options.UseMySQL(connectionString));

// 2. Register MemoryCache, Business Logic Layer (BLL) & Inter-Service HttpClients
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IOfficerAuthService, OfficerAuthService>();
builder.Services.AddScoped<IGuidelineService, GuidelineService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();
builder.Services.AddScoped<IVerificationService, VerificationService>();
builder.Services.AddScoped<IComplianceService, ComplianceService>();
builder.Services.AddScoped<IOfficerDashboardService, OfficerDashboardService>();
builder.Services.AddScoped<IOfficerProfileService, OfficerProfileService>();

builder.Services.AddHttpClient("FarmerService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:FarmerService"] ?? "https://localhost:7231/");
});

builder.Services.AddHttpClient("SupplierService", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:SupplierService"] ?? "https://localhost:7232/");
});

// 3. Register Controllers
builder.Services.AddControllers();

// 4. OpenAPI + Swagger JWT Security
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

// 5. CORS Configuration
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

// 6. Read JWT Settings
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

// 7. Decode Base64 Secret Key
var keyBytes = Convert.FromBase64String(jwtKey);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "JWT key must be at least 32 bytes.");
}

// 8. JWT Authentication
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

// 9. Authorization
builder.Services.AddAuthorization();

// 10. Build Application
var app = builder.Build();

// 11. Swagger UI
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "OfficerService API v1");
    });
}

// 12. Middleware
app.UseRouting();

app.UseCors("AgriConnectUI");

app.UseAuthentication();

app.UseAuthorization();

// 13. Map Controllers
app.MapControllers();

app.Run();