using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Results
{
    public class ExplorationResult : Result
    {
        public DbTask Task { get; set; }
    }
}
