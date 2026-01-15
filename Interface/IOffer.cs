using EverestEverything.Projects.CourierService.ModelClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EverestEverything.Projects.CourierService.Interface
{
    public interface IOffer
    {
        string Code { get; }
        bool IsApplicable(Package pkg);
        decimal GetDiscount(decimal cost);
    }
}
