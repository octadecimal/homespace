using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Api
{
    public interface IItemRepository : IRepository<DbItem>
    {
        DbItem GetItem(long user, short id);
        Task<DbItem> GetItemAsync(long user, short id);
        IEnumerable<DbItem> GetAllItems(long user);
    }
}
