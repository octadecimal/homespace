using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbAsteroidBelt
    {
        public long Id { get; set; }
        public long User { get; set; }
        public int Resource { get; set; }
        public int Quantity { get; set; }

        public DbUser UserNavigation { get; set; }
    }
}
