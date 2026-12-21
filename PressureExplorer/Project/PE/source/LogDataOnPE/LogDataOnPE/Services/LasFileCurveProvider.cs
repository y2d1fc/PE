using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.LogData;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.WinForms;
using Microsoft.Practices.ObjectBuilder;


namespace RWeb.LogDataOnPE.Services
{

    //[Service(typeof(IFileCurveProvider))] 
    public class LasFileCurveProvider : IFileCurveProvider
    {
        private LasParser parser;
        private RWebLasModel model;

        /// <summary>
        /// initialize the provider by giving the file path
        /// </summary>
        /// <param name="filePath"></param>
        public void Initialize(string filePath)
        {
            parser = new LasParser(filePath);
            model = new RWebLasModel();
            parser.Parse(model);
        }


        /// <summary>
        /// Get a list of curves, with no curve data
        /// </summary>
        /// <returns></returns>
        public IList<Curve> GetCurveList()
        {
            return model.Curves;
        }


        public List<Curve> GetCurves(List<string> curvesNames)
        {
            parser.Parse(model, curvesNames.ToArray());
            List<Curve> loadedCurves = new List<Curve>();

            foreach (Curve cv in model.Curves)
            {
                if (curvesNames.Contains(cv.Name))
                    loadedCurves.Add(cv);
            }

            return loadedCurves;
        }

        public void Close()
        {

        }

    }
}
