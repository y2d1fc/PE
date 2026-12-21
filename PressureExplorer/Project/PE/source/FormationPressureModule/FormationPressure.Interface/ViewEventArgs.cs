using System;
using RWeb.FormationPressure.Interface;

namespace RWeb6.UI.Windows.FormationPressure
{
    public class ViewEventArgs : EventArgs
    {
        private readonly Guid _viewID;

        public ViewEventArgs(IView view)
        {
            this._viewID = (view == null ? Guid.Empty : view.ID);
        }

        public ViewEventArgs(Guid viewID)
        {
            this._viewID = viewID;
        }

        public Guid ViewID
        {
            get { return _viewID; }
        }
    }
}
