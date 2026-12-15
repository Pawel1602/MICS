using System;
using System.Collections.Generic;
using System.Text;
using ZFLR.BE.MachineAvoRel;
using ZFLR.BE.PartNumbers;

namespace ZFLR.BE.Workflows
{
    public class BeStdWorkflowLvl1 : BeWorkflowBaseType
    {
        public BeStdWorkflowLvl1() : base() 
        {
            WorkflowType = Enums.eWorkflowType.StandardOneProcessLevel;
        }

        public IList<BeMachineAvoRelation> MachineAvoRelations_Level1 { get; set; }

    }
}
