using Homespace.Shared.Constants;
using Homespace.Shared.Recipes.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Recipes
{
    public class RecipeList
    {
        public Dictionary<int, Type> Recipes { get; set; }

        public RecipeList()
        {
            Recipes = new Dictionary<int, Type>();

            RegisterRecipe(Items.IronPlate, typeof(IronPlateRecipe));
        }

        public void RegisterRecipe(int item, Type t)
        {
            Recipes.Add(item, t);
        }
    }
}
