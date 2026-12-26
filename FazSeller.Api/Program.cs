using FazSeller.Api.Middlewares;
using FazSeller.Api.Services;
using FazSeller.Application.Interfaces;
using FazSeller.Application.IRepository;
using FazSeller.Application.UseCases.Auth;
using FazSeller.Application.UseCases.Brands;
using FazSeller.Application.UseCases.Catalogs;
using FazSeller.Application.UseCases.Categories;
using FazSeller.Application.UseCases.Companies;
using FazSeller.Application.UseCases.Imports.ProductPlatforms;
using FazSeller.Application.UseCases.Imports.Products;
using FazSeller.Application.UseCases.Planes;
using FazSeller.Application.UseCases.PlatformAccounts;
using FazSeller.Application.UseCases.PlatformPricing;
using FazSeller.Application.UseCases.Platforms;
using FazSeller.Application.UseCases.Products;
using FazSeller.Application.UseCases.ProductsPlaform;
using FazSeller.Application.UseCases.Purchases;
using FazSeller.Application.UseCases.Sales;
using FazSeller.Application.UseCases.Skus;
using FazSeller.Application.UseCases.Subscriptions;
using FazSeller.Application.UseCases.Supplies;
using FazSeller.Application.UseCases.Users;
using FazSeller.Application.UseCases.Warehouses;
using FazSeller.Infrastructure.Imports.ProductPlatforms;
using FazSeller.Infrastructure.Imports.Products;
using FazSeller.Infrastructure.Integrations.Pdf;
using FazSeller.Infrastructure.Persistence;
using FazSeller.Infrastructure.Persistence.Repositories;
using FazSeller.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
//  BASE DE DATOS (PostgreSQL + snake_case)
// ============================================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration
        .GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());

// ============================================================
// CONTROLLERS + SERIALIZACIÓN JSON
// ============================================================
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// ============================================================
// AUTENTICACIÓN JWT
// ============================================================
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ============================================================
// USUARIO ACTUAL (companyId / userId / role desde el JWT)
// ============================================================
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// ============================================================
// REPOSITORIOS + UNIT OF WORK
// ============================================================
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IPlatformRepository, PlatformRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IPlatformAccountRepository, PlatformAccountRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IExcelProductImportReader, ExcelProductImportReader>();
builder.Services.AddScoped<IProductPlatformRepository, ProductPlatformRepository>();
builder.Services.AddScoped<IExcelProductPlatformImportReader, ExcelProductPlatformImportReader>();
builder.Services.AddScoped<IPurchaseRepository, PurchaseRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBrandRepository, BrandRepository>();
builder.Services.AddScoped<ISkuRuleRepository, SkuRuleRepository>();
builder.Services.AddScoped<ICatalogRepository, CatalogRepository>();
builder.Services.AddScoped<IPlatformPricingRuleRepository, PlatformPricingRuleRepository>();
builder.Services.AddScoped<IExecutionRepository, ExecutionRepository>();

// ============================================================
// SERVICIOS DE SEGURIDAD (Hash + JWT)
// ============================================================
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
builder.Services.Configure<EncryptionSettings>(builder.Configuration.GetSection("Encryption"));
builder.Services.AddScoped<IEncryptionService, AesEncryptionService>();

// ============================================================
// SERVICIO PDF (fazseller-pdf)
// ============================================================
var pdfServiceSection = builder.Configuration.GetSection("PdfService");
builder.Services.Configure<PdfServiceSettings>(pdfServiceSection);
builder.Services.AddHttpClient<ICatalogPdfClient, CatalogPdfClient>(client =>
    client.Timeout = TimeSpan.FromSeconds(
        (pdfServiceSection.Get<PdfServiceSettings>() ?? new PdfServiceSettings()).TimeoutSeconds));

// ============================================================
// CASOS DE USO
// ============================================================
builder.Services.AddScoped<ICompanyUseCases, CompanyUseCases>();
builder.Services.AddScoped<IPlanUseCases, PlanUseCases>();
builder.Services.AddScoped<IPlatformUseCases, PlatformUseCases>();
builder.Services.AddScoped<IAuthUseCases, AuthUseCase>();
builder.Services.AddScoped<ISubscriptionUseCases, SubscriptionUseCases>();
builder.Services.AddScoped<IPlatformAccountUseCases, PlatformAccountUseCases>();
builder.Services.AddScoped<IProductUseCases, ProductUseCases>();
builder.Services.AddScoped<IImportProductsUseCase, ImportProductsUseCase>();
builder.Services.AddScoped<IProductPlatformUseCases, ProductPlatformUseCases>();
builder.Services.AddScoped<IImportProductPlatformsUseCase, ImportProductPlatformsUseCase>();
builder.Services.AddScoped<IUserUseCases, UserUseCases>();
builder.Services.AddScoped<IPurchaseUseCases, PurchaseUseCases>();
builder.Services.AddScoped<ISaleUseCases, SaleUseCases>();
builder.Services.AddScoped<ISupplierUseCases, SupplierUseCases>();
builder.Services.AddScoped<IWarehouseUseCases, WarehouseUseCases>();
builder.Services.AddScoped<ICategoryUseCases, CategoryUseCases>();
builder.Services.AddScoped<IBrandUseCases, BrandUseCases>();
builder.Services.AddScoped<ISkuRuleUseCases, SkuRuleUseCases>();
builder.Services.AddScoped<ISkuGenerator, SkuGenerator>();
builder.Services.AddScoped<ICatalogUseCases, CatalogUseCases>();
builder.Services.AddScoped<IListingPricingService, ListingPricingService>();
builder.Services.AddScoped<IPlatformPricingRuleUseCases, PlatformPricingRuleUseCases>();

// ============================================================
// MANEJO GLOBAL DE EXCEPCIONES
// ============================================================
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


// ============================================================
// CORS
// ============================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ============================================================
// PIPELINE HTTP
// ============================================================

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("Frontend");

// El orden importa: Authentication SIEMPRE antes de Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();