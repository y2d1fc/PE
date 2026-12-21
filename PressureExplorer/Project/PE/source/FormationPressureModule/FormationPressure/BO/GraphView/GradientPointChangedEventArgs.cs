using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.FormationPressure.GraphView
{
    public class GradientPointChangedEventArgs
    {
        private GradientPoint gradientPoint;

        public GradientPointChangedEventArgs(GradientPoint gp)
            : base()
        {
            this.gradientPoint = gp;
        }

        public GradientPoint GradientPoint
        {
            get { return gradientPoint; }
        }
    }
}
