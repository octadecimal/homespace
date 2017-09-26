using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Api
{
    public interface IMineRepository : IRepository<DbMine>
    {
        IEnumerable<DbMine> GetAllMines(long user);
    }
}
