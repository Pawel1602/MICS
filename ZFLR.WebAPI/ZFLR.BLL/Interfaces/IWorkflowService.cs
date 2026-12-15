using System;
using System.Collections.Generic;
using System.Text;
using ZFLR.BE.Workflows;

namespace ZFLR.BLL
{
    public interface IWorkflowService
    {
        public BeWorkflowBaseType GetWorkflow(int PKID);
    }
}
