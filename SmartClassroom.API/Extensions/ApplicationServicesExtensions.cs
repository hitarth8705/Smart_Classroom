using Microsoft.EntityFrameworkCore;
using SmartClassroom.Core.Interfaces;
using SmartClassroom.Infrastructure.Data;
using SmartClassroom.Infrastructure.Identity;
using SmartClassroom.Infrastructure.Repositories;

namespace SmartClassroom.API.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration config)
        {
            // services.AddDbContext<ApplicationDbContext>(opt =>
            // {
            //     opt.UseSqlite(config.GetConnectionString("DefaultConnection"));
            // });

            services.AddSingleton<JsonDb>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUnitOfWork, JsonUnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(JsonRepository<>));

            services.AddCors(opt =>
            {
                opt.AddPolicy("CorsPolicy", policy =>
                {
                    policy.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200", "http://localhost:4201");
                });
            });

            return services;
        }
    }
}
