using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Requests
{
    public class ExploreRequest : Request
    {
        public string Action { get; set; }
        public byte Slot { get; set; }
    }
}
