using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using RWeb6.BO.LogData.LAS;

namespace RWeb6.BO.LogData
{
    public class LasParser
    {
        //private LasDocument lasDocument;
        private string lasFilePath;

        public LasParser(string lasFilePath)
        {
            //lasDocument = new LasDocument();
            this.lasFilePath = lasFilePath;

        }

        /// <summary>
        /// populate a RWebLasModel object with the LAS data
        /// </summary>
        /// <param name="las"></param>
        /// <param name="curve"></param>
        public void Parse(RWebLasModel lasModel, string[] curves)
        {
            RWebLasReader lasReader = new RWebLasReader(lasModel, curves);
            LasDocument lasDocument = new LasDocument();
            lasDocument.Initialize(lasFilePath);
            lasDocument.ReadToLasDocumentObject(lasReader, null);

        }


        /// <summary>
        ///  populate a RWebLasModel object with the LAS data (metadata only)
        /// </summary>
        /// <param name="lasModel"></param>
        public void Parse(RWebLasModel lasModel)
        {
            Parse(lasModel, null);
        }


    }
}
