using EverestEverything.Projects.CourierService.Interface;
using EverestEverything.Projects.CourierService.Models;
using EverestEverything.Projects.CourierService.Services;

class Program
{
    static async Task Main()
    {
        #region properties, fields ...
        int baseDeliveryCost = 100;
        int vehicleCount = 2;
        int maxSpeed = 70;
        int maxWeight = 200;
        List<Package> packages = new List<Package>();
        #endregion End properties, fields ...

        #region User Inputs ...
        Console.WriteLine("How many packages?");
        int count = int.Parse(Console.ReadLine()!);

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Package #{i + 1} (Format: <id> <weight> <distance> <offer_code>):");

            string[] input;
            while (true)
            {
                input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (input.Length == 4 && decimal.TryParse(input[1], out decimal weight) && decimal.TryParse(input[2], out decimal distance))
                {
                    packages.Add(new Package(input[0], weight, distance, input[3]));
                    break;
                }
                Console.WriteLine("Invalid input. Try again.");
            }
        }
        #endregion ...

        var offerService = new OfferService(new List<IOffer>
        {
            new Offer001(),
            new Offer002(),
            new Offer003()
        });
        var costService = new CalculationService(offerService);
        var deliveryService = new DeliveryService();

        #region Services methods ...
        // calculate base cost, check applicable offer and final discounted cost.
        await costService.CalculateCostsAsync(packages, baseDeliveryCost);
        //Delivery Time calculation
        await deliveryService.CalculateDeliveryTimeAsync(packages, vehicleCount, maxSpeed, maxWeight);
        #endregion ...

        Console.WriteLine("-----------------Results-----------------------");
        Console.WriteLine("{0,-10} {1,-10} {2,-12} {3,-15}", "PackageId", "Discount", "TotalCost", "DeliveryTime");
        foreach (var pkg in packages)
        {
            Console.WriteLine("{0,-10} {1,-10} {2,-12} {3,-15:F2}", pkg.Id, pkg.Discount, pkg.TotalCost, pkg.DeliveryTime);
        }

        Console.ReadKey();
    }
}
