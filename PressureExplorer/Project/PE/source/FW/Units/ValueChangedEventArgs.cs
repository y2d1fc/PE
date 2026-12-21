using System;

namespace RWeb6.FW.Units
{
    public class ValueChangedEventArgs : EventArgs
    {
        private double? oldValue;
        private double? newValue;

        public ValueChangedEventArgs(double? oldValue, double? newValue)
            : base()
        {
            this.oldValue = oldValue;
            this.newValue = newValue;
        }

        public double? OldValue
        {
            get { return oldValue; }
        }

        public double? NewValue
        {
            get { return newValue; }
        }
    }
}
