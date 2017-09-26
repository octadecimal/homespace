using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbItem
    {
        public long Id { get; set; }
        [JsonIgnore] public long User { get; set; }
        public short Item { get; set; }
        public byte Type { get; set; }
        public int Quantity { get; set; }

        [JsonIgnore]
        public DbUser UserNavigation { get; set; }
    }
}
