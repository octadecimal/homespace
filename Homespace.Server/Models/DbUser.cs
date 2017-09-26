using Homespace.Shared.Models;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbUser : User
    {
        public DbUser()
        {
            DbExplorationTask = new HashSet<DbExplorationTask>();
        }

        public ICollection<DbExplorationTask> DbExplorationTask { get; set; }
    }
}
