using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.LogData.LAS;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.LogData
{
    class RWebLasReader : ILasVisitor
    {
        private RWebLasModel lasModel;
        private string[] curveTypes;

        #region contructor

        public RWebLasReader(RWebLasModel lasModel)
        {
            this.lasModel = lasModel;
        }

        /// <summary>
        ///  Constructor of RWebLasReader
        /// </summary>
        /// <param name="lasModel"></param>
        /// <param name="curveTypes">The selected curves to import, 
        /// if curveTypes is an empty array or null, only the meta data of las file are read to RWebLasModel
        /// </param>
        public RWebLasReader(RWebLasModel lasModel, string[] curveTypes)
            : this(lasModel)
        {
            this.curveTypes = curveTypes;
        }

        #endregion

        #region ILasVisitor Members

        public void Visit(LasCurveColumnDefinitionSection node, object data)
        {
            string _sessionKey = Guid.NewGuid().ToString();
            foreach (LasParameterDataLine curveLine in node.Datalines)
            {
                // save curve type information if new type is discovered
                LogDataFacade.CreateCurveTypeIfNotExist(_sessionKey,curveLine.Mnemonic, curveLine.Description);

                Curve cv = lasModel.AddCurve(_sessionKey,curveLine.Mnemonic);
                cv.Unit = UnitFactory.CreateUnit(correctUnitName(curveLine.Unit));
                cv.Comment = curveLine.Description;
            }
            SessionManager.GetInstance().CloseSession(_sessionKey);
        }

        public void Visit(LasVersionSection node, object data)
        {
            // for now, do nothing
        }

        public void Visit(LasWellSection node, object data)
        {
            lasModel.StartDepth = new RWeb6.FW.Units.QtyTVDepth();
            lasModel.StartDepth.Unit = UnitFactory.CreateUnit(correctUnitName(node.StartDepthUnit));
            lasModel.StartDepth.SetValue(node.StartDepth);

            lasModel.EndDepth = new QtyTVDepth();
            lasModel.EndDepth.Unit = UnitFactory.CreateUnit(correctUnitName(node.EndDepthUnit));
            lasModel.EndDepth.SetValue(node.EndDepth);

            lasModel.Step = new QtyTVDepth();
            lasModel.Step.Unit = UnitFactory.CreateUnit(correctUnitName(node.StepUnit));
            lasModel.Step.SetValue(node.Step);

            lasModel.NullValue = node.NullValue;

        }

        private string correctUnitName(string unitName)
        {
            // unit of name 'f' does not exist in the database -_-!
            if (string.Equals(unitName, "f", StringComparison.CurrentCultureIgnoreCase))
                return "ft";
            else
                return unitName;
        }

        public void Visit(LasCurveDataSection node, object data)
        {
            if (curveTypes == null || curveTypes.Length == 0)
                return;

            //create the double array for selected curves only
            List<string> curveTypesList = new List<string>(curveTypes);
            foreach (Curve cv in lasModel.Curves)
            {
                if (curveTypesList.Contains(cv.Name))
                    cv.CurveData = new double[node.Datalines.Length];
            }
        }

        public void Visit(LasColumnDataLine node, object data)
        {

        }

        public void Visit(LasColumnDefinitionLine node, object data)
        {

        }

        public void Visit(LasDataLine node, object data)
        {

        }

        public void Visit(LasParameterDataLine node, object data)
        {

        }

        public void Visit(LasCurveDataLine node, object data)
        {
            // read metadata only
            if (curveTypes == null || curveTypes.Length == 0)
                return;


            List<string> curveTypesList = new List<string>(curveTypes);
            for (int i = 0; i < lasModel.Curves.Count; i++)
            {

                Curve cv = lasModel.Curves[i];
                if (curveTypesList.Contains(cv.Name))
                    cv.CurveData[node.Index] = node.Data[i];
            }
        }

        #endregion

        #region properties

        public RWebLasModel LasModel
        {
            get { return lasModel; }
        }


        #endregion

    }
}
