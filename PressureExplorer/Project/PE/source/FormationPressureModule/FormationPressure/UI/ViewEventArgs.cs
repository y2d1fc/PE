using System;
using RWeb6.BO.FormationPressure.GraphView;

namespace RWeb6.UI.Windows.FormationPressure
{
    public class ViewEventArgs : EventArgs
    {
        private View view;

        public ViewEventArgs(View view)
        {
            this.view = view;
        }

        public View View
        {
            get { return view; }
        }
    }
}
