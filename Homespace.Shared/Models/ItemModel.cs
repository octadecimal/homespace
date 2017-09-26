using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Models
{
    public class ItemModel
    {
        public long Id { get; set; }
        [JsonIgnore] public long User { get; set; }
        public short Item { get; set; }
        public byte Type { get; set; }
        public int Quantity { get; set; }
    }
}
