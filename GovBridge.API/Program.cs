using A.StoreApp.Infrastructure;
using A.StoreApp.Infrastructure.Middlewares;
using A.StoreApp.Infrastructure.Security;
using DAL.SqlServer;
using Domain.Entities;
using Domain.Enums;
using Domain.Extensions;
using GovBridge.Application.Abstractions;
using GovBridge.Application.Security;
using GovBridge.Application.Services;
using Microsoft.OpenApi.Models;
using Repository.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. SERVICES CONFIGURATION
// ============================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// --- 🌐 CORS KONFİQURASİYASI (Tam Təhlükəsiz və Genişləndirilmiş) ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("GovBridgeCors", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://localhost:5174",
                "http://localhost:5175" // 👈 Sənin cari portun bura əlavə edildi!
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // SignalR və ya Auth üçün vacibdir
    });
});

// --- 🛡️ SWAGGER KONFİQURASİYASI ---
builder.Services.AddSwaggerGen(opt =>
{
    opt.SwaggerDoc("v1", new OpenApiInfo { Title = "GovBridge User API", Version = "v1", Description = "Vətəndaşlar üçün rəsmi xidmətlər" });
    opt.SwaggerDoc("admin", new OpenApiInfo { Title = "GovBridge Admin API", Version = "v1", Description = "Yalnız Adminlər üçün strateji idarəetmə" });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "JWT Authentication",
        Description = "Bura sadəcə tokeni daxil edin",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    opt.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
    opt.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, new string[] { } }
    });
});

// --- ⚙️ CORE SERVICES ---
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IAuthService).Assembly));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISentEmailService, SentEmailService>();

// 🔑 Authentication Dependency (JWT Ayarları)
builder.Services.AddAuthenticationDependency(builder.Configuration);

// 🛠️ SYSTEM UTILS
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, HttpUserContext>();
builder.Services.AddSqlServerServices(builder.Configuration.GetConnectionString("DefaultConnection")!);

var app = builder.Build();

// ============================================================
// 2. PIPELINE (SIRALAMA DÖVLƏT ƏHƏMİYYƏTLİDİR!)
// ============================================================

// 1. Error Handling hər zaman ən başda olmalıdır!
app.UseMiddleware<ExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/swagger/v1/swagger.json", "User API Portal");
        opt.SwaggerEndpoint("/swagger/admin/swagger.json", "Admin Strategic API");
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🚀 2. CORS: Routing-dən sonra, Auth-dan əvvəl gəlməlidir!
app.UseCors("GovBridgeCors");

// 🛡️ 3. Təhlükəsizlik Zənciri
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();