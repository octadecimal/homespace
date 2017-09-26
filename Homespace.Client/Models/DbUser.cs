using System;
using System.Collections.Generic;

namespace Assembly-CSharp.Models
{
    public partial class DbUser
    {
        public DbUser()
        {
            DbItem = new HashSet<DbItem>();
            DbShip = new HashSet<DbShip>();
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

        public ICollection<DbItem> DbItem { get; set; }
        public ICollection<DbShip> DbShip { get; set; }
    }
}
