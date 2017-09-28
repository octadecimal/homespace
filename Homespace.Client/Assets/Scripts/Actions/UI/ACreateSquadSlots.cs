using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Homespace.Actions
{
    public class ACreateSquadSlots : Action
    {
        public override void Execute()
        {
            Game.View.SquadSlots.GetComponent<SquadSlotsPanel>().Build(Game.Model);

            Complete();
        }
    }
}
