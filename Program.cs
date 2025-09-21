using AngularDemoAPI.Configuration;
using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Data.Interfaces;
using AngularDemoAPI.Data.Repositories;
using AngularDemoAPI.Data.Repositories;
using AngularDemoAPI.Middleware;
using AngularDemoAPI.Middleware;
using AngularDemoAPI.Services;
using AngularDemoAPI.Services;
using AngularDemoAPI.Services.Interfaces;
using AngularDemoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// 1. Configure Serilog
// ---------------------------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();

// ---------------------------
// 2. Add Services
// ---------------------------
builder.Services.AddControllers();

// ---------------------------
// 3. Configure CORS
// ---------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Angular dev server
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// 4. Configure JWT Authentication
// ---------------------------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false; // true in production
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

//// ---------------------------
//// 4. Configure JWT Authentication
//// ---------------------------
//var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
//var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.RequireHttpsMetadata = false; // true in production
//        options.SaveToken = true;
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(key),
//            ValidateIssuer = true,
//            //ValidIssuer = builder.Configuration["Jwt:Issuer"],
//            ValidIssuer = jwtSettings.Issuer,
//            ValidateAudience = true,
//            //ValidAudience = builder.Configuration["Jwt:Audience"],
//            ValidAudience = jwtSettings.Audience,
//            ValidateLifetime = true,
//            ClockSkew = TimeSpan.Zero
//        };
//    });

// ---------------------------
// 5. Register Repositories & Services
// ---------------------------
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// ---------------------------
// 6. Configure Swagger
// ---------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Order Management API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ---------------------------
// 7. Middleware Pipeline
// ---------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

// **Important**: do NOT redirect HTTPS in dev
// app.UseHttpsRedirection();

app.UseRouting();

// **CORS must be before authentication/authorization**
app.UseCors("AllowAngularApp");

app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// ---------------------------
// 8. Handle preflight OPTIONS globally (optional, safety)
// ---------------------------
app.Use(async (context, next) =>
{
    if (context.Request.Method == "OPTIONS")
    {
        context.Response.StatusCode = 200;
        await context.Response.CompleteAsync();
        return;
    }
    await next();
});

app.Run();


//var builder = WebApplication.CreateBuilder(args);

//// Configure Serilog
//Log.Logger = new LoggerConfiguration()
//    .ReadFrom.Configuration(builder.Configuration)
//    .CreateLogger();

//builder.Host.UseSerilog();

//// Add services to the container
//builder.Services.AddControllers();

//// Configure CORS
////builder.Services.AddCors(options =>
////{
////    options.AddPolicy("AllowAngularApp",
////        policy =>
////        {
////            policy.WithOrigins(builder.Configuration["CorsOrigins"] ?? "http://localhost:4200")
////                  .AllowAnyHeader()
////                  .AllowAnyMethod()
////                  .AllowCredentials();
////        });
////});
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowAngularApp", policy =>
//    {
//        policy.WithOrigins("http://localhost:4200")
//              .AllowAnyHeader()
//              .AllowAnyMethod()
//              .AllowCredentials()
//              .SetIsOriginAllowed(origin => true); // Allow all origins for development
//    });
//});

//// Configure JWT Authentication
//var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
//var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//    options.RequireHttpsMetadata = false; // Set to true in production
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuerSigningKey = true,
//        IssuerSigningKey = new SymmetricSecurityKey(key),
//        ValidateIssuer = true,
//        ValidIssuer = builder.Configuration["Jwt:Issuer"],
//        ValidateAudience = true,
//        ValidAudience = builder.Configuration["Jwt:Audience"],
//        ValidateLifetime = true,
//        ClockSkew = TimeSpan.Zero
//    };
//});

//// Register services
//builder.Services.AddScoped<IUserRepository, UserRepository>();
//builder.Services.AddScoped<IOrderRepository, OrderRepository>();
//builder.Services.AddScoped<IAuthService, AuthService>();
//builder.Services.AddScoped<IOrderService, OrderService>();
//builder.Services.AddScoped<ITokenService, TokenService>();

//// Configure Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Order Management API", Version = "v1" });

//    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
//        Name = "Authorization",
//        In = ParameterLocation.Header,
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer"
//    });

//    c.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            Array.Empty<string>()
//        }
//    });
//});

//var app = builder.Build();

//// Configure the HTTP request pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseSerilogRequestLogging();

//app.UseMiddleware<ErrorHandlingMiddleware>();
//app.UseMiddleware<RequestLoggingMiddleware>();

//app.UseHttpsRedirection();
//app.UseRouting();
//app.UseCors("AllowAngularApp");
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();
