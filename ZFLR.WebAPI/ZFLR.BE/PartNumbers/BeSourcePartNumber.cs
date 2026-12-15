using System;
using System.Collections.Generic;
using System.Text;
using ZFLR.BE.Enums;

namespace ZFLR.BE.PartNumbers
{
    public class BeSourcePartNumber : BePartNumberBaseType
    {
        public eComponentType ComponentType { get; set; }
        public int Quantity { get; set; }
    }
}
