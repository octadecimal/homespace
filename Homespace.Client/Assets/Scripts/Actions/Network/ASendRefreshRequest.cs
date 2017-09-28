using Homespace.Shared.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Actions
{
    public class ASendRefreshRequest : Action
    {
        public override void Execute()
        {
            Request request = new Request();
            request.User = 1;

            Game.Network.Refresh(request);

            Complete();
        }
    }
}
