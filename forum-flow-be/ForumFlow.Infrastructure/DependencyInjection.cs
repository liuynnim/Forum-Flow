using System.Text;
using System.Text.Json;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Application.Common.Models;
using ForumFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace ForumFlow.Infrastructure;

public static class DependencyInjection
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    //extension method
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
            )
        );

        // DB Service
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>()
        );

        // Auth service
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // ── JWT Authentication Registration ────────────────────────────
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey chưa được cấu hình!");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    if (context.Response.HasStarted)
                        return;

                    bool isExpired = context.AuthenticateFailure is SecurityTokenExpiredException;
                    var envelope = ApiResponse<object>.Fail(
                        code: isExpired ? "TOKEN_EXPIRED" : "UNAUTHORIZED",
                        message: isExpired
                            ? "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!"
                            : "Bạn cần đăng nhập để thực hiện hành động này!"
                    );

                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json; charset=utf-8";
                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(envelope, JsonOptions)
                    );
                },
                OnForbidden = async context =>
                {
                    if (context.Response.HasStarted)
                        return;

                    var envelope = ApiResponse<object>.Fail(
                        code: "FORBIDDEN",
                        message: "Bạn không có quyền thực hiện hành động này!"
                    );

                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json; charset=utf-8";
                    await context.Response.WriteAsync(
                        JsonSerializer.Serialize(envelope, JsonOptions)
                    );
                }
            };
        });

        return services;
    }
}
