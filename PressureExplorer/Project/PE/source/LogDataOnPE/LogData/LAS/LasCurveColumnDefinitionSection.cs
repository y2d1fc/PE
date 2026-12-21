using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasCurveColumnDefinitionSection : LasSection
    {

        public LasCurveColumnDefinitionSection(LasDocument doc)
        {
            base.lasDocument = doc;
        }

        public override void Initialize(string[] data)
        {
            this.Datalines = new LasDataLine[data.Length-1];
            for (int i =1; i < data.Length; i++)
            {
                LasParameterDataLine parameterDataline = new LasParameterDataLine();
                parameterDataline.Section = this;

                parameterDataline.Initialize(data[i]);
                this.Datalines[i-1] = parameterDataline;
            }
        }


        public override string SectionTitle
        {
            get { return "curve" ; }
        }

        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
            foreach (LasDataLine line in Datalines)
                line.ReadToLasDocumentObject(visitor, data);
        }


    }
}
