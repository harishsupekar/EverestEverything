using EverestEverything.Projects.CourierService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Interface
{
    public class Offer001: IOffer
    {
        public string Code => "OFR001";
        public int MaxDistance => 200;
        public int MinWeight => 70;
        public int MaxWeight => 200;


        public bool IsApplicable(Package p)
        {
            if (p == null)
                return false;

            return p.Distance <= MaxDistance &&
                   p.Weight >= MinWeight &&
                   p.Weight <= MaxWeight;
        }

        public decimal GetDiscount(decimal cost)
        {
            return cost * 0.10m;
        }
    }
}
