using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.LogData;


namespace RWeb.LogDataOnPE.Services
{
    public interface IFileCurveProvider
    {
        /// <summary>
        /// initialize the provider by giving the file path
        /// </summary>
        /// <param name="filePath"></param>
        void Initialize(string filePath);

        /// <summary>
        /// Get a list of curves, with no curve data
        /// </summary>
        /// <returns></returns>
        IList<Curve> GetCurveList();

        List<Curve> GetCurves(List<string> curveNames);

        void Close();
    }
}
