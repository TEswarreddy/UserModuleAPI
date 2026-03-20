using Microsoft.EntityFrameworkCore;
using UserModuleAPI.DataLayer;
using UserModuleAPI.Middleware;
using UserModuleAPI.Configurations;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UserModuleAPI.Services;
using UserModuleAPI.Services.LoyaltyServices;
using UserModuleAPI.Helpers;
using Microsoft.AspNetCore.Authorization;
using UserModuleAPI.Configurations.Security;
using Microsoft.OpenApi.Models;
using UserModuleAPI.Configurations.Context;
using UserModuleAPI.Repositories.Interfaces.Commands;
using UserModuleAPI.Repositories.Interfaces.Queries;
using UserModuleAPI.Repositories.Interfaces;
using UserModuleAPI.Repositories.Commands;
using UserModuleAPI.Repositories.Queries;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "UserModuleAPI",
        Version = "v1"
    });

    // Add JWT Authentication Support
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {your token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


//Authentication
builder.Services
    .AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection("JwtSettings"))
    .ValidateDataAnnotations()
    .Validate(settings => settings.Key.Length >= 32,
              "JWT Key must be at least 32 characters long.")
    .ValidateOnStart();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        var jwtSettings = builder.Configuration
            .GetSection("JwtSettings")
            .Get<JwtSettings>();

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key))
            };
    });

builder.Services.AddAuthorization();

//user context
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();
//policy permission
builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();

builder.Services.AddSingleton<IAuthorizationPolicyProvider, DynamicPermissionPolicyProvider>();

//DB Data
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
    
//services DI
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IUserProfileService,UserProfileService>();
builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<IRoleService,RoleService>();

builder.Services.AddScoped<ILoyaltyService, LoyaltyService>();
builder.Services.AddScoped<ILoyaltyAccountService,LoyaltyAccountService>();
builder.Services.AddScoped<IPointsEngineService,PointsEngineService>();
builder.Services.AddScoped<IRedemptionService,RedemptionService>();
builder.Services.AddScoped<ITierService,TierService>();

builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IPermissionService,PermissionService>();
builder.Services.AddScoped<ITokenService,TokenService>();
builder.Services.AddScoped<IAccountSecurityService,AccountSecurityService>();
builder.Services.AddScoped<IRefreshTokenService,RefreshTokenService>();
builder.Services.AddScoped<IUserRoleService,UserRoleService>();
builder.Services.AddScoped<IRolePermissionService,RolePermissionService>();
//Repositorys DI
// USER
builder.Services.AddScoped<IUserCommandRepository, UserCommandRepository>();
builder.Services.AddScoped<IUserQueryRepository, UserQueryRepository>();

// USER PROFILE
builder.Services.AddScoped<IUserProfileCommandRepository, UserProfileCommandRepository>();
builder.Services.AddScoped<IUserProfileQueryRepository, UserProfileQueryRepository>();

// ROLE
builder.Services.AddScoped<IRoleCommandRepository, RoleCommandRepository>();
builder.Services.AddScoped<IRoleQueryRepository, RoleQueryRepository>();

// PERMISSION
builder.Services.AddScoped<IPermissionCommandRepository, PermissionCommandRepository>();
builder.Services.AddScoped<IPermissionQueryRepository, PermissionQueryRepository>();

// USER ROLE
builder.Services.AddScoped<IUserRoleCommandRepository, UserRoleCommandRepository>();
builder.Services.AddScoped<IUserRoleQueryRepository, UserRoleQueryRepository>();

// ROLE PERMISSION
builder.Services.AddScoped<IRolePermissionCommandRepository, RolePermissionCommandRepository>();
builder.Services.AddScoped<IRolePermissionQueryRepository, RolePermissionQueryRepository>();

// REFRESH TOKEN
builder.Services.AddScoped<IRefreshTokenCommandRepository, RefreshTokenCommandRepository>();
builder.Services.AddScoped<IRefreshTokenQueryRepository, RefreshTokenQueryRepository>();

// LOYALTY ACCOUNT
builder.Services.AddScoped<ILoyaltyAccountCommandRepository, LoyaltyAccountCommandRepository>();
builder.Services.AddScoped<ILoyaltyAccountQueryRepository, LoyaltyAccountQueryRepository>();

// LOYALTY TIER
builder.Services.AddScoped<ILoyaltyTierCommandRepository, LoyaltyTierCommandRepository>();
builder.Services.AddScoped<ILoyaltyTierQueryRepository, LoyaltyTierQueryRepository>();

// AUDIT LOG
builder.Services.AddScoped<IAuditLogCommandRepository, AuditLogCommandRepository>();
builder.Services.AddScoped<IAuditLogQueryRepository, AuditLogQueryRepository>();

// UNIT OF WORK
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
//Helpers DI
builder.Services.AddScoped<IJwtHelper,JwtHelper>();
builder.Services.AddScoped<IPasswordHasher,BCryptPasswordHasher>();



//BUILD APP FIRST
var app = builder.Build();


//SEEDER 
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await new DbInitializer().SeedAsync(context);
}


// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//added user defined middleware
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();