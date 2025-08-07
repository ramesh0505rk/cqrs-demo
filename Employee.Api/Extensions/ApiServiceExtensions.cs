using Employee.Application.Extensions;
using Employee.Infrastructure.Extensions;

namespace Employee.Api.Extensions
{
    public static class ApiServiceExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSwaggerExtension();
            services.ConfigureApplicationCookieExtension();
            services.AddCorsExtension(configuration);
            services.AddApplicationServices();
            services.AddInfrastructureServices();

            return services;
        }
    }
}
