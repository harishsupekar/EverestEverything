using EverestEverything.Projects.CourierService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Services
{
    public class DeliveryService
    {
        public async Task CalculateDeliveryTimeAsync(List<Package> packages, int vehicleCount, int speed, int maxWeight)
        {
            var vehicles = Enumerable.Range(1, vehicleCount)
                .Select(_ => new Vehicle { AvailableAt = 0 })
                .ToList();

            var remaining = new List<Package>(packages);

            await Task.Run(() =>
            {
                while (remaining.Any())
                {
                    var vehicle = vehicles.OrderBy(v => v.AvailableAt).First();
                    double currentTime = vehicle.AvailableAt;

                    var shipment = SelectShipment(remaining, maxWeight);

                    decimal maxDistance = shipment.Max(p => p.Distance);
                    double travelTime = (double)maxDistance / speed;

                    foreach (var pkg in shipment)
                    {
                        pkg.DeliveryTime = currentTime + travelTime;
                        remaining.Remove(pkg);
                    }

                    vehicle.AvailableAt = currentTime + (2 * travelTime);
                }
            });
        }

        private List<Package> SelectShipment(
            List<Package> packages, int maxWeight)
        {
            var shipment = new List<Package>();
            decimal currentWeight = 0;

            foreach (var pkg in packages.OrderByDescending(p => p.Weight))
            {
                if (currentWeight + pkg.Weight <= maxWeight)
                {
                    shipment.Add(pkg);
                    currentWeight += pkg.Weight;
                }
            }
            return shipment;
        }
    }
}
