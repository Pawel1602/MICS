using Microsoft.Extensions.Logging;
using ZFLR.BE.Enums;
using ZFLR.BE.MachineAvoRel;
using ZFLR.BE.PartNumbers;
using ZFLR.BE.Workflows;

namespace ZFLR.BLL
{
    public class WorkflowService : IWorkflowService
    {

        private ILogger logger;

        public WorkflowService(ILoggerFactory loggerFactory)
        {
            logger = loggerFactory.CreateLogger<WorkflowService>();
        }
        
        public BeWorkflowBaseType GetWorkflow(int workflowPKID)
        {

            StringUtilities.Net10.TextHelper.ToTitleCase("BlaBlaBla");

            logger.LogInformation("Hello World from Workflow Service");
            return new BeStdWorkflowLvl1
            {
                PKID = workflowPKID,
                TargetPartNumber = "123456789",
                SourcePartNumbers = new List<BeSourcePartNumber>
                {
                    new BeSourcePartNumber { PartNumber = "82273121", ComponentType = eComponentType.InternalSourceComponentType },
                    new BeSourcePartNumber { PartNumber = "82273122", ComponentType = eComponentType.InternalSourceComponentType },
                },
                OffsetSerialNumber = 1,
                WorkflowType = eWorkflowType.StandardOneProcessLevel,
                MachineAvoRelations_Level1 = new List<BeMachineAvoRelation>
                {
                    new BeMachineAvoRelation { MachineID = "123456", AvoID = 10, StationIDs = new List<int> {1, 2, 3 } },
                    new BeMachineAvoRelation { MachineID = "123457", AvoID = 10, StationIDs = new List<int> {1, 2, 3 } },
                }
            }; 
        }
    }
}
