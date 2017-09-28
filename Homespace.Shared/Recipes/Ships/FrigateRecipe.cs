using Homespace.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Recipes.Ships
{
    public class FrigateRecipe : ShipRecipe
    {
        public FrigateRecipe()
        {
            Id = Items.Frigate;
            Materials = new short[1] { Items.IronPlate };
            Quantities = new int[1] { 10 };

            HighSlots = 1;
            LowSlots = 1;

            HealthMin = 40;
            HealthMax = 60;

            ShieldMin = 10;
            ShieldMax = 15;
        }
    }
}
