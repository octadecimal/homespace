using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbMine
    {
        [JsonIgnore]
        public long Id { get; set; }
        [JsonIgnore]
        public long User { get; set; }

        public byte Resource0Type { get; set; }
        public byte Resource1Type { get; set; }
        public byte Resource2Type { get; set; }
        public int Resource0Quantity { get; set; }
        public int Resource1Quantity { get; set; }
        public int Resource2Quantity { get; set; }

        [JsonIgnore]
        public DbUser UserNavigation { get; set; }
    }
}
