using Homespace.Shared.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Homespace.Server.Models
{
    public partial class DbItem : ItemModel
    {
        [JsonIgnore]
        public DbUser UserNavigation { get; set; }
    }
}
