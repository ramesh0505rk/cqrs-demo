using Microsoft.Extensions.Configuration;

namespace Employee.Api.Extensions
{
    public static class CorsExtension
    {
        public static IServiceCollection ConfigureApplicationCookieExtension(this IServiceCollection services)
        {
            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Lax;
            });
            return services;
        }
        public static IServiceCollection AddCorsExtension(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddCors(c =>
            {
                c.AddPolicy("AllowAllOrigins",
                    options =>
                    {
                        var origins = configuration.GetSection("CORS:AllowedOrigins").Get<string[]>();
                        options.WithOrigins(origins: origins)
                                 .AllowAnyMethod()
                                 .AllowAnyHeader();
                    });
            });
            return services;
        }
    }
}