using Homespace.Server.Api;
using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Repositories
{
    public class ItemRepository : Repository<DbItem>, IItemRepository
    {
        public ItemRepository(HomespaceDbContext context) : base(context)
        {

        }

        public DbItem GetItem(long user, short id)
        {
            DbItem item = SingleOfDefault(i =>
                i.User == user &&
                i.Item == id
            );

            return item;
        }

        public async Task<DbItem> GetItemAsync(long user, short id)
        {
            DbItem item = await SingleOfDefaultAsync(i =>
                i.User == user &&
                i.Item == id
            );

            return item;
        }

        public IEnumerable<DbItem> GetAllItems(long user)
        {
            return entities.Where(i => i.User == user);
        }
    }
}
