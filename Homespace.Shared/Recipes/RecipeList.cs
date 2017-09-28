using Homespace.Shared.Constants;
using Homespace.Shared.Recipes.Components;
using Homespace.Shared.Recipes.Ships;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Recipes
{
    public class RecipeList
    {
        private static RecipeList instance;
        public Dictionary<int, Type> Recipes { get; set; }

        private RecipeList()
        {
            Recipes = new Dictionary<int, Type>();

            RegisterRecipe(Items.IronPlate, typeof(IronPlateRecipe));
            RegisterRecipe(Items.Frigate, typeof(FrigateRecipe));
        }

        public static RecipeList Instance
        {
            get
            {
                if(instance == null)
                {
                    instance = new RecipeList();
                }

                return instance;
            }
        }

        public void RegisterRecipe(int item, Type t)
        {
            Recipes.Add(item, t);
        }

        public Recipe GetRecipe(int id)
        {
            Type type;

            if(Recipes.TryGetValue(id, out type))
            {
                return (Recipe)Activator.CreateInstance(type);
            }
            else
            {
                return null;
            }
        }
    }
}
