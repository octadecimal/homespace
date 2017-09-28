using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homespace.Shared.Models
{
    public delegate void Complete();

    public class TaskModel
    {
        // In-Model
        public long Id { get; set; }
        [JsonIgnore] public long User { get; set; }
        public byte Type { get; set; }
        public byte Slot { get; set; }
        public long Start { get; set; }
        public long Finish { get; set; }
        public long Result { get; set; }

        // Not In-Model
        public event Complete OnComplete;
        [JsonIgnore] public bool Complete { get; set; }
        [JsonIgnore] public double Progress { get; set; }

        public void TriggerComplete()
        {
            Complete = true;
            OnComplete?.Invoke();
        }
    }
}
