using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Shared.Requests
{
    public class MineRequest : Request
    {
        public string Action { get; set; }
        public byte Slot { get; set; }
        public long Mine { get; set; }
        public int Runs { get; set; }
    }
}
