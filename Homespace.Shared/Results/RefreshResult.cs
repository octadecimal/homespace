using Homespace.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Homespace.Shared.Results
{
    public class RefreshResult : Result
    {
        public UserModel User { get; set; }
        public IEnumerable<MineModel> Mines { get; set; }
        public IEnumerable<TaskModel> Tasks { get; set; }
        public IEnumerable<ItemModel> Items { get; set; }
        public long Time { get; set; }
    }
}
