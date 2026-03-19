using DAL.Data;
using DAL.Models;
using DAL.Repository.Implementation;
using DAL.Repository.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DAL
{
    public static class AddDalExt
    {
        public static IServiceCollection AddDalService(this IServiceCollection services, IConfiguration configuration)
        {
            var conStr = configuration.GetConnectionString("db");
            var serverVersion = ServerVersion.AutoDetect(conStr);

            services.AddDbContext<DataContext>(options =>
            {
                options.UseMySql(conStr, serverVersion);
            });

            services.AddIdentityCore<User>(options => { })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<DataContext>()
            .AddDefaultTokenProviders();

            // Register Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IPromotionRepository, PromotionRepository>();
            services.AddScoped<IPricingRuleRepository, PricingRuleRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IPricingLogRepository, PricingLogRepository>();

            return services;
        }
    }
}