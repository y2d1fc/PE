using System;

namespace RWeb6.FW.Units
{
    public class UnitChangedEventArgs : EventArgs
    {
        private Unit oldUnit;
        private Unit newUnit;

        public UnitChangedEventArgs(Unit oldUnit, Unit newUnit)
            : base()
        {
            this.oldUnit = oldUnit;
            this.newUnit = newUnit;
        }

        public Unit OldUnit
        {
            get { return oldUnit; }
        }

        public Unit NewUnit
        {
            get { return newUnit; }
        }
    }
}
