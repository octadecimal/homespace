using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Results
{
    public class ExploreResult : Result
    {
        public DbExplorationTask Task { get; set; }
    }
}
