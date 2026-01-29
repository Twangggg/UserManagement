using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UserManagement.Application.Interfaces;
using UserManagement.Infrastructure.Persistence;
using UserManagement.Infrastructure.Security;

namespace UserManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")
                    );
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            var jwtSettings = configuration.GetSection("Jwt");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
                AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!)
                    )
                    };
                });

            //JWT Configuration
            services.Configure<JwtSettings>(
                configuration.GetSection("Jwt"));

            // 1. Phải có cái này để dùng được IHttpContextAccessor
            services.AddHttpContextAccessor();
            // 2. Đăng ký Service
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.AddScoped<ITokenService, JwtTokenService>();



            return services;
        }
    }
}
