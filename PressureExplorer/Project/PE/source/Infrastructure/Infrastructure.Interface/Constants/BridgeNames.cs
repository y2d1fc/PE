using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Interface.Constants
{
    public class BridgeNames
    {
        public const string Permission = "Permission";
        public const string Well = "Well";
        public const string FormationPressureData = "FormationPressureData";
        public const string FormationLWDPressureData = "FormationLWDPressureData"; //YFC 20260304 Add for property LWD
        public const string FormationWirelinePressureData = "FormationWirelinePressureData"; //YFC 20260304 Add for property Wireline
        public const string DataRuns = "DataRuns";
        public const string DataLWDRuns = "DataLWDRuns";  //YFC 20260304 DataRun base on LWD
        public const string WirelineRun = "WirelineRun";
        public const string WirelineRunForImport = "WirelineRunForImport"; //YFC 20260304 For Wireline Import Data
        public const string WirelineSuite = "WirelineSuite";
        public const string ContractorData = "ContractorData";
        public const string LogCurves = "LogCurves";
        public const string Views = "Views";
        public const string PressureViews = "PressureViews";
        public const string LWDRun = "LWDRun"; //YFC 20260304 Add for property LWD
        public const string LWDMud = "LWDMud"; //YFC 20260304 Add for property LWD
        public const string ViewCurve = "ViewCurve"; //YFC 20260927 Add for property Curve View
    }
}
