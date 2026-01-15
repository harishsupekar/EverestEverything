using EverestEverything.Projects.CourierService.Interface;
using EverestEverything.Projects.CourierService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Services
{
    public class OfferService
    {
        private readonly Dictionary<string, IOffer> _offers;

        public OfferService(IEnumerable<IOffer> offers)
        {
            _offers = offers.ToDictionary(o => o.Code);
        }

        public async Task<decimal> ApplyOfferAsync(Package pkg)
        {
            return await Task.Run(() =>
            {
                if (_offers.TryGetValue(pkg.OfferCode, out var offer) &&
                    offer.IsApplicable(pkg))
                {
                    return offer.GetDiscount(pkg.Cost);
                }
                return 0m;
            });
        }
    }
}
