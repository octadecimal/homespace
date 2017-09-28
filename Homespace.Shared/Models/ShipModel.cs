using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Models
{
    public class ShipModel
    {
        public long Id { get; set; }
        public long User { get; set; }
        public int Type { get; set; }
        public int Health { get; set; }
        public int Shield { get; set; }
        public int? MissileBonus { get; set; }
        public int? ShieldBonus { get; set; }
        public int? HealthBonus { get; set; }
        public int? ExploreBonus { get; set; }
        public int? CombatBonus { get; set; }
        public int? MiningBonus { get; set; }
        public int HighSlots { get; set; }
        public int LowSlots { get; set; }
        public long? High0 { get; set; }
        public long? High1 { get; set; }
        public long? High2 { get; set; }
        public long? High3 { get; set; }
        public long? High4 { get; set; }
        public long? Low0 { get; set; }
        public long? Low1 { get; set; }
        public long? Low2 { get; set; }
        public long? Low3 { get; set; }
        public long? Low4 { get; set; }
    }
}
