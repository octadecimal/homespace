using Homespace.Server.Api;
using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Repositories
{
    public class MineRepository : Repository<DbMine>, IMineRepository
    {
        public MineRepository(HomespaceDbContext context) : base(context)
        {

        }

        public IEnumerable<DbMine> GetAllMines(long user)
        {
            return entities.Where(m => m.User == user);
        }
    }
}
