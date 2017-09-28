using Homespace.Shared.Models;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbShip : ShipModel
    {
        public DbShip()
        {
            DbShipModule = new HashSet<DbShipModule>();
        }

        public DbShipModule High0Navigation { get; set; }
        public DbShipModule High1Navigation { get; set; }
        public DbShipModule High2Navigation { get; set; }
        public DbShipModule High3Navigation { get; set; }
        public DbShipModule High4Navigation { get; set; }
        public DbShipModule Low0Navigation { get; set; }
        public DbShipModule Low1Navigation { get; set; }
        public DbShipModule Low2Navigation { get; set; }
        public DbShipModule Low3Navigation { get; set; }
        public DbShipModule Low4Navigation { get; set; }
        public DbUser UserNavigation { get; set; }
        public ICollection<DbShipModule> DbShipModule { get; set; }
    }
}
