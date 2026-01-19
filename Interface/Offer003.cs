using EverestEverything.Projects.CourierService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Interface
{
    public class Offer003:IOffer
    {
        private const int MinDistance = 50;
        private const int MaxDistance = 250;
        private const int MinWeight = 10;
        private const int MaxWeight = 150;
        private const decimal DiscountRate = 0.05m;

        public string Code => "OFR003";

        public bool IsApplicable(Package p)
        {
            return p.Distance >= MinDistance &&
                   p.Distance <= MaxDistance &&
                   p.Weight >= MinWeight &&
                   p.Weight <= MaxWeight;
        }

        public decimal GetDiscount(decimal cost)
        {
            return cost * DiscountRate;
        }
    }
}
