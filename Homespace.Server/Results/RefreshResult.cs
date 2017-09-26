using Homespace.Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Server.Results
{
    public class RefreshResult : Result
    {
        public DbUser User { get; set; }
        public IEnumerable<DbMine> Mines { get; set; }
        public IEnumerable<DbTask> Tasks { get; set; }
        public IEnumerable<DbItem> Items { get; set; }
        public long Time { get; set; }
    }
}
