using Homespace.Server.Api;
using Homespace.Server.Models;
using Homespace.Shared.Recipes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Factories
{
    public class ShipFactory
    {
        DbUser user;
        IItemRepository items;

        public ShipFactory(DbUser user, IItemRepository items)
        {
            this.user = user;
            this.items = items;
        }

        public async Task<DbShip> CreateAsync(int id)
        {
            // Get recipe
            ShipRecipe recipe = (ShipRecipe)RecipeList.Instance.GetRecipe(id);

            // Ensure necessary materials exist
            for(int i =0; i < recipe.Materials.Length; i++)
            {
                short material = recipe.Materials[i];
                int quantity = recipe.Quantities[i];

                bool hasEnoughOfMaterial = await HasEnoughOfMaterial(material, quantity);
                if(!hasEnoughOfMaterial)
                {
                    return null;
                }
            }

            // Create rng
            Random rand = new Random(Environment.TickCount + GetHashCode());

            // Create ship
            DbShip ship = new DbShip();

            // Generate attributes
            ship.User = user.Id;
            ship.Type = id;
            ship.HighSlots = recipe.HighSlots;
            ship.LowSlots = recipe.LowSlots;
            ship.Health = rand.Next(recipe.HealthMin, recipe.HealthMax);
            ship.Shield = rand.Next(recipe.ShieldMin, recipe.ShieldMax);

            return ship;
        }

        private async Task<bool> HasEnoughOfMaterial(short material, int quantity)
        {
            DbItem item = await items.GetItemAsync(user.Id, material);

            if(item == null)
            {
                return false;
            }

            if(item.Quantity < quantity)
            {
                return false;
            }

            return true;
        }
    }
}
