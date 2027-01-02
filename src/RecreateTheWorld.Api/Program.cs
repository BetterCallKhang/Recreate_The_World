using System.Reflection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RecreateTheWorld.Api.Core.Common.Configuration;
using RecreateTheWorld.Api.Core.Common.Responses;
using RecreateTheWorld.Api.Core.Extensions;
using RecreateTheWorld.Api.Core.Middleware;
using RecreateTheWorld.Api.Core.Persistence;
using RecreateTheWorld.Api.Features.Auth;
using RecreateTheWorld.Api.Features.Inventory;
using RecreateTheWorld.Api.Features.Items;
using RecreateTheWorld.Api.Features.SaveSlots;
using RecreateTheWorld.Api.Features.Characters;

var builder = WebApplication.CreateBuilder(args);

Program.ConfigureServices(builder);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Recreate The World API v1");
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Ok(new { status = "ok" }));
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

public partial class Program
{
    public static void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddEndpointsApiExplorer();

        var mvcBuilder = builder.Services.AddControllers();
        // Khi chạy qua Swashbuckle CLI, entry assembly là tool nên phải nạp controller từ API assembly.
        if (Assembly.GetEntryAssembly() != typeof(Program).Assembly)
        {
            mvcBuilder.AddApplicationPart(typeof(Program).Assembly);
        }

        mvcBuilder.ConfigureApiBehaviorOptions(options =>
        {
            options.InvalidModelStateResponseFactory = context => new ObjectResult(
                ValidationProblemFactory.Create(context.HttpContext, context.ModelState)
            )
            {
                StatusCode = StatusCodes.Status400BadRequest,
                ContentTypes = { "application/problem+json" },
            };
        });

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(
                "v1",
                new OpenApiInfo
                {
                    Title = "Recreate The World API",
                    Version = "0.3.0",
                    Description = "Tài liệu API sinh từ code bằng Swashbuckle.",
                    License = new OpenApiLicense { Name = "Proprietary" },
                }
            );

            options.EnableAnnotations();
            options.OperationFilter<SwaggerProblemDetailsOperationFilter>();

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Nhập JWT access token dạng Bearer.",
                }
            );

            options.AddServer(
                new OpenApiServer { Url = "/", Description = "Same origin (current host/port)" }
            );

            var apiAssembly = typeof(Program).Assembly;
            var xmlFileName = $"{apiAssembly.GetName().Name}.xml";
            var xmlPath = Path.Combine(
                Path.GetDirectoryName(apiAssembly.Location) ?? AppContext.BaseDirectory,
                xmlFileName
            );
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DBConnection"))
        );

        var corsAllowedOrigins = builder
            .Configuration.GetSection("Cors:AllowedOrigins")
            .Get<string[]>()
            ?.Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (corsAllowedOrigins is null || corsAllowedOrigins.Length == 0)
        {
            var corsAllowedOriginsRaw = builder.Configuration["Cors:AllowedOrigins"];
            corsAllowedOrigins = string.IsNullOrWhiteSpace(corsAllowedOriginsRaw)
                ? []
                : corsAllowedOriginsRaw
                    .Split(
                        ',',
                        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
                    )
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();
        }

        if (corsAllowedOrigins.Length > 0)
        {
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins(corsAllowedOrigins).AllowAnyHeader().AllowAnyMethod();
                });
            });
        }

        var jwtOptions =
            builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? new JwtOptions();
        if (string.IsNullOrWhiteSpace(jwtOptions.Key))
        {
            throw new InvalidOperationException("JWT key 'Jwt:Key' is not configured.");
        }

        builder.Services.Configure<JwtOptions>(
            builder.Configuration.GetSection(JwtOptions.SectionName)
        );

        builder.Services.AddAuthFeature();
        builder.Services.AddCharactersFeature();
        builder.Services.AddInventoryFeature();
        builder.Services.AddItemsFeature();
        builder.Services.AddSaveSlotsFeature();

        builder
            .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        System.Text.Encoding.UTF8.GetBytes(jwtOptions.Key)
                    ),
                    // Contract yêu cầu access token hết hạn chính xác sau 15 phút.
                    ClockSkew = TimeSpan.Zero,
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        // Refresh token dùng cùng key/issuer nên phải chặn không cho gọi API như access token.
                        var tokenType = context.Principal?.FindFirst("token_type")?.Value;
                        if (!string.Equals(tokenType, "access", StringComparison.Ordinal))
                        {
                            context.Fail("Token không phải access token.");
                        }

                        return Task.CompletedTask;
                    },
                };
            });

        builder.Services.AddAuthorization();
    }
}
