using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbShipModule
    {
        public long Id { get; set; }
        public long User { get; set; }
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

        public DbUser UserNavigation { get; set; }
    }
}
