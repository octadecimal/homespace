using System;
using System.Collections.Generic;

namespace Assembly-CSharp.Models
{
    public partial class DbTask
    {
        public long Id { get; set; }
        public long User { get; set; }
        public long Start { get; set; }
        public long Finish { get; set; }
        public int Slot { get; set; }
    }
}
