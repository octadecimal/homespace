using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbTask
    {
        public long Id { get; set; }
        [JsonIgnore] public long User { get; set; }
        public byte Type { get; set; }
        public byte Slot { get; set; }
        public long Start { get; set; }
        public long Finish { get; set; }
        public long Result { get; set; }

        [JsonIgnore]
        public DbUser UserNavigation { get; set; }
    }
}
