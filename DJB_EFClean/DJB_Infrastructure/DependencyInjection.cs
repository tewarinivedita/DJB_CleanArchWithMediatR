using DJB_Core.Interfaces;
using DJB_Infrastructure.Data;
using DJB_Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DJB_Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services) 
        {
            services.AddDbContext<DataBaseContext>(options => options.UseSqlServer("server=.;Database=djb_dbV1;Trusted_Connection=false;TrustServerCertificate=true;MultipleActiveResultSets=true;user id=sa;password=!@Murphy@!1;"));
            services.AddScoped<IProductRepository, ProductRepository>();
            return services;
        }
    }
}
