using System;
using System.Collections.Generic;
using System.Text;

namespace ZFLR.BE.MachineAvoRel
{

    public class BeMachineAvoRelation
    {
        public string MachineID { get; set; }

        public int AvoID { get; set; }

        public IEnumerable<int> StationIDs { get; set; } 
    }
}
