using RWeb6.BO.FormationPressure.GraphView;
using System.ComponentModel;
using RWeb6.BO.FormationPressure;

namespace RWeb6.UI.Windows.FormationPressure
{
    public class FormationDataCancelEventArgs : CancelEventArgs
    {
        private FormationPressureData data;

        public FormationDataCancelEventArgs(FormationPressureData data)
        {
            this.data = data;
        }

        public FormationPressureData Data
        {
            get { return data; }
        }
    }
}
