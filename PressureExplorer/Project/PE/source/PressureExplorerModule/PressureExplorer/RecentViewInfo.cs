using System;
using System.Collections.Generic;
using System.Text;
using RWeb.WellData.Interface;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure.GraphView;

namespace RWeb.PressureExplorer
{
    public class RecentViewInfo
    {
        private int order;
        private Guid viewID;
        private string viewName;
        private string wellName;
        private string suiteName;        
        private string runName;
        private Guid runID;
        private Guid suiteID;
        private Guid wellID;

        

        
        
        public RecentViewInfo()
        {             
        }
        
        public RecentViewInfo(Guid viewID)
        {
            this.viewID = viewID;
        }

        public RecentViewInfo(View view)
        {
            this.viewID = view.ID;
            this.viewName = view.Description;
            this.wellName = view.Well;
            this.runName = view.WirelineRun.RunNumber;
            this.runID = view.WirelineRun.ID;

            //YFC20250430
            if (view.WirelineSuite == null || view.WirelineSuite == string.Empty)
            {
                this.SuiteName = string.Empty;
                this.suiteID = Guid.Empty;
                this.wellID = view.LWDRun.WellID;
            }
            else
            {
                this.suiteName = view.WirelineSuite;
                this.suiteID = view.WirelineRun.WirelineSuite.ID;
                this.wellID = view.WirelineRun.WirelineSuite.WellID;
            }
        }
            
        public int Order
        {
            get { return order; }
            set { order = value; }
        }
        
        public Guid ViewID
        {
            get { return viewID; }
            set { viewID = value; }
        }

        public string ViewName
        {
            get { return viewName; }
            set { viewName = value; }
        }

        public string WellName
        {
            get { return wellName; }
            set { wellName = value; }
        }

        public string SuiteName
        {
            get { return suiteName; }
            set { suiteName = value; }
        }

        public string RunName
        {
            get { return runName; }
            set { runName = value; }
        }

        public Guid RunID
        {
            get { return runID; }
            set { runID = value; }
        }

        public Guid SuiteID
        {
            get { return suiteID; }
            set { suiteID = value; }
        }

        public Guid WellID
        {
            get { return wellID; }
            set { wellID = value; }
        }
    }
}
