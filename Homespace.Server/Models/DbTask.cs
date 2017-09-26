using Homespace.Shared.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbTask : TaskModel
    {
        [JsonIgnore]
        public DbUser UserNavigation { get; set; }
    }
}
