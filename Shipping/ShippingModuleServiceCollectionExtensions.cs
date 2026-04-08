using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shipping.PublicApi;

namespace Shipping
{
    public static class ShippingModuleServiceCollectionExtensions
    {
        public static IServiceCollection AddShippingModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddScoped<IShippingModuleApi, ShippingModuleApi>();
            return services;
        }
    }
}
