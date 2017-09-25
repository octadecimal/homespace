using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbMiningTask
    {
        public long Id { get; set; }
        public long User { get; set; }
        public long Start { get; set; }
        public long Finish { get; set; }
        public int Resource { get; set; }

        public DbUser UserNavigation { get; set; }
    }
}
