using System;
using System.Collections.Generic;
using System.Text;
using RWeb.LogDataOnPE.Services;
using AESIDPKWrapper;
using RWeb6.BO.LogData;
using RWeb6.FW.Persistence;
using RWeb6.FW.Units;
using System.Windows.Forms;

namespace RWeb.LogDataOnPE.DPK.Services
{
    [Serializable]
    public class TVDTableEmptyException : RWeb6Exception
    {
        public TVDTableEmptyException(string message) : base(message) { }
    }
    

    public class DatarunFileCurveProvider
    {
        public IList<RWeb6.BO.LogData.Curve> GetCurveList(string sessionKey,string dpkFilePath, string runID)
        {
            List<Curve> curveList = new List<Curve>(); ;
            using (AESIDPKWrapper.DPKWrapper wrapper = new DPKWrapper())
            {
                using (IPackage pkg = wrapper.OpenPackage(dpkFilePath, string.Empty))
                {
                    foreach (IDataRun run in pkg.DataRuns)
                    {
                        if (run.RunID == runID)
                            curveList = getCurvesByRun(sessionKey,run, false, null,false);
                    }
                }
            }
            return curveList;
        }

        public List<RWeb6.BO.LogData.Curve> GetCurves(string sessionKey,string dpkFilePath, string runID, List<string> curveNames,bool indexByTVD)
        {
            List<Curve> curveList = new List<Curve>();
            using (AESIDPKWrapper.DPKWrapper wrapper = new DPKWrapper())
            {
                using (IPackage pkg = wrapper.OpenPackage(dpkFilePath, string.Empty))
                {
                    foreach (IDataRun r in pkg.DataRuns)
                    {
                        if (r.RunID == runID)
                            curveList = getCurvesByRun(sessionKey,r, true, curveNames,indexByTVD);
                    }

                }
            }
            return curveList;
        }

        private List<Curve> getCurvesByRun(string sessionKey,IDataRun run, bool setData, List<string> curveNames,bool indexByTVD)
        {
            List<Curve> curveList = new List<Curve>();
            Unit depthUnit = null;
            DepthRange range = run.CalculateIndexRange();
            uint curveCount = run.NumberOfCurves;
            if (run.Units == DepthUnitsEnum.DU_Feet)
                depthUnit = UnitFactory.CreateUnit("ft");
            else if (run.Units == DepthUnitsEnum.DU_Metres)
                depthUnit = UnitFactory.CreateUnit("m");

            for (uint i = 0; i < curveCount; i++)
            {
                ICurve dpkCurve = run.GetCurveDetails(i);
                Curve cv = new Curve();
                cv.Name = dpkCurve.Mnemonic;
                //make long name as comment
                cv.Comment = dpkCurve.CurveAttributes.Name;
                cv.Unit = UnitFactory.CreateUnit(dpkCurve.CurveAttributes.LISUnits);
                cv.BottomDepth.Unit = depthUnit;
                cv.TopDepth.Unit = depthUnit;
                cv.SampleInterval.Unit = depthUnit;
                cv.BottomDepth.SetValue(range.Lower);
                cv.TopDepth.SetValue(range.Upper);
                cv.SampleInterval.SetValue(run.Increment);
                cv.NullValue = AESIDPKWrapper.Constants.NullData;
                LogDataFacade.CreateCurveTypeIfNotExist(sessionKey,dpkCurve.Mnemonic, dpkCurve.CurveAttributes.Name);
                cv.Type = LogDataFacade.GetCurveType(sessionKey,dpkCurve.Mnemonic);
       
                if (setData && curveNames.Contains(cv.Name))
                {
                    setCurveData(run, cv,indexByTVD);
                    curveList.Add(cv);
                }
                else if (!setData)
                    curveList.Add(cv);
            }
            return curveList;
        }

        private void setCurveData(IDataRun run, Curve cv,bool indexByTVD)
        {
            if (indexByTVD && run.Well.NavigationInformation.Corrections.IsEmpty())
                throw new TVDTableEmptyException("Unable to index by TVD, there is no entry in the TVD table");

            IIndexer indexer = null;

            ICurveData curveData = null;
            for (int i = 0; i < run.NumberOfCurves; i++)
            {
                if (run.GetCurveDetails((uint)i).Mnemonic == cv.Name)
                {
                    indexer = run.GetCurveIndexer((uint)i, 0, indexByTVD ? IndexByEnum.IB_TVD : IndexByEnum.IB_LoggedDepthOnly);
                    curveData = run.GetCurve((uint)i);
                    break;
                }
            }

            if (indexer == null)
                return;

            DepthRange range = run.CalculateIndexRange();
            int sampleCount = (int)Math.Abs((range.Upper - range.Lower) / run.Increment);
            cv.CurveData = new double[sampleCount];

            int k = 0;
            while (!indexer.AtEnd)
            {
                cv.CurveData[k] = getDoubleValue(curveData.GetValue(indexer).GetData(0));
                indexer.StepForwards();
                k++;
            }
            //for (int j = 1; j <= sampleCount; j++)
            //{
            //    Any value = curveData.GetValue(range.Upper + run.Increment * j).GetData(0);
            //    cv.CurveData[j - 1] = getDoubleValue(value);
            //}
        }

        private double getDoubleValue(Any anyValue)
        {
            double dValue = 0;
            switch (anyValue.GetType())
            {
                case DataType.Float32:
                    dValue = (double)anyValue.GetFloat32();
                    break;
                case DataType.Float64:
                    dValue = anyValue.GetFloat64();
                    break;
                case DataType.Int16:
                    dValue = (double)anyValue.GetInt16();
                    break;
                case DataType.Int32:
                    dValue = (double)anyValue.GetInt32();
                    break;
                case DataType.Int8:
                    dValue = (double)anyValue.GetInt8();
                    break;
                case DataType.UInt8:
                    dValue = (double)anyValue.GetUInt8();
                    break;
                default:
                    dValue = 0;
                    break;
            }

            return dValue;
        }

    }
}
