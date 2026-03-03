using Gildedrose.Application.Interfaces;
using Gildedrose.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Gildedrose.Application
{
    public static class DependencyInjection
    {  
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IUpdateInventoryService, UpdateInventoryService>();
            return services;
        }
    }
}
