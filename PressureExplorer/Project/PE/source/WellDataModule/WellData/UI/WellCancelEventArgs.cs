using System;
using System.ComponentModel;
using RWeb.WellData.Interface;

namespace RWeb6.UI.Windows.WellData
{
    public class WellCancelEventArgs : CancelEventArgs
    {
        private readonly Guid wellID;

        public WellCancelEventArgs(IWell well)
        {
            this.wellID = (well == null ? Guid.Empty : well.ID);
        }

        public Guid WellID
        {
            get { return wellID; }
        }
    }
}
