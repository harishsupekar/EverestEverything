using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Models
{
    public class Package
    {
        public string Id { get; set; }
        public int Weight { get; set; }
        public int Distance { get; set; }
        public string OfferCode { get; set; }

        public decimal Cost { get; set; }

        public decimal Discount { get; set; }
        public decimal TotalCost { get; set; }
        public double DeliveryTime { get; set; }

        public Package(string id, int weight, int distance, string offerCode)
        {
            Id = id;
            Weight = weight;
            Distance = distance;
            OfferCode = offerCode;
        }
    }
}
