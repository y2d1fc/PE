using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.WellData;

namespace RWeb6.BO.Wireline
{
    /// <summary>
    /// Represents a permission to save wireline data.
    /// </summary>
    public class CanSaveWirelineData : RWebWriteWellPermission
    {
        private const int Id = 0;
        private const string PermissionName = "Save Wireline data";

        public CanSaveWirelineData(Well w)
            : base(Id, PermissionName, w)
        {
        }
    }
}
