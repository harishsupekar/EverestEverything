using EverestEverything.Projects.CourierService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Services
{
    public class CalculationService
    {
        private readonly OfferService _offerService;

        public CalculationService(OfferService offerService)
        {
            _offerService = offerService;
        }

        public async Task CalculateCostsAsync(
            List<Package> packages,
            int baseCost)
        {
            var tasks = packages.Select(async pkg =>
            {
                pkg.Cost = baseCost + (pkg.Weight * 10) + (pkg.Distance * 5);
                pkg.Discount = await _offerService.ApplyOfferAsync(pkg);
                pkg.TotalCost = pkg.Cost - pkg.Discount;
            });

            await Task.WhenAll(tasks);
        }
    }
}
