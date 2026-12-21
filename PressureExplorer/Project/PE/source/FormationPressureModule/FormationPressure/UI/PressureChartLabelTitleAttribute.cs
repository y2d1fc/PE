using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.WellData;

namespace RWeb6.UI.Windows.FormationPressure
{
    public class PressureChartLabelTitleAttribute : System.ComponentModel.Component
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private RWeb6.BO.FormationPressure.GraphView.View pressureView;
        private bool well;
        private bool suite;
        private bool view;
        private bool author;
        private bool created;
        private bool modified;
        
        internal PressureChartLabelTitleAttribute(RWeb6.BO.FormationPressure.GraphView.View view)
        {
            this.pressureView = view;           
        }

        internal PressureChartLabelTitleAttribute(RWeb6.BO.FormationPressure.GraphView.View view, int attribute)
            :this(view)
        {
            this.pressureView = view;
            SetAttribute(attribute);
        }

        internal void SetAttribute(int attribute)
        {
            well = (attribute & 1) == 1;
            suite = (attribute & 2) == 2;
            view = (attribute & 4) == 4;
            author = (attribute & 8) == 8;
            created = (attribute & 16) == 16;
            modified = (attribute & 32) == 32;
        }

        [TypeConverter(typeof(RWeb6.UI.Windows.Chart.BooleanTypeConverter))] //ARS-Task18
        public bool Well
        {
            get { return well; }
            set 
            { 
                well = value;
                firePropertyChangedEvent("Well");
            }
        }

        [TypeConverter(typeof(RWeb6.UI.Windows.Chart.BooleanTypeConverter))] //ARS-Task18
        public bool Suite
        {
            get { return suite; }
            set 
            { 
                suite = value;
                firePropertyChangedEvent("Suite");
            }
        }

        [TypeConverter(typeof(RWeb6.UI.Windows.Chart.BooleanTypeConverter))] //ARS-Task18
        public bool View
        {
            get { return view; }
            set { view = value; }
        }

        [TypeConverter(typeof(RWeb6.UI.Windows.Chart.BooleanTypeConverter))] //ARS-Task18
        public bool Author
        {
            get { return author; }
            set 
            { 
                author = value;
                firePropertyChangedEvent("Author");
            }
        }

        [TypeConverter(typeof(RWeb6.UI.Windows.Chart.BooleanTypeConverter))] //ARS-Task18
        public bool Created
        {
            get { return created; }
            set 
            { 
                created = value;
                firePropertyChangedEvent("Created");
            }
        }

        [TypeConverter(typeof(RWeb6.UI.Windows.Chart.BooleanTypeConverter))] //ARS-Task18
        public bool Modified
        {
            get { return modified; }
            set 
            { 
                modified = value;
                firePropertyChangedEvent("Modified");
            }
        }

        public int GetPressureChartLabelAttribute()
        {
            int attr = (well ? 1 : 0) + (suite ? 2 : 0) + (view ? 4 : 0) + (author ? 8 : 0) + (created ? 16 : 0) + (modified ? 32 : 0);
            return attr;
        }

        public override string ToString()
        {
            //YFC 20260505 ==
            string ret = string.Empty;
            if (Well && pressureView.WirelineRun != null)
            {
                if (pressureView.WirelineRun.RunType == "LWD")
                    ret += "L-" + pressureView.LWDRun.SideTrack.Well.WellName + "\r\n";
                else
                    ret += "W-" + pressureView.WirelineRun.WirelineSuite.SideTrack.Well.WellName + "\r\n";
            }
            if (Suite)
            {
                //ret += "Suite: ";
                if (pressureView.WirelineRun != null)
                {
                    //YFC 20260505 ==
                    if (pressureView.WirelineRun.RunType == "LWD")
                        ret += "Run: " + pressureView.WirelineRun.RunNumber + "\r\n";
                    else
                        ret += "Suite: " + pressureView.WirelineRun.WirelineSuite.Suite + " / " + "Run: " + pressureView.WirelineRun.RunNumber + "\r\n";
                }
            }
            if (View)
            {
                ret += "View: " + pressureView.Description + "\r\n";
            }
            if (Author)
            {
                if (pressureView.User != null)
                {
                    ret += "Author: " + pressureView.User.Name + "\r\n";
                }
            }
            if(Created)
            {
                ret += "Created: " + pressureView.Created.ToString() + "\r\n";
            }
            if(Modified)
            {
                ret += "Modified: " + pressureView.Modified.ToString();
            }
            return ret;
        }

        public RWeb6.BO.FormationPressure.GraphView.View PressureView
        {
            get { return pressureView; }            
        }
        
        private void firePropertyChangedEvent(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
