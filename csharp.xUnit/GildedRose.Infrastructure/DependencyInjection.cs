using GildedRose.Domain.Entities;
using GildedRose.Domain.Interfaces;
using GildedRose.Domain.Services;
using GildedRose.Domain.Settings;
using GildedRose.Infrastructure.Repositories;
using GildedRose.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GildedRose.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IInventoryItemServiceFactory, InventoryItemServiceFactory>();
            services.AddScoped<IItemRepository<Item>, ItemRepository>();

            services.AddTransient<BackstagePassItemService>();
            services.AddTransient<SulfurasItemService>();
            services.AddTransient<ConjuredItemService>();
            services.AddTransient<GeneralItemService>();
            services.AddTransient<AgedItemService>();

            services.AddOptions<QualitySettings>()
                 .ValidateDataAnnotations()
                 .ValidateOnStart();

            return services;
        }
    }
}
