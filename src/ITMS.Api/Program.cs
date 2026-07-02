using System.Text;
using ITMS.Api.Auth;
using ITMS.Api.Middleware;
using ITMS.Api.Services;
using ITMS.Application.Common;
using ITMS.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(builder.Configuration);

// --- Authentication ---
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// --- Authorization policies (defined once, used by every module) ---
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin",      p => p.RequireRole("Admin"))
    .AddPolicy("Technician", p => p.RequireRole("Admin", "Technician"))
    .AddPolicy("Manager",    p => p.RequireRole("Admin", "Manager"))
    .AddPolicy("EndUser",    p => p.RequireRole("Admin", "Technician", "Manager", "EndUser"));

builder.Services.AddCors(o => o.AddPolicy("client", p => p
    .WithOrigins("http://localhost:5173")   // Vite dev server
    .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();   // interactive docs at /scalar/v1
}
app.UseCors("client");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();