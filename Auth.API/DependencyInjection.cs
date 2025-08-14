using Auth.Application;
using Auth.Infrastructure;

namespace Auth.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddInfraDI(configuration)
                    .AddApplicationDI();

            return services;
        }
    }
}
