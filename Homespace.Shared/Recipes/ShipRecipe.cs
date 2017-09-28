using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Recipes
{
    public class ShipRecipe : Recipe
    {
        public int HighSlots { get; set; }
        public int LowSlots { get; set; }

        public int HealthMin { get; set; }
        public int HealthMax { get; set; }

        public int ShieldMin { get; set; }
        public int ShieldMax { get; set; }
    }
}
