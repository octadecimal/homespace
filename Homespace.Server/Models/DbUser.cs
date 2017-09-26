using Homespace.Shared.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbUser : UserModel
    {
        public DbUser()
        {
            DbItem = new HashSet<DbItem>();
            DbMine = new HashSet<DbMine>();
            DbShip = new HashSet<DbShip>();
            DbShipModule = new HashSet<DbShipModule>();
            DbTask = new HashSet<DbTask>();
        }

        [JsonIgnore] public ICollection<DbItem> DbItem { get; set; }
        [JsonIgnore] public ICollection<DbMine> DbMine { get; set; }
        [JsonIgnore] public ICollection<DbShip> DbShip { get; set; }
        [JsonIgnore] public ICollection<DbShipModule> DbShipModule { get; set; }
        [JsonIgnore] public ICollection<DbTask> DbTask { get; set; }
    }
}
