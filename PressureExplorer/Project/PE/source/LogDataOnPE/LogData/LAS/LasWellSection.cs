using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasWellSection : LasSection
    {
        private double startDepth;
        private string stepUnit;
        private double endDepth;
        private double step;
        private string startDepthUnit;
        private string endDepthUnit;
        private double nullValue;



        #region properties

        public double StartDepth
        {
            get { return startDepth; }
            set { startDepth = value; }
        }

        public double EndDepth
        {
            get { return endDepth; }
            set { endDepth = value; }
        }

        public double NullValue
        {
            get { return nullValue; }
            set { nullValue = value; }
        }
        public double Step
        {
            get { return step; }
            set { step = value; }
        }

        public string StartDepthUnit
        {
            get { return startDepthUnit; }
            set { startDepthUnit = value; }
        }

        public string EndDepthUnit
        {
            get { return endDepthUnit; }
            set { endDepthUnit = value; }
        }
        public string StepUnit
        {
            get { return stepUnit; }
            set { stepUnit = value; }
        } 

        #endregion

        public LasWellSection(LasDocument lasDoc)
        {
            base.lasDocument = lasDoc;
        }

        public override void Initialize(string[] data)
        {
            string sectionTitle = data[0];
            if (!sectionTitle.Remove(0,1).StartsWith("well", StringComparison.CurrentCultureIgnoreCase))
            {
                throw new ParseException("the well infomation section must appear as the second section");
            }

            this.Datalines = new LasDataLine[data.Length -1];
            for (int i = 1; i < data.Length; i++)
            {
                LasParameterDataLine parameterDataline = new LasParameterDataLine();
                parameterDataline.Section = this;

                parameterDataline.Initialize(data[i]);
                this.Datalines[i-1] = parameterDataline;
            }

            checkRequiredFields();

        }

        private void checkRequiredFields()
        {
            //check required datalines
            LasParameterDataLine dataline;

            //start depth
            dataline = GetParameterDataLine("STRT");
            if (dataline == null)
                throw new ParseException("missing start depth");
            else
            {

                if (!double.TryParse(dataline.Value, out startDepth))
                    throw new ParseException("the start depth is not a number");

                startDepthUnit = dataline.Unit;
            }

            //end depth
            dataline = GetParameterDataLine("STOP");
            if (dataline == null)
                throw new ParseException("missing stop depth");
            else
            {

                if (!double.TryParse(dataline.Value, out endDepth))
                    throw new ParseException("the stop depth is not a number");

                endDepthUnit = dataline.Unit;
            }

            //start depth
            dataline = GetParameterDataLine("STEP");
            if (dataline == null)
                throw new ParseException("missing depth step");
            else
            {

                if (!double.TryParse(dataline.Value, out step))
                    throw new ParseException("the start depth is not a number");

                stepUnit = dataline.Unit;
            }

            //null value line
            dataline = GetParameterDataLine("NULL");
            if (dataline == null)
            {
                throw new ParseException("missing field NULL");
            }
            else
            {
                if(!double.TryParse(dataline.Value, out nullValue))
                    throw new ParseException("the NullValue is not a number");
            }
        }

        public override string SectionTitle
        {
            get { return "Well"; }
        }

        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
            foreach (LasDataLine line in Datalines)
                line.ReadToLasDocumentObject(visitor, data);
        }

    }
}
