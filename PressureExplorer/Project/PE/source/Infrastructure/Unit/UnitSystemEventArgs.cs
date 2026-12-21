using System;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;

namespace RWeb.Infrastructure.Unit
{
    public class UnitSystemEventArgs : EventArgs
    {
        private UnitSystem unitSystem;
        private UserControl activeSmartPart;

        public UnitSystemEventArgs(UnitSystem unitSystem)
            : this(unitSystem, null)
        {         
        }

        public UnitSystemEventArgs(UnitSystem unitSystem, UserControl activeSmartPart)
        {
            this.unitSystem = unitSystem;
            this.activeSmartPart = activeSmartPart;

        }

        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
        }

        public UserControl ActiveSmartPart
        {
            get { return activeSmartPart; }
        }
    }
}