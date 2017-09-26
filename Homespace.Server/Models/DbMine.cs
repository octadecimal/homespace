using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbMine
    {
        public long Id { get; set; }
        public long User { get; set; }
        public byte Resource0Type { get; set; }
        public byte Resource0Quantity { get; set; }
        public byte Resource1Type { get; set; }
        public byte Resource1Quantity { get; set; }
        public byte Resource2Type { get; set; }
        public byte Resource2Quantity { get; set; }

        public DbUser UserNavigation { get; set; }
    }
}
