using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasVersionSection : LasSection
    {
        //private string[] data;
        private char delimiter = ' ';
        private string version;


        #region properties

        public char Delimiter
        {
            get { return delimiter; }
        }

        public LasVersionSection(LasDocument doc)
        {
            base.lasDocument = doc;
        }
        #endregion


        public override void Initialize(string[] data)
        {
            //data = data;
            string sectionTitle = data[0];
            if (!sectionTitle.Remove(0,1).StartsWith("version", StringComparison.CurrentCultureIgnoreCase))
            {
                throw new ParseException("the version infomation section must appear as the first section");
            }

            this.Datalines = new LasDataLine[data.Length -1];
            for (int i = 1; i < data.Length; i++)
            {
                LasParameterDataLine parameterDataline = new LasParameterDataLine();
                parameterDataline.Section = this;

                parameterDataline.Initialize(data[i]);
                this.Datalines[i-1] = parameterDataline;

                //delimiter
                if (string.Equals(parameterDataline.Mnemonic, "DLM", StringComparison.CurrentCultureIgnoreCase))
                {
                    //delimiter = char.Parse(parameterDataline.Value);
                    if (string.Equals(parameterDataline.Value, "space", StringComparison.CurrentCultureIgnoreCase))
                        delimiter = ' ';
                    else if (string.Equals(parameterDataline.Value, "comma", StringComparison.CurrentCultureIgnoreCase))
                        delimiter = ',';
                    else if (string.Equals(parameterDataline.Value, "tab", StringComparison.CurrentCultureIgnoreCase))
                        delimiter = '\t';
                }
            }

            // check required datalines
            LasParameterDataLine dataline;
            dataline = GetParameterDataLine("vers");
            if (dataline == null)
                throw new ParseException("version is not specified");
            else
                version = dataline.Value;
        }

        public override string SectionTitle
        {
            get { return "Version"; }
        }

        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
            foreach (LasDataLine line in Datalines)
                line.ReadToLasDocumentObject(visitor, data);
        }
    }
}
