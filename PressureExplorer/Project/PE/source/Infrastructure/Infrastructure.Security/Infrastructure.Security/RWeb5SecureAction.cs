using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    internal enum RWeb5SecureAction
    {
        AdminMenu = 1,
        Lookups = 2,
        REXAccess = 4,
        REXTemplateSave = 8,
        PressureTemplateSave = 16,
        FWR = 32,
        FWRTemplateSave = 64,
        LessonsReport = 128,
        //WirelineMetrics = 256, not used
        AddNewWell = 512,
        DeleteWell = 1024
    }
}
