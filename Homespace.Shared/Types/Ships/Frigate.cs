using Homespace.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Types.Ships
{
    public class Frigate : ShipModel
    {
        public Frigate()
        {
            HighSlots = 1;
            LowSlots = 1;
        }
    }
}
