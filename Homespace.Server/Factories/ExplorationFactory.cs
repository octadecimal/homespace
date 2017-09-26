using Homespace.Server.Models;
using Homespace.Shared.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Factories
{
    public class ExplorationFactory
    {
        private DbUser user;

        public ExplorationFactory(DbUser user)
        {
            this.user = user;
        }

        public DbMine Create()
        {
            DbMine mine = new DbMine();

            mine.User = user.Id;
            mine.Resource0Type = ResourceTypes.Iron;
            mine.Resource0Quantity = 25;

            return mine;
        }
    }
}
