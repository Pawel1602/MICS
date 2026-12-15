using ZFLR.BE.Enums;
using ZFLR.BE.PartNumbers;

namespace ZFLR.BE.Workflows
{
    public abstract class BeWorkflowBaseType
    {
        public int PKID { get; set; }

        public string TargetPartNumber { get; set; }

        public IList<BeSourcePartNumber> SourcePartNumbers { get; set; }

        public long OffsetSerialNumber { get; set; }

        public eWorkflowType WorkflowType { get; set; }
    }
}
