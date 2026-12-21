using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.WellData;

namespace RWeb6.BO.Wireline
{
    public class CanReadWirelineData : RWebReadWellPermission
    {
        private const string PermissionName = "Can read Wireline Pressure data";

        public CanReadWirelineData(Well w)
            : base(WirelineFacade.ModuleId, PermissionName, w)
        {
        }
    }
}
