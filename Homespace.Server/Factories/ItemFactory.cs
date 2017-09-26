using Homespace.Server.Api;
using Homespace.Server.Models;
using Homespace.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Factories
{
    public class ItemFactory
    {
        DbUser user;
        IItemRepository repository;

        public ItemFactory(DbUser user, IItemRepository repository)
        {
            this.user = user;
            this.repository = repository;
        }

        public async Task<DbItem> CreateAsync(byte id, int quantity)
        {
            DbItem item;

            // Check if item group already exists
            item = await repository.GetItemAsync(user.Id, id);

            // If not, create a new item group
            if(item == null)
            {
                item = new DbItem();
                item.User = user.Id;
                item.Item = id;
                item.Type = 0; // TODO

                await repository.AddAsync(item);
            }

            // Add item quantity
            item.Quantity += quantity;

            return item;
        }

        public async Task<MineModel> MineAsync(MineModel mine, long runs)
        {
            List<DbItem> items = new List<DbItem>();
            int[] removed = new int[3];
            int[] quantities = new int[3];
            int deductions = 0;
            Random random = new Random(GetHashCode() + Environment.TickCount);

            // Store resource quantities prior to mining
            quantities[0] = mine.Resource0Quantity;
            quantities[1] = mine.Resource1Quantity;
            quantities[2] = mine.Resource2Quantity;

            // Randomly remove from resources, one at a time
            while (deductions < runs)
            {
                int index = random.Next(3);

                if (quantities[index] > 0)
                {
                    removed[index]++;
                    deductions++;
                }
            }

            // Remove from mine
            mine.Resource0Quantity -= removed[0];
            mine.Resource1Quantity -= removed[1];
            mine.Resource2Quantity -= removed[2];

            // Create items
            if (removed[0] > 0) await CreateAsync(mine.Resource0Type, removed[0]);
            if (removed[1] > 0) await CreateAsync(mine.Resource1Type, removed[1]);
            if (removed[2] > 0) await CreateAsync(mine.Resource2Type, removed[2]);

            // Create output structure
            DbMine output = new DbMine();
            output.Resource0Type = mine.Resource0Type;
            output.Resource1Type = mine.Resource1Type;
            output.Resource2Type = mine.Resource2Type;
            output.Resource0Quantity += removed[0];
            output.Resource1Quantity += removed[1];
            output.Resource2Quantity += removed[2];

            return output;
        }
    }
}
