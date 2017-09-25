using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbUser
    {
        public DbUser()
        {
            DbExplorationTask = new HashSet<DbExplorationTask>();
        }

        public long Id { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
        public string Password { get; set; }
        public int ExplorationSlots { get; set; }
        public int SquadSlots { get; set; }
        public int BuildSlots { get; set; }
        public int Level { get; set; }
        public long Xp { get; set; }

        public ICollection<DbExplorationTask> DbExplorationTask { get; set; }
    }
}
