using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasParameterDataLine : LasDataLine
    {
        //required fields
        private string mnemonic;
        private string unit; // space if the data has no unit
        private string value;
        private string description;

        #region properties

        public string Description
        {
            get { return description; }
        }

        public string Mnemonic
        {
            get { return mnemonic; }
        }
        public string Unit
        {
            get { return unit; }
        }
        public string Value
        {
            get { return this.value; }
        }

        #endregion


        private LasSection section;
        public override LasSection Section
        {
            get
            {
                return section;
            }
            set
            {
                section = value;
            }
        }

        public override void Initialize(string data)
        {
            //UNDONE: regular expression?
            data = data.TrimStart(null);
            int fullStopIndex = data.IndexOf('.');
            int firstWhiteSpaceIndex = data.IndexOfAny(new char[] { ' ', '\t' }, fullStopIndex);
            int firstIndexOfColon = data.IndexOf(':');


            mnemonic = data.Substring(0, fullStopIndex).Trim();
            if (firstWhiteSpaceIndex - fullStopIndex > 1)
                unit = data.Substring(fullStopIndex + 1, firstWhiteSpaceIndex - fullStopIndex).Trim();
            else
                unit = string.Empty;

            value = data.Substring(firstWhiteSpaceIndex + 1, firstIndexOfColon - firstWhiteSpaceIndex-1).Trim();
            if (data.Length + 1 - firstIndexOfColon == 0)
                description = string.Empty;
            else
                description = data.Substring(firstIndexOfColon +1).Trim();


        }

        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
        }
    }
}
