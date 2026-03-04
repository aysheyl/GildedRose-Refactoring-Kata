using Gildedrose.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace GildedRoseKata;

public class Program
{
    public static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        var startup = new Startup();
        startup.ConfigureServices(services);
        var serviceProvider = services.BuildServiceProvider();

        var handler = serviceProvider.GetService<IUpdateInventoryService>();
        if (handler == null)
        {
            Console.WriteLine("Failed to resolve IUpdateInventoryService.");
            return;
        }

        //Default to 2 days
        int days = args.Length > 0 && int.TryParse(args[0], out var d) ? d : 2;

        for (int day = 1; day <= days; day++)
        {
            Console.WriteLine($"\n---------------------------------------------------------------------------------------------");
            Console.WriteLine($"Day {day}");
            Console.WriteLine($"---------------------------------------------------------------------------------------------\n");

            var results = await handler.UpdateInventoryAsync();

            foreach (var result in results)
            {
                Console.WriteLine($"Original Item: {result.Name}, SellIn: {result.SellInOriginal}, Quality: {result.QualityOriginal}");
                Console.WriteLine($"Updated Item: {result.Name}, SellIn: {result.SellInUpdated}, Quality: {result.QualityUpdated}");
                Console.WriteLine("--------------------------------------------------------------------------------------------");
            }

            Console.WriteLine($"Inventory update complete. {results.Count} items processed.");
        }
    }
}