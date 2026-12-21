using System;

namespace RWeb6.FW.Units
{
    /// <summary>
    /// Represents a datum.
    /// </summary>
    [Serializable()]
    public class Datum : QtyHeight
    {
        public enum DatumType
        {
            RKB,
            MSL
        }

        public Datum()
        {
        }
    }
}
