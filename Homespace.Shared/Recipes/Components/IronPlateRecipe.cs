using Homespace.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Recipes.Components
{
    class IronPlateRecipe : Recipe
    {
        public IronPlateRecipe()
        {
            Id = Items.IronPlate;
            Materials = new short[1] { Items.Iron };
            Quantities = new int[1] { 1 };
        }
    }
}
