using RWeb6.BO.LogData;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Module;
using System;

namespace RWeb6.BO.FormationPressure.GraphView
{
    public class ViewCurve : BOBaseGuid 
    {
        //private View view;
        //private Curve curve;
        private Guid curveId = Guid.Empty;
        private Guid viewId = Guid.Empty;
        //private string curveId; //= Guid.Empty;

        //public View View
        //{
        //    get { return view; }
        //    set { view = value; }
        //}

        public Guid ViewId
        {
            get { return viewId; }
            set { viewId = value; }
        }

        public Guid  CurveId
        {
            get { return  curveId; }
            set { curveId = value; }
        }

        //public Curve Curve
        //{
        //    get { return curve; }
        //    set { curve = value; }
        //}

        //public int OrderNo
        //{
        //    get { return orderNo; }
        //    set { orderNo = value; }
        //}
    }
}
