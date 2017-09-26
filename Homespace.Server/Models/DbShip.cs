using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbShip
    {
        public long Id { get; set; }
        public long User { get; set; }
        public int Health { get; set; }
        public int Shield { get; set; }
        public int MissileBonus { get; set; }
        public int ShieldBonus { get; set; }

        public DbUser UserNavigation { get; set; }
    }
}
