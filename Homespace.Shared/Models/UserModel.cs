using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Models
{
    public class UserModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Mail { get; set; }
        [JsonIgnore] public string Password { get; set; }
        public int ExplorationSlots { get; set; }
        public int SquadSlots { get; set; }
        public int BuildSlots { get; set; }
        public int Level { get; set; }
        public long Xp { get; set; }
    }
}
