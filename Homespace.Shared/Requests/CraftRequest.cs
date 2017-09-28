using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Shared.Requests
{
    public class CraftRequest : Request
    {
        public string Action { get; set; }
        public int Type { get; set; }
    }
}
