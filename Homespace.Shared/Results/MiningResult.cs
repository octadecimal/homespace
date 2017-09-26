using Homespace.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Shared.Results
{
    public class MiningResult : Result
    {
        public TaskModel Task { get; set; }
        public MineModel Items { get; set; }
    }
}
