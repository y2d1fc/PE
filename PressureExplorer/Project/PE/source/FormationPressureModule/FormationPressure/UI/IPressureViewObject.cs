using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.FormationPressure
{
    public interface IPressureViewObject
    {
        BOBase PressureViewObject { get; }
        void UpdatePressureViewObject();
        void UpdateChartObject();
    }
}
