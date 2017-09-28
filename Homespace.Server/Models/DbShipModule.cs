using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbShipModule
    {
        public DbShipModule()
        {
            DbShipHigh0Navigation = new HashSet<DbShip>();
            DbShipHigh1Navigation = new HashSet<DbShip>();
            DbShipHigh2Navigation = new HashSet<DbShip>();
            DbShipHigh3Navigation = new HashSet<DbShip>();
            DbShipHigh4Navigation = new HashSet<DbShip>();
            DbShipLow0Navigation = new HashSet<DbShip>();
            DbShipLow1Navigation = new HashSet<DbShip>();
            DbShipLow2Navigation = new HashSet<DbShip>();
            DbShipLow3Navigation = new HashSet<DbShip>();
            DbShipLow4Navigation = new HashSet<DbShip>();
        }

        public long Id { get; set; }
        public long User { get; set; }
        public long? Ship { get; set; }
        public long Type { get; set; }
        public int? EnergyCost { get; set; }
        public int? Accuracy { get; set; }
        public int? HullBonus { get; set; }
        public int? ShieldBonus { get; set; }
        public int? ShieldRecharge { get; set; }
        public int? DisruptionChance { get; set; }
        public int? DisruptionDuration { get; set; }
        public int? TargetCount { get; set; }
        public int? KineticDamage { get; set; }
        public int? ThermalDamage { get; set; }
        public int? EnergySteal { get; set; }
        public int? AmmoType { get; set; }
        public int? AmmoQuantity { get; set; }

        public DbShip ShipNavigation { get; set; }
        public DbUser UserNavigation { get; set; }
        public ICollection<DbShip> DbShipHigh0Navigation { get; set; }
        public ICollection<DbShip> DbShipHigh1Navigation { get; set; }
        public ICollection<DbShip> DbShipHigh2Navigation { get; set; }
        public ICollection<DbShip> DbShipHigh3Navigation { get; set; }
        public ICollection<DbShip> DbShipHigh4Navigation { get; set; }
        public ICollection<DbShip> DbShipLow0Navigation { get; set; }
        public ICollection<DbShip> DbShipLow1Navigation { get; set; }
        public ICollection<DbShip> DbShipLow2Navigation { get; set; }
        public ICollection<DbShip> DbShipLow3Navigation { get; set; }
        public ICollection<DbShip> DbShipLow4Navigation { get; set; }
    }
}
