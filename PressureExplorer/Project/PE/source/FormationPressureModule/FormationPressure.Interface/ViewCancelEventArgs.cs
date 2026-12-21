using System;
using System.ComponentModel;
using RWeb.FormationPressure.Interface;

namespace RWeb6.FormationPressure.Interface
{
    public class ViewCancelEventArgs : CancelEventArgs
    {
        private readonly Guid _viewID;

        public ViewCancelEventArgs(IView view)
        {
            this._viewID = (view == null ? Guid.Empty : view.ID);
        }

        public ViewCancelEventArgs(Guid viewID)
        {
            this._viewID = viewID;
        }

        public Guid viewID
        {
            get { return _viewID; }
        }
    }
}
