using System.Text;
using CadastroUsuario.Domain.Interfaces;
using CadastroUsuario.Infrastructure.Db;
using CadastroUsuario.Infrastructure.Persistence;
using CadastroUsuario.Infrastructure.Token;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace CadastroUsuario.Infrastructure;

public static class ServiceInfrastructureExtension
{
    extension(IServiceCollection services)
    {
        public void MapInfrastructureServices(IConfiguration config)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddSingleton<ITokenService, TokenService>();

            string connectionString = config
                .GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found");
            
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));
        }

        public void MapJwtServices(IConfiguration config)
        {
            var jwtSection = config.GetSection("JwtSettings");

            services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSection["Issuer"],
                        ValidAudience = jwtSection["Audience"],
                        ClockSkew = TimeSpan.Zero,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["SecretKey"]!))
                    };
                });

            services.AddAuthorizationBuilder()
                .AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
        }
    }
}